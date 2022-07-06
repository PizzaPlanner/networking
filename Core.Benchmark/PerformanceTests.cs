using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Disassemblers;
using BenchmarkDotNet.Running;

namespace Core.Benchmark;

public struct MemoryStreamStruct
{
    public int Id;
    public float Test;
    public long Long;

    public ArraySegment<byte> ToBytes()
    {
        var stream = new MemoryStream();
        var writer = new BinaryWriter(stream);
        writer.Write(this.Id);
        writer.Write(this.Test);
        writer.Write(this.Long);

        return new ArraySegment<byte>(stream.ToArray());
    }

    public MemoryStreamStruct Receive(ArraySegment<byte> data)
    {
        var reader = new BinaryReader(new MemoryStream(data.ToArray()));
        this.Id = reader.ReadInt32();
        this.Test = reader.ReadSingle();
        this.Long = reader.ReadInt64();

        return this;
    }
}

public struct MemoryStreamWithBuffer
{
    public int Id;
    public float Test;
    public long Long;

    public ArraySegment<byte> ToBytes(BinaryWriter writer, MemoryStream stream)
    {
        stream.Position = 0;
        writer.Write(this.Id);
        writer.Write(this.Test);
        writer.Write(this.Long);

        return new ArraySegment<byte>(stream.ToArray());
    }

    public MemoryStreamWithBuffer Receive(ArraySegment<byte> data)
    {
        var reader = new BinaryReader(new MemoryStream(data.ToArray()));
        this.Id = reader.ReadInt32();
        this.Test = reader.ReadSingle();
        this.Long = reader.ReadInt64();

        return this;
    }
}

public struct MarshalCopyStruct
{
    public int Id;
    public float Test;
    public long Long;

    public ArraySegment<byte> ToBytes()
    {
        var size = Marshal.SizeOf(typeof(MarshalCopyStruct));
        var array = new byte[size];
        var ptr = Marshal.AllocHGlobal(size);
        Marshal.StructureToPtr(this, ptr, true);
        Marshal.Copy(ptr, array, 0, size);
        Marshal.FreeHGlobal(ptr);
        return array;
    }

    public MemoryStreamStruct Receive(ArraySegment<byte> data)
    {
        var size = Marshal.SizeOf(typeof(MemoryStreamStruct));
        var ptr = Marshal.AllocHGlobal(size);
        Marshal.Copy(data.ToArray(), 0, ptr, size);
        var s = (MemoryStreamStruct)Marshal.PtrToStructure(ptr, typeof(MemoryStreamStruct));
        Marshal.FreeHGlobal(ptr);
        return s;
    }
}

public struct MarshalCopyStructWithBuffer
{
    public int Id;
    public float Test;
    public long Long;

    public ArraySegment<byte> ToBytes(IntPtr ptr, ref byte[] buffer, int size)
    {
        Marshal.StructureToPtr(this, ptr, false);
        Marshal.Copy(ptr, buffer, 0, size);
        return buffer;
    }

    public MarshalCopyStructWithBuffer Receive(ArraySegment<byte> data, IntPtr ptr, int size)
    {
        Marshal.Copy(data.ToArray(), 0, ptr, size);
        return (MarshalCopyStructWithBuffer)Marshal.PtrToStructure(ptr, typeof(MarshalCopyStructWithBuffer));
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct UnsafeDirect
{
    public int Id;
    public float Test;
    public long Long;

    public void ToBytes(byte[] array, uint size)
    {
        fixed (void* bufferPtr = &array[0])
        fixed (void* thisPtr = &this)
        {
            var bufferMsgPtr = (void*)((ushort*)bufferPtr + 1);
            Unsafe.Write(bufferPtr, 0x11);
            Unsafe.CopyBlock(bufferMsgPtr, thisPtr, size);
        }
    }

    public void Receive(byte[] array, uint size)
    {
        fixed (void* bufferPtr = &array[0])
        fixed (void* thisPtr = &this)
        {
            var bufferMsgPtr = (void*)((ushort*)bufferPtr + 1);
            Unsafe.CopyBlock(thisPtr, bufferMsgPtr, size);
        }

    }
}

[ShortRunJob]
[MemoryDiagnoser]
public unsafe class PerformanceTests
{
    private int i;
    private long l;
    private float f;

    private int size;

    private byte[] array;
    private IntPtr arrayPtr;
    private void* arrayPtrV;
    private const int ARRAY_SIZE = 512;

    private BinaryReader reader;
    private BinaryWriter writer;
    private MemoryStream stream;

    public PerformanceTests()
    {
        size = Marshal.SizeOf(typeof(MarshalCopyStructWithBuffer));
        i = new Random().Next();
        f = new Random().NextSingle();
        l = new Random().NextInt64();
        array = new byte[ARRAY_SIZE];
        arrayPtrV = Unsafe.AsPointer(ref array[0]);
        // new Random().NextBytes(array);

        stream = new MemoryStream();
        reader = new BinaryReader(stream);
        writer = new BinaryWriter(stream);
    }

    // [Benchmark]
    // public void MemoryStreamPerformance()
    // {
    //     default(MemoryStreamStruct).Receive(new MemoryStreamStruct {Id = i, Long = l, Test = f}.ToBytes());
    // }
    //
    // [Benchmark]
    // public void MemoryStreamWithBufferPerformance()
    // {
    //     default(MemoryStreamWithBuffer).Receive(new MemoryStreamWithBuffer {Id = i, Long = l, Test = f}.ToBytes(writer, stream));
    // }
    //
    // [Benchmark]
    // public void MarshalCopyPerformance()
    // {
    //     default(MarshalCopyStruct).Receive(new MarshalCopyStruct {Id = i, Long = l, Test = f}.ToBytes());
    // }
    //
    // [Benchmark]
    // public void MarshalCopyWithBufferPerformance()
    // {
    //     default(MarshalCopyStructWithBuffer).Receive(new MarshalCopyStructWithBuffer {Id = i, Long = l, Test = f}.ToBytes(arrayPtr, ref array, size), arrayPtr, size);
    // }

    [Benchmark]
    public void UnsafeDirectPerformance()
    {
        new UnsafeDirect {Id = i, Long = l, Test = f}.ToBytes(array, (uint) size);
        var asm = new ArraySegment<byte>(array);
        asm.Slice(0, size + 2).CopyTo(array);
        // Unsafe.Copy(arrayPtrV, ref asmRef);
        var ud = default(UnsafeDirect);
        ud.Receive(array, (uint) size);
        // Console.WriteLine($"i matches: {i}/{ud.Id} {(ud.Id == i)}");
    }

    public static void Main(string[] args)
    {
        // var pt = new PerformanceTests();
        // pt.UnsafeDirectPerformance();
        // pt.UnsafeDirectPerformance();
        // pt.UnsafeDirectPerformance();
        // pt.UnsafeDirectPerformance();
        // pt.UnsafeDirectPerformance();
        var summary = BenchmarkRunner.Run<PerformanceTests>();
    }
}
