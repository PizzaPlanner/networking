 // Auto-generated code
namespace Core;

public partial class Server
{
    void InitializeMessages()
    {
        actions[(ushort) NetCode.NoNamespace] = (id, data) => On_NoNamespace(id, new NoNamespace().Receive(data));
        actions[(ushort) NetCode.NotPartial] = (id, data) => On_NotPartial(id, new NotPartial().Receive(data));
        actions[(ushort) NetCode.Core_InNamespace] = (id, data) => On_Core_InNamespace(id, new Core.InNamespace().Receive(data));
        actions[(ushort) NetCode.Core_Test_InNamespaceTwice] = (id, data) => On_Core_Test_InNamespaceTwice(id, new Core.Test.InNamespaceTwice().Receive(data));
        actions[(ushort) NetCode.Next_InNamespace] = (id, data) => On_Next_InNamespace(id, new Next.InNamespace().Receive(data));
    }

    public Action<int, NoNamespace> On_NoNamespace;
    public Action<int, NotPartial> On_NotPartial;
    public Action<int, Core.InNamespace> On_Core_InNamespace;
    public Action<int, Core.Test.InNamespaceTwice> On_Core_Test_InNamespaceTwice;
    public Action<int, Next.InNamespace> On_Next_InNamespace;
}
