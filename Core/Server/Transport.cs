using System.Reflection;
using Core.CodeGen;
using kcp2k;

namespace Core.Server;

public class Transport
{
    private Dictionary<ushort, Action<int, ArraySegment<byte>>> actions;
    private Dictionary<Type, ushort> callbackTypes;
    private KcpServer server;

    public Transport(uint interval)
    {
        actions = new Dictionary<ushort, Action<int, ArraySegment<byte>>>();
        callbackTypes = new Dictionary<Type, ushort>();
        server = new KcpServer(OnConnected, OnData, OnDisconnected, true, true, interval);

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var foundHook = false;
            foreach (var type in assembly.GetTypes())
            {
                if (!foundHook)
                {
                    var hook = type.GetMethods(BindingFlags.Static | BindingFlags.NonPublic)
                        .FirstOrDefault(x => (x.GetCustomAttributes(typeof(ServerTransportHookAttribute), false)?.Length > 0));
                    if (hook != default)
                    {
                        hook.Invoke(null, new object?[] { this });
                        Console.WriteLine(foundHook
                            ? $"[Server] WARNING: Multiple definitions of ServerTransportHookAttribute in {assembly.GetName().Name}"
                            : $"[Server] Registered Hooks for {assembly.GetName().Name}");
                        foundHook = true;
                        continue;
                    }
                }

                if (!typeof(INetMessage).IsAssignableFrom(type) || type.IsInterface)
                    continue;

                var code = type.GetCustomAttribute<NetCodeAttribute>()?.Id;
                if (!code.HasValue)
                    continue;

                callbackTypes[type] = code.Value;
                Console.WriteLine($"[Server] Registered Code {code.Value} for {type.Name} in {assembly.GetName().Name}");
            }
        }
    }

    public void RegisterDataCallbackType<T>(Action<int, T> onDataWrapper) where T : unmanaged, INetMessage, INetMessageComm<T>
    {
        if (!callbackTypes.TryGetValue(typeof(T), out var code) || actions.ContainsKey(code))
            return;

        actions[code] = (id, data) => onDataWrapper(id, new T().Receive(data));
    }

    public Action<int> OnConnected = (id) => Console.WriteLine($"[Server] Connected: {id}");
    public Action<int> OnDisconnected = (id) => Console.WriteLine($"[Server] Disconnected: {id}");

    public void Send<T>(int connectionId, T message) where T: unmanaged, INetMessage, INetMessageComm<T>
    {
        server.Send(connectionId, message.ToBytes(), KcpChannel.Reliable);
    }

    public void Start(ushort port) => server.Start(port);
    public void Stop() => server.Stop();
    public void Transmit() => server.Tick();
    public void Disconnect(int connectionId) => server.Disconnect(connectionId);

    private void OnData(int connectionId, ArraySegment<byte> data, KcpChannel _)
    {
        Console.WriteLine("[Server] Getting Data with Length "+data.Count);
        var header = data[0..1];
        var payload = data[2..];

        ushort code = (ushort)(header[1] << 8);
        code += (ushort)header[0];

        if (actions.TryGetValue(code, out var matcher))
            matcher(connectionId, payload);
    }
}
