using kcp2k;

namespace Core;

public static class ClientExtensions
{
    public static void Send<T>(this KcpClient client, T message) where T: unmanaged, INetMessage, INetMessageComm<T>
    {
        client.Send(message.ToBytes(), KcpChannel.Reliable);
    }

    public static void Receive(this KcpClient client)
    {
        client.Tick();
    }
}