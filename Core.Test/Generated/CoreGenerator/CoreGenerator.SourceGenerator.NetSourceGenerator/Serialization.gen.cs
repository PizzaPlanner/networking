 // Auto-generated code
using System;
using System.Runtime.InteropServices;
using Core;
using Core.CodeGen;

[NetCode(0x0201)]
public partial struct NotInNamespace : INetMessageComm<NotInNamespace>
{
    public ArraySegment<byte> ToBytes()
    {
var length = 2;
var data = new byte[length];
data[0] = 2;
data[1] = 1;
return new ArraySegment<byte>(data);
    }
    
    public NotInNamespace Receive(ArraySegment<byte> data)
    {
        return this;
    }
}

namespace Core.Test
{
    [NetCode(0x0202)]
    public partial struct TestMessage : INetMessageComm<TestMessage>
    {
        public ArraySegment<byte> ToBytes()
        {
var length = 2;
var data = new byte[length];
data[0] = 2;
data[1] = 2;
return new ArraySegment<byte>(data);
        }
        
        public TestMessage Receive(ArraySegment<byte> data)
        {
            return this;
        }
    }
}

namespace Tests
{
    [NetCode(0x0203)]
    public partial struct InNamespace : INetMessageComm<InNamespace>
    {
        public ArraySegment<byte> ToBytes()
        {
var length = 2;
var data = new byte[length];
data[0] = 2;
data[1] = 3;
return new ArraySegment<byte>(data);
        }
        
        public InNamespace Receive(ArraySegment<byte> data)
        {
            return this;
        }
    }
}

namespace Tests.Nested
{
    [NetCode(0x0204)]
    public partial struct InNamespace : INetMessageComm<InNamespace>
    {
        public ArraySegment<byte> ToBytes()
        {
var length = 2;
var data = new byte[length];
data[0] = 2;
data[1] = 4;
return new ArraySegment<byte>(data);
        }
        
        public InNamespace Receive(ArraySegment<byte> data)
        {
            return this;
        }
    }
}

namespace Tests.Nested.Test
{
    [NetCode(0x0205)]
    public partial struct InNamespaceTwice : INetMessageComm<InNamespaceTwice>
    {
        public ArraySegment<byte> ToBytes()
        {
var length = 2;
var data = new byte[length];
data[0] = 2;
data[1] = 5;
return new ArraySegment<byte>(data);
        }
        
        public InNamespaceTwice Receive(ArraySegment<byte> data)
        {
            return this;
        }
    }
}

