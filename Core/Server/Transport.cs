using System.Reflection;
using System.Runtime.CompilerServices;
using Core.CodeGen;
using kcp2k;

namespace Core.Server;

public class Transport
{
    private Dictionary<ushort, Action<int, byte[]>> actions;
    private Dictionary<Type, ushort> callbackTypes;
    private KcpServer server;

    private const int MAX_MESSAGE_SIZE = 510;
    private byte[] buffer = new byte[MAX_MESSAGE_SIZE];

    public Transport(uint interval)
    {
        actions = new Dictionary<ushort, Action<int, byte[]>>();
        callbackTypes = new Dictionary<Type, ushort>();
        server = new KcpServer(OnConnectedInternal, OnDataInternal, OnDisconnectedInternal, false, true, interval);
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (var type in assembly.GetTypes())
            {
                if (!typeof(INetMessage).IsAssignableFrom(type) || type.IsInterface)
                    continue;

                var code = type.GetCustomAttribute<NetCodeAttribute>()?.Id;
                if (!code.HasValue)
                    continue;

                callbackTypes[type] = code.Value;
                Console.WriteLine($"[Server] Registered Code {code.Value} for {type.Name} in {assembly.GetName().Name}");
            }

            foreach (var type in assembly.GetTypes())
            {
                var hook = type.GetMethods(BindingFlags.Static | BindingFlags.NonPublic)
                    .FirstOrDefault(x => (x.GetCustomAttributes(typeof(ServerTransportHookAttribute), false)?.Length > 0));
                if (hook != default)
                {
                    hook.Invoke(null, new object?[] { this });
                    Console.WriteLine($"[Server] Registered Hooks for {assembly.GetName().Name} from {type.Name}.{hook.Name}");
                    break;
                }
            }
        }
    }

    public void RegisterDataCallbackType<T>(Action<int, byte[]> onDataWrapper) where T : unmanaged, INetMessage, INetMessageComm<T>
    {
        if (!callbackTypes.TryGetValue(typeof(T), out var code) || actions.ContainsKey(code))
            return;

        actions[code] = onDataWrapper;
    }

    void OnConnectedInternal(int id) => OnConnected?.Invoke(id);
    void OnDisconnectedInternal(int id) => OnDisconnected?.Invoke(id);

    public Action<int>? OnConnected;
    public Action<int>? OnDisconnected;

    // For Tests to early out continuous receive
    public Action<int>? OnData;

    public void Send<T>(int connectionId, T message) where T: unmanaged, INetMessage, INetMessageComm<T>
    {
        server.Send(connectionId, message.ToBytes(buffer), KcpChannel.Reliable);
    }

    public void Start(ushort port) => server.Start(port);
    public void Stop() => server.Stop();
    public void Transmit() => server.Tick();
    public void Disconnect(int connectionId) => server.Disconnect(connectionId);

    private void OnDataInternal(int connectionId, ArraySegment<byte> data, KcpChannel _)
    {
        Console.WriteLine($"[Server] Getting Data with Length {data.Count}");
        OnData?.Invoke(connectionId);
        if (data.Count < 2) return;
        var header = data[..2];
        var payload = data[2..];

        ushort code = (ushort)(header[1] << 8);
        code += (ushort)header[0];


        if (actions.TryGetValue(code, out var matcher))
        {
            payload.CopyTo(buffer);
            matcher(connectionId, buffer);
        }
        else
            Console.WriteLine($"[Server] Got Data with unknown Code {code}");
    }
}
