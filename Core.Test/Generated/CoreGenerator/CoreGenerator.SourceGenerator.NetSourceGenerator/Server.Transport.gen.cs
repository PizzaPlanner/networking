 // Auto-generated code
using System;

namespace Core.Server;
public static class Hooks
{
    [Core.CodeGen.ServerTransportHook]
    static void Register(Core.Server.Transport transport)
    {
        transport.RegisterDataCallbackType(On_NotInNamespace);
        transport.RegisterDataCallbackType(On_Tests_InNamespace2);
        transport.RegisterDataCallbackType(On_Tests_Nested_InNamespace);
        transport.RegisterDataCallbackType(On_Tests_Nested_Test_InNamespaceTwice);
    }

    public static Action<int, global::NotInNamespace> On_NotInNamespace;
    public static Action<int, global::Tests.InNamespace2> On_Tests_InNamespace2;
    public static Action<int, global::Tests.Nested.InNamespace> On_Tests_Nested_InNamespace;
    public static Action<int, global::Tests.Nested.Test.InNamespaceTwice> On_Tests_Nested_Test_InNamespaceTwice;
}
