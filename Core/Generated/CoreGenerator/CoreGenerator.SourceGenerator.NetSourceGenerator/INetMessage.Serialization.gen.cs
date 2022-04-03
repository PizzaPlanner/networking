 // Auto-generated code
using Core;

public partial struct NoNamespace : INetMessageComm<NoNamespace>
{
    public ArraySegment<byte> ToBytes()
    {
        return new ArraySegment<byte>();
    }
    
    public NoNamespace Receive(ArraySegment<byte> data)
    {
        return this;
    }
}

public partial struct NotPartial : INetMessageComm<NotPartial>
{
    public ArraySegment<byte> ToBytes()
    {
        return new ArraySegment<byte>();
    }
    
    public NotPartial Receive(ArraySegment<byte> data)
    {
        return this;
    }
}

namespace Core
{
    public partial struct InNamespace : INetMessageComm<InNamespace>
    {
        public ArraySegment<byte> ToBytes()
        {
            return new ArraySegment<byte>();
        }
        
        public InNamespace Receive(ArraySegment<byte> data)
        {
            return this;
        }
    }
}

namespace Core.Test
{
    public partial struct InNamespaceTwice : INetMessageComm<InNamespaceTwice>
    {
        public ArraySegment<byte> ToBytes()
        {
            return new ArraySegment<byte>();
        }
        
        public InNamespaceTwice Receive(ArraySegment<byte> data)
        {
            return this;
        }
    }
}

namespace Next
{
    public partial struct InNamespace : INetMessageComm<InNamespace>
    {
        public ArraySegment<byte> ToBytes()
        {
            return new ArraySegment<byte>();
        }
        
        public InNamespace Receive(ArraySegment<byte> data)
        {
            return this;
        }
    }
}

