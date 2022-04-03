using System.Reflection;
using Core.CodeGen;
using kcp2k;

namespace Core.Client;

public class Transport
{
    private Dictionary<ushort, Action<ArraySegment<byte>>> actions;
    private Dictionary<Type, ushort> callbackTypes;
    private KcpClient client;

    public Transport()
    {
        actions = new Dictionary<ushort, Action<ArraySegment<byte>>>();
        callbackTypes = new Dictionary<Type, ushort>();
        client = new KcpClient(OnConnected, OnData, OnDisconnected);

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            bool foundHook = false;
            foreach (var type in assembly.GetTypes())
            {
                if (!foundHook)
                {
                    var hook = type.GetMethods(BindingFlags.Static | BindingFlags.NonPublic)
                        .FirstOrDefault(x => (x.GetCustomAttributes(typeof(ClientTransportHookAttribute), false)?.Length > 0));
                    if (hook != default)
                    {
                        hook.Invoke(null, new object?[] { this });
                        Console.WriteLine(foundHook
                            ? $"[Client] WARNING: Multiple definitions of ClientTransportHookAttribute in {assembly.GetName().Name}"
                            : $"[Client] Registered Hooks for {assembly.GetName().Name}");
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
                Console.WriteLine($"[Client] Registered Code {code.Value} for {type.Name} in {assembly.GetName().Name}");
            }
        }
    }

    public bool IsConnected => client.connected;

    public void RegisterDataCallbackType<T>(Action<T> onDataWrapper) where T : unmanaged, INetMessage, INetMessageComm<T>
    {
        if (!callbackTypes.TryGetValue(typeof(T), out var code) || actions.ContainsKey(code))
            return;

        actions[code] = (data) => onDataWrapper(new T().Receive(data));
    }

    public Action OnConnected = () => Console.WriteLine($"[Client] Connected");
    public Action OnDisconnected = () => Console.WriteLine($"[Client] Disconnected");

    public void Send<T>(T message) where T: unmanaged, INetMessage, INetMessageComm<T>
    {
        client.Send(message.ToBytes(), KcpChannel.Reliable);
    }

    public void Connect(string host, ushort port, uint interval) => client.Connect(host, port, true, interval);
    public void Transmit() => client.Tick();
    public void Disconnect() => client.Disconnect();

    private void OnData(ArraySegment<byte> data, KcpChannel _)
    {
        Console.WriteLine("[Client] Getting Data with Length "+data.Count);

        var header = data[0..1];
        var payload = data[2..];

        ushort code = (ushort)(header[1] << 8);
        code += (ushort)header[0];

        if (actions.TryGetValue(code, out var matcher))
            matcher(payload);
    }
}
