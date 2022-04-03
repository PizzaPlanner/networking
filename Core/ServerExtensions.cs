using kcp2k;

namespace Core;

public static class ServerExtensions
{
    public static void Send<T>(this KcpServer server, int connectionId, T message) where T: unmanaged, INetMessage, INetMessageComm<T>
    {
        server.Send(connectionId, message.ToBytes(), KcpChannel.Reliable);
    }

    public static void Receive(this KcpServer server)
    {
        server.Tick();
    }
}