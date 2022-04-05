 // Auto-generated code
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.CodeGen;

[NetCode(0x0201)]
public partial struct NotInNamespace : INetMessageComm<NotInNamespace>
{
        public unsafe ArraySegment<byte> ToBytes(byte[] buffer)
        {
            fixed (void* bufferPtr = &buffer[0])
            Unsafe.Write(bufferPtr, 0x0201);
            return new ArraySegment<byte>(buffer).Slice(0, 2);
        }
        
        public unsafe NotInNamespace Receive(byte[] buffer)
        {
            return default(NotInNamespace);
        }
}

namespace Core.Test
{
    [NetCode(0x0202)]
    public partial struct TestMessage : INetMessageComm<TestMessage>
    {
        public unsafe ArraySegment<byte> ToBytes(byte[] buffer)
        {
            fixed (void* bufferPtr = &buffer[0])
            Unsafe.Write(bufferPtr, 0x0202);
            return new ArraySegment<byte>(buffer).Slice(0, 2);
        }
        
        public unsafe TestMessage Receive(byte[] buffer)
        {
            return default(TestMessage);
        }
    }
    [NetCode(0x0203)]
    public partial struct IdMessage : INetMessageComm<IdMessage>
    {
        public unsafe ArraySegment<byte> ToBytes(byte[] buffer)
        {
            fixed (void* bufferPtr = &buffer[0])
            fixed (void* thisPtr = &this)
            {
                var bufferMsgPtr = (void*)((ushort*)bufferPtr + 1);
                Unsafe.Write(bufferPtr, 0x0203);
                Unsafe.CopyBlock(bufferMsgPtr, thisPtr, (uint)sizeof(IdMessage) + 2);
            }
            return new ArraySegment<byte>(buffer).Slice(0, sizeof(IdMessage) + 2);
        }
        
        public unsafe IdMessage Receive(byte[] buffer)
        {
            fixed (void* bufferPtr = &buffer[0])
            fixed (void* msgPtr = &this)
            {
                Unsafe.CopyBlock(msgPtr, bufferPtr, (uint)sizeof(IdMessage));
            }
            return this;
        }
    }
}

namespace Tests
{
    [NetCode(0x0204)]
    public partial struct InNamespace : INetMessageComm<InNamespace>
    {
        public unsafe ArraySegment<byte> ToBytes(byte[] buffer)
        {
            fixed (void* bufferPtr = &buffer[0])
            Unsafe.Write(bufferPtr, 0x0204);
            return new ArraySegment<byte>(buffer).Slice(0, 2);
        }
        
        public unsafe InNamespace Receive(byte[] buffer)
        {
            return default(InNamespace);
        }
    }
}

namespace Tests.Nested
{
    [NetCode(0x0205)]
    public partial struct InNamespace : INetMessageComm<InNamespace>
    {
        public unsafe ArraySegment<byte> ToBytes(byte[] buffer)
        {
            fixed (void* bufferPtr = &buffer[0])
            Unsafe.Write(bufferPtr, 0x0205);
            return new ArraySegment<byte>(buffer).Slice(0, 2);
        }
        
        public unsafe InNamespace Receive(byte[] buffer)
        {
            return default(InNamespace);
        }
    }
    [NetCode(0x0206)]
    public partial struct MessageWithMembers : INetMessageComm<MessageWithMembers>
    {
        public unsafe ArraySegment<byte> ToBytes(byte[] buffer)
        {
            fixed (void* bufferPtr = &buffer[0])
            fixed (void* thisPtr = &this)
            {
                var bufferMsgPtr = (void*)((ushort*)bufferPtr + 1);
                Unsafe.Write(bufferPtr, 0x0206);
                Unsafe.CopyBlock(bufferMsgPtr, thisPtr, (uint)sizeof(MessageWithMembers) + 2);
            }
            return new ArraySegment<byte>(buffer).Slice(0, sizeof(MessageWithMembers) + 2);
        }
        
        public unsafe MessageWithMembers Receive(byte[] buffer)
        {
            fixed (void* bufferPtr = &buffer[0])
            fixed (void* msgPtr = &this)
            {
                Unsafe.CopyBlock(msgPtr, bufferPtr, (uint)sizeof(MessageWithMembers));
            }
            return this;
        }
    }
}

namespace Tests.Nested.Test
{
    [NetCode(0x0207)]
    public partial struct InNamespaceTwice : INetMessageComm<InNamespaceTwice>
    {
        public unsafe ArraySegment<byte> ToBytes(byte[] buffer)
        {
            fixed (void* bufferPtr = &buffer[0])
            Unsafe.Write(bufferPtr, 0x0207);
            return new ArraySegment<byte>(buffer).Slice(0, 2);
        }
        
        public unsafe InNamespaceTwice Receive(byte[] buffer)
        {
            return default(InNamespaceTwice);
        }
    }
}

