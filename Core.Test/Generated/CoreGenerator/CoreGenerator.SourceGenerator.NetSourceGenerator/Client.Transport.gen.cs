 // Auto-generated code
using System;

namespace Core.Client;
public static class Hooks
{
    [Core.CodeGen.ClientTransportHook]
    static void Register(Core.Client.Transport transport)
    {
        transport.RegisterDataCallbackType(On_NotInNamespace);
        transport.RegisterDataCallbackType(On_Tests_InNamespace2);
        transport.RegisterDataCallbackType(On_Tests_Nested_InNamespace);
        transport.RegisterDataCallbackType(On_Tests_Nested_Test_InNamespaceTwice);
    }

    public static Action<global::NotInNamespace> On_NotInNamespace;
    public static Action<global::Tests.InNamespace2> On_Tests_InNamespace2;
    public static Action<global::Tests.Nested.InNamespace> On_Tests_Nested_InNamespace;
    public static Action<global::Tests.Nested.Test.InNamespaceTwice> On_Tests_Nested_Test_InNamespaceTwice;
}
