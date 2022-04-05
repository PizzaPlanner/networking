namespace Core.CodeGen
{
    [AttributeUsage(AttributeTargets.Method)]
    public class ServerTransportHookAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.Method)]
    public class ClientTransportHookAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Struct)]
    public class NetCodeAttribute : Attribute
    {
        public ushort Id;
        public NetCodeAttribute(ushort id) => Id = id;
    }
}

namespace Core
{
    public interface INetMessage { }

    public interface INetMessageComm<out T> where T: unmanaged, INetMessage
    {
        ArraySegment<byte> ToBytes(byte[] buffer);
        T Receive(byte[] buffer);
    }

    [AttributeUsage(AttributeTargets.Assembly)]
    public class NetIndexedAttribute : Attribute
    {
        public byte Id;
        public NetIndexedAttribute(byte id) => Id = id;
    }
}
