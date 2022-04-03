 // Auto-generated code
using System;

namespace Core.Client;
public static class Hooks
{
    [Core.CodeGen.ClientTransportHook]
    static void Register(Core.Client.Transport transport)
    {
        transport.RegisterDataCallbackType<NotInNamespace>((data) => On_NotInNamespace?.Invoke(new global::NotInNamespace().Receive(data)));
        transport.RegisterDataCallbackType<Core.Test.TestMessage>((data) => On_Core_Test_TestMessage?.Invoke(new global::Core.Test.TestMessage().Receive(data)));
        transport.RegisterDataCallbackType<Tests.InNamespace>((data) => On_Tests_InNamespace?.Invoke(new global::Tests.InNamespace().Receive(data)));
        transport.RegisterDataCallbackType<Tests.Nested.InNamespace>((data) => On_Tests_Nested_InNamespace?.Invoke(new global::Tests.Nested.InNamespace().Receive(data)));
        transport.RegisterDataCallbackType<Tests.Nested.Test.InNamespaceTwice>((data) => On_Tests_Nested_Test_InNamespaceTwice?.Invoke(new global::Tests.Nested.Test.InNamespaceTwice().Receive(data)));
    }

    public static Action<global::NotInNamespace> On_NotInNamespace;
    public static Action<global::Core.Test.TestMessage> On_Core_Test_TestMessage;
    public static Action<global::Tests.InNamespace> On_Tests_InNamespace;
    public static Action<global::Tests.Nested.InNamespace> On_Tests_Nested_InNamespace;
    public static Action<global::Tests.Nested.Test.InNamespaceTwice> On_Tests_Nested_Test_InNamespaceTwice;
}
