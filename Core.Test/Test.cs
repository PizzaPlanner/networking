using Core;

public partial struct NotInNamespace : INetMessage { }

namespace Tests
{
    public class Super
    {
        public partial struct InClass : INetMessage
        {
        }
    }

    public partial struct InNamespace2 : INetMessage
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

    public partial struct InNamespace : INetMessage
    {
    }

    namespace Test
    {
        public partial struct InNamespaceTwice : INetMessage
        {
        }
    }
}
