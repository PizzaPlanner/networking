using Core;
public partial struct NoNamespace : INetMessage { }
public struct NotPartial : INetMessage { }
public partial class AsClass : INetMessage { }

namespace Next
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

namespace Core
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

    namespace Test
    {
        public partial struct InNamespaceTwice : INetMessage
        {
        }
    }
}
