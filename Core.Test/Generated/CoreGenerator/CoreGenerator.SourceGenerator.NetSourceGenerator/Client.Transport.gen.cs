 // Auto-generated code
using System;

namespace Core.Client;
public static class Hooks
{
    [Core.CodeGen.ClientTransportHook]
    static void RegisterTransport(Core.Client.Transport transport)
    {
        transport.RegisterDataCallbackType<NotInNamespace>((data) => On_NotInNamespace?.Invoke(new global::NotInNamespace().Receive(data)));
        transport.RegisterDataCallbackType<Core.Test.TestMessage>((data) => On_Core_Test_TestMessage?.Invoke(new global::Core.Test.TestMessage().Receive(data)));
        transport.RegisterDataCallbackType<Core.Test.IdMessage>((data) => On_Core_Test_IdMessage?.Invoke(new global::Core.Test.IdMessage().Receive(data)));
        transport.RegisterDataCallbackType<Tests.InNamespace>((data) => On_Tests_InNamespace?.Invoke(new global::Tests.InNamespace().Receive(data)));
        transport.RegisterDataCallbackType<Tests.Nested.InNamespace>((data) => On_Tests_Nested_InNamespace?.Invoke(new global::Tests.Nested.InNamespace().Receive(data)));
        transport.RegisterDataCallbackType<Tests.Nested.MessageWithMembers>((data) => On_Tests_Nested_MessageWithMembers?.Invoke(new global::Tests.Nested.MessageWithMembers().Receive(data)));
        transport.RegisterDataCallbackType<Tests.Nested.Test.InNamespaceTwice>((data) => On_Tests_Nested_Test_InNamespaceTwice?.Invoke(new global::Tests.Nested.Test.InNamespaceTwice().Receive(data)));
    }


    public static void Register(Action<global::NotInNamespace> action) => On_NotInNamespace += action;
    static event Action<global::NotInNamespace>? On_NotInNamespace;
    public static void Register(Action<global::Core.Test.TestMessage> action) => On_Core_Test_TestMessage += action;
    static event Action<global::Core.Test.TestMessage>? On_Core_Test_TestMessage;
    public static void Register(Action<global::Core.Test.IdMessage> action) => On_Core_Test_IdMessage += action;
    static event Action<global::Core.Test.IdMessage>? On_Core_Test_IdMessage;
    public static void Register(Action<global::Tests.InNamespace> action) => On_Tests_InNamespace += action;
    static event Action<global::Tests.InNamespace>? On_Tests_InNamespace;
    public static void Register(Action<global::Tests.Nested.InNamespace> action) => On_Tests_Nested_InNamespace += action;
    static event Action<global::Tests.Nested.InNamespace>? On_Tests_Nested_InNamespace;
    public static void Register(Action<global::Tests.Nested.MessageWithMembers> action) => On_Tests_Nested_MessageWithMembers += action;
    static event Action<global::Tests.Nested.MessageWithMembers>? On_Tests_Nested_MessageWithMembers;
    public static void Register(Action<global::Tests.Nested.Test.InNamespaceTwice> action) => On_Tests_Nested_Test_InNamespaceTwice += action;
    static event Action<global::Tests.Nested.Test.InNamespaceTwice>? On_Tests_Nested_Test_InNamespaceTwice;
}
