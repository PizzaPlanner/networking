using System.Reflection;
using Core.CodeGen;
using kcp2k;

namespace Core.Client;

public class Transport
{
    private Dictionary<ushort, Action<byte[]>> actions;
    private Dictionary<Type, ushort> callbackTypes;
    private KcpClient client;

    private const int MAX_MESSAGE_SIZE = 510;
    private byte[] buffer = new byte[MAX_MESSAGE_SIZE];

    public Transport()
    {
        actions = new Dictionary<ushort, Action<byte[]>>();
        callbackTypes = new Dictionary<Type, ushort>();
        client = new KcpClient(OnConnectedInternal, OnDataInternal, OnDisconnectedInternal);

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
                Console.WriteLine($"[Client] Registered Code {code.Value} for {type.Name} in {assembly.GetName().Name}");
            }

            foreach (var type in assembly.GetTypes())
            {
                var hook = type.GetMethods(BindingFlags.Static | BindingFlags.NonPublic)
                    .FirstOrDefault(x => (x.GetCustomAttributes(typeof(ClientTransportHookAttribute), false)?.Length > 0));
                if (hook != default)
                {
                    hook.Invoke(null, new object?[] { this });
                    Console.WriteLine($"[Client] Registered Hooks for {assembly.GetName().Name} from {type.Name}.{hook.Name}");
                    break;
                }
            }
        }
    }

    public bool IsConnected => client.connected;

    public void RegisterDataCallbackType<T>(Action<byte[]> onDataWrapper) where T : unmanaged, INetMessage, INetMessageComm<T>
    {
        if (!callbackTypes.TryGetValue(typeof(T), out var code) || actions.ContainsKey(code))
            return;

        actions[code] = onDataWrapper;
    }

    void OnConnectedInternal() => OnConnected?.Invoke();
    void OnDisconnectedInternal() => OnDisconnected?.Invoke();

    public Action? OnConnected;
    public Action? OnDisconnected;

    // For Tests to early out continuous receive
    public Action? OnData;

    public void Send<T>(T message) where T: unmanaged, INetMessage, INetMessageComm<T>
    {
        client.Send(message.ToBytes(buffer), KcpChannel.Reliable);
    }

    public void Connect(string host, ushort port, uint interval) => client.Connect(host, port, true, interval);
    public void Transmit() => client.Tick();
    public void Disconnect() => client.Disconnect();


    private void OnDataInternal(ArraySegment<byte> data, KcpChannel _)
    {
        Console.WriteLine($"[Client] Getting Data with Length {data.Count}");
        OnData?.Invoke();
        if (data.Count < 2) return;
        var header = data[..2];
        var payload = data[2..];

        ushort code = (ushort)(header[1] << 8);
        code += (ushort)header[0];


        if (actions.TryGetValue(code, out var matcher))
        {
            payload.CopyTo(buffer);
            matcher(buffer);
        }
        else
            Console.WriteLine($"[Client] Got Data with unknown Code {code}");
    }
}
