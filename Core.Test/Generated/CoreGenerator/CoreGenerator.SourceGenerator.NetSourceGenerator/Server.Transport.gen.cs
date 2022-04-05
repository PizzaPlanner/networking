 // Auto-generated code
using System;

namespace Core.Server;
public static class Hooks
{
    [Core.CodeGen.ServerTransportHook]
    static void RegisterTransport(Core.Server.Transport transport)
    {
        transport.RegisterDataCallbackType<NotInNamespace>((id, data) => On_NotInNamespace?.Invoke(id, new global::NotInNamespace().Receive(data)));
        transport.RegisterDataCallbackType<Core.Test.TestMessage>((id, data) => On_Core_Test_TestMessage?.Invoke(id, new global::Core.Test.TestMessage().Receive(data)));
        transport.RegisterDataCallbackType<Core.Test.IdMessage>((id, data) => On_Core_Test_IdMessage?.Invoke(id, new global::Core.Test.IdMessage().Receive(data)));
        transport.RegisterDataCallbackType<Tests.InNamespace>((id, data) => On_Tests_InNamespace?.Invoke(id, new global::Tests.InNamespace().Receive(data)));
        transport.RegisterDataCallbackType<Tests.Nested.InNamespace>((id, data) => On_Tests_Nested_InNamespace?.Invoke(id, new global::Tests.Nested.InNamespace().Receive(data)));
        transport.RegisterDataCallbackType<Tests.Nested.MessageWithMembers>((id, data) => On_Tests_Nested_MessageWithMembers?.Invoke(id, new global::Tests.Nested.MessageWithMembers().Receive(data)));
        transport.RegisterDataCallbackType<Tests.Nested.Test.InNamespaceTwice>((id, data) => On_Tests_Nested_Test_InNamespaceTwice?.Invoke(id, new global::Tests.Nested.Test.InNamespaceTwice().Receive(data)));
    }


    public static void Register(Action<int, global::NotInNamespace> action) => On_NotInNamespace += action;
    static event Action<int, global::NotInNamespace>? On_NotInNamespace;
    public static void Register(Action<int, global::Core.Test.TestMessage> action) => On_Core_Test_TestMessage += action;
    static event Action<int, global::Core.Test.TestMessage>? On_Core_Test_TestMessage;
    public static void Register(Action<int, global::Core.Test.IdMessage> action) => On_Core_Test_IdMessage += action;
    static event Action<int, global::Core.Test.IdMessage>? On_Core_Test_IdMessage;
    public static void Register(Action<int, global::Tests.InNamespace> action) => On_Tests_InNamespace += action;
    static event Action<int, global::Tests.InNamespace>? On_Tests_InNamespace;
    public static void Register(Action<int, global::Tests.Nested.InNamespace> action) => On_Tests_Nested_InNamespace += action;
    static event Action<int, global::Tests.Nested.InNamespace>? On_Tests_Nested_InNamespace;
    public static void Register(Action<int, global::Tests.Nested.MessageWithMembers> action) => On_Tests_Nested_MessageWithMembers += action;
    static event Action<int, global::Tests.Nested.MessageWithMembers>? On_Tests_Nested_MessageWithMembers;
    public static void Register(Action<int, global::Tests.Nested.Test.InNamespaceTwice> action) => On_Tests_Nested_Test_InNamespaceTwice += action;
    static event Action<int, global::Tests.Nested.Test.InNamespaceTwice>? On_Tests_Nested_Test_InNamespaceTwice;
}
