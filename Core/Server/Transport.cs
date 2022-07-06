using kcp2k;

namespace Core.Server;

public class Transport : TransportBase<Action<int, byte[]>>
{
    private KcpServer server;

    [AttributeUsage(AttributeTargets.Method)]
    public class HookAttribute : Attribute { }
    protected override Type HookType => typeof(HookAttribute);

    public Transport(uint interval)
    {
        server = new KcpServer(OnConnectedInternal, OnDataInternal, OnDisconnectedInternal, false, true, interval);
    }

    void OnConnectedInternal(int id) => OnConnected?.Invoke(id);
    void OnDisconnectedInternal(int id) => OnDisconnected?.Invoke(id);

    public Action<int>? OnConnected;
    public Action<int>? OnDisconnected;
    public Action<int>? OnInvalidData;

    // For Tests and debug purposes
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
        OnData?.Invoke(connectionId);
        if (data.Count < 2) return;
        var header = data[..2];
        var payload = data[2..];

        ushort code = (ushort)(header[1] << 8);
        code += (ushort)header[0];

        if (TryGetAction(code, out var matcher))
        {
            payload.CopyTo(buffer);
            matcher(connectionId, buffer);
        }
        else
        {
            OnInvalidData?.Invoke(connectionId);
        }
    }
}
