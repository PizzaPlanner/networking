using kcp2k;

namespace Core.Client;

public class Transport : TransportBase<Action<byte[]>>
{
    private KcpClient client;

    [AttributeUsage(AttributeTargets.Method)]
    public class HookAttribute : Attribute { }
    protected override Type HookType => typeof(HookAttribute);

    public Transport()
    {
        client = new KcpClient(OnConnectedInternal, OnDataInternal, OnDisconnectedInternal);
    }

    public bool IsConnected => client.connected;

    void OnConnectedInternal() => OnConnected?.Invoke();
    void OnDisconnectedInternal() => OnDisconnected?.Invoke();

    public Action? OnConnected;
    public Action? OnDisconnected;
    public Action? OnInvalidData;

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
        OnData?.Invoke();
        if (data.Count < 2) return;
        var header = data[..2];
        var payload = data[2..];

        ushort code = (ushort)(header[1] << 8);
        code += (ushort)header[0];

        if (TryGetAction(code, out var matcher))
        {
            payload.CopyTo(buffer);
            matcher(buffer);
        }
        else
        {
            OnInvalidData?.Invoke();
        }
    }
}
