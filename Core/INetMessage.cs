namespace Core;

public interface INetMessage { }

public interface INetMessageComm<out T> where T: unmanaged, INetMessage
{
    ArraySegment<byte> ToBytes();
    T Receive(ArraySegment<byte> data);
}
