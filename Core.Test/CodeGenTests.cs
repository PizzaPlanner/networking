using Core;
using NUnit.Framework;

public class CodeGenTests
{
    [Test]
    public void NotInNamespace()
    {
        Assert.IsTrue(typeof(INetMessageComm<NotInNamespace>).IsAssignableFrom(typeof(NotInNamespace)));
    }

    [Test]
    public void NestedInNamespaceDepth1()
    {
        Assert.IsTrue(typeof(INetMessageComm<Tests.InNamespace>).IsAssignableFrom(typeof(Tests.InNamespace)));
    }

    [Test]
    public void NestedInNamespaceDepth2()
    {
        Assert.IsTrue(typeof(INetMessageComm<Tests.Nested.InNamespace>).IsAssignableFrom(typeof(Tests.Nested.InNamespace)));
    }

    [Test]
    public void NestedInClass()
    {
        Assert.IsTrue(typeof(INetMessageComm<Tests.Super.InClass>).IsAssignableFrom(typeof(Tests.Super.InClass)));
    }

    // [Test]
    // public void SkipManagedTypes()
    // {
    //     Assert.IsFalse(typeof(INetMessageComm<Tests.Nested.ManagedMember>).IsAssignableFrom(typeof(Tests.Nested.ManagedMember)));
    //     Assert.IsFalse(typeof(INetMessageComm<Tests.Nested.TypeWithManagedMembers>).IsAssignableFrom(typeof(Tests.Nested.TypeWithManagedMembers)));
    // }
}

public partial struct NotInNamespace : INetMessage { }

namespace Tests
{
    public class Super
    {
        public partial struct InClass : INetMessage
        {
        }
    }

    public partial struct InNamespace : INetMessage
    {
    }
}

namespace Tests.Nested
{
    public class SuperClass
    {
        public partial struct InClass : INetMessage
        {
        }
    }

    public partial struct InNamespace : INetMessage { }

    public partial struct MessageWithMembers : INetMessage
    {
        public int Id;
        // public string Yolo;
        // public byte[] Arrayo;
    }

    public partial struct TypeWithManagedMembers : INetMessage
    {
        public string Yolo;
    }

    public partial class ManagedMember : INetMessage { }

    namespace Test
    {
        public partial struct InNamespaceTwice : INetMessage
        {
        }
    }
}
