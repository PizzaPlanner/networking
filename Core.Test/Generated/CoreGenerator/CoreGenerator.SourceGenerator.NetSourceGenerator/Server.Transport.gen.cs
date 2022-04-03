 // Auto-generated code
using System;

namespace Core.Server;
public static class Hooks
{
    [Core.CodeGen.ServerTransportHook]
    static void Register(Core.Server.Transport transport)
    {
        transport.RegisterDataCallbackType<NotInNamespace>((id, data) => On_NotInNamespace?.Invoke(id, new global::NotInNamespace().Receive(data)));
        transport.RegisterDataCallbackType<Core.Test.TestMessage>((id, data) => On_Core_Test_TestMessage?.Invoke(id, new global::Core.Test.TestMessage().Receive(data)));
        transport.RegisterDataCallbackType<Tests.InNamespace>((id, data) => On_Tests_InNamespace?.Invoke(id, new global::Tests.InNamespace().Receive(data)));
        transport.RegisterDataCallbackType<Tests.Nested.InNamespace>((id, data) => On_Tests_Nested_InNamespace?.Invoke(id, new global::Tests.Nested.InNamespace().Receive(data)));
        transport.RegisterDataCallbackType<Tests.Nested.Test.InNamespaceTwice>((id, data) => On_Tests_Nested_Test_InNamespaceTwice?.Invoke(id, new global::Tests.Nested.Test.InNamespaceTwice().Receive(data)));
    }

    public static Action<int, global::NotInNamespace> On_NotInNamespace;
    public static Action<int, global::Core.Test.TestMessage> On_Core_Test_TestMessage;
    public static Action<int, global::Tests.InNamespace> On_Tests_InNamespace;
    public static Action<int, global::Tests.Nested.InNamespace> On_Tests_Nested_InNamespace;
    public static Action<int, global::Tests.Nested.Test.InNamespaceTwice> On_Tests_Nested_Test_InNamespaceTwice;
}
