using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;


namespace CoreGenerator.SourceGenerator
{
    [Generator]
    public class NetSourceGenerator : ISourceGenerator
    {
        void GetAllTypesRecursive(INamespaceSymbol root, List<INamedTypeSymbol> types)
        {
            types.AddRange(root.GetTypeMembers());
            foreach (var ns in root.GetNamespaceMembers())
                GetAllTypesRecursive(ns, types);
        }

        string GetFullName(ISymbol symbol, char separator = '.')
        {
            string r = symbol.Name;
            while (!string.IsNullOrWhiteSpace(symbol.ContainingNamespace?.Name))
            {
                symbol = symbol.ContainingNamespace;
                r = symbol.Name + separator + r;
            }
            return r;
        }

        byte GetMessageIdBase(IAssemblySymbol asm) => byte.Parse(asm.GetAttributes()
            .First(x => x.AttributeClass.Name.Contains("NetIndexed")).ConstructorArguments[0].ToCSharpString());

        void CreateActions(GeneratorExecutionContext context,
            Dictionary<INamedTypeSymbol, ushort> symbolToCode, string target)
        {
            try
            {
                bool isServer = target == "Server";
                context.AddSource($"{target}.Transport.gen.cs", $@" // Auto-generated code
using System;
using System.Collections.Generic;

namespace Core.{target};
public static class Hooks
{{
    [Core.{target}.Transport.Hook]
    static void RegisterTransport(Core.{target}.Transport transport)
    {{
        if (events == null)
            events = new();
        events[transport] = new Events();
        var evtHandler = events[transport];
{string.Join("", symbolToCode.Keys.Select(x => $@"
        transport.RegisterDataCallbackType<{GetFullName(x)}>(({(isServer ? "id, " : "")}data) => evtHandler.On_{GetFullName(x, '_')}?.Invoke({(isServer ? "id, " : "")}new global::{GetFullName(x)}().Receive(data)));"))}
    }}

    static Dictionary<Core.{target}.Transport, Events> events;
{string.Join("", symbolToCode.Keys.Select(x => $@"
    public static void Register(this Core.{target}.Transport transport, Action<{(isServer ? "int, " : "")}global::{GetFullName(x)}> action) => events[transport].On_{GetFullName(x, '_')} += action;"))}

    class Events
    {{{string.Join("", symbolToCode.Keys.Select(x => $@"
        public Action<{(isServer ? "int, " : "")}global::{GetFullName(x)}>? On_{GetFullName(x, '_')};"))}
    }}
}}
");
            }
            catch (Exception e)
            {
                context.AddSource($"{target}.Transport.gen.cs", "/* ERROR DURING CODEGEN\n"+e.Message+"*/");
            }
        }

        void CreateSerializers(GeneratorExecutionContext context,
            Dictionary<INamedTypeSymbol, ushort> symbolToCode)
        {
            try
            {
                var namespaces = new Dictionary<string, List<INamedTypeSymbol>>();
                namespaces[""] = new List<INamedTypeSymbol>();
                foreach (var symbol in symbolToCode.Keys)
                {
                    var fullname = GetFullName(symbol);
                    var ns = fullname.LastIndexOf('.') <= 0 ? "" : fullname.Substring(0, fullname.LastIndexOf('.'));
                    if (!namespaces.ContainsKey(ns))
                        namespaces[ns] = new();
                    namespaces[ns].Add(symbol);
                }

                context.AddSource("Serialization.gen.cs", $@" // Auto-generated code
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.CodeGen;
{string.Join("", namespaces[""].Select(t => $@"
[NetCode(0x{symbolToCode[t]:X4})]
public partial struct {t.Name} : INetMessageComm<{t.Name}>
{{
        public unsafe ArraySegment<byte> ToBytes(byte[] buffer)
        {{{MakeSerializeBody(t, symbolToCode[t])}
        }}
        
        public unsafe {t.Name} Receive(byte[] buffer)
        {{{MakeDeserializeBody(t)}
        }}
}}
"))}{string.Join("", namespaces.Keys.Where(x => x.Length > 0).Select(x => $@"
namespace {x}
{{{string.Join("", namespaces[x].Select(t => $@"
    [NetCode(0x{symbolToCode[t]:X4})]
    public partial struct {t.Name} : INetMessageComm<{t.Name}>
    {{
        public unsafe ArraySegment<byte> ToBytes(byte[] buffer)
        {{{MakeSerializeBody(t, symbolToCode[t])}
        }}
        
        public unsafe {t.Name} Receive(byte[] buffer)
        {{{MakeDeserializeBody(t)}
        }}
    }}"))}
}}
"))}
");
            }
            catch (Exception e)
            {
                context.AddSource($"Serialization.gen.cs", "/* ERROR DURING CODEGEN\n"+e.Message+"*/");
            }
        }

        string MakeSerializeBody(INamedTypeSymbol baseType, ushort code)
        {
            var hasMembers = baseType.GetMembers().Any(x => x.Kind == SymbolKind.Field);
            if (!hasMembers)
                return $@"
            fixed (void* bufferPtr = &buffer[0])
            Unsafe.Write(bufferPtr, 0x{code:X4});
            return new ArraySegment<byte>(buffer).Slice(0, 2);";
            return $@"
            fixed (void* bufferPtr = &buffer[0])
            fixed (void* thisPtr = &this)
            {{
                var bufferMsgPtr = (void*)((ushort*)bufferPtr + 1);
                Unsafe.Write(bufferPtr, 0x{code:X4});
                Unsafe.CopyBlock(bufferMsgPtr, thisPtr, (uint)sizeof({baseType.Name}) + 2);
            }}
            return new ArraySegment<byte>(buffer).Slice(0, sizeof({baseType.Name}) + 2);";
        }

        string MakeDeserializeBody(INamedTypeSymbol baseType)
        {
            var hasMembers = baseType.GetMembers().Any(x => x.Kind == SymbolKind.Field);
            if (!hasMembers)
                return $@"
            return default({baseType.Name});";
            return $@"
            fixed (void* bufferPtr = &buffer[0])
            fixed (void* msgPtr = &this)
            {{
                Unsafe.CopyBlock(msgPtr, bufferPtr, (uint)sizeof({baseType.Name}));
            }}
            return this;";
        }

        public void Initialize(GeneratorInitializationContext context)
        {
            // This doesnt do anything
        }

        public void Execute(GeneratorExecutionContext context)
        {
            var namedTypes = new List<INamedTypeSymbol>();
            GetAllTypesRecursive(context.Compilation.GlobalNamespace, namedTypes);
            var messageTypes = namedTypes
                .Where(x => x.AllInterfaces.Any(y => y.Name == "INetMessage")).ToList();
            foreach(var type in  messageTypes.Where(x => !x.IsUnmanagedType))
                context.ReportDiagnostic(Diagnostic.Create(new DiagnosticDescriptor(
                    "CG0003",
                    "CodeGen Skipped Type",
                    $"Skipped generating Code for Type {type.Name} in {context.Compilation.Assembly.Name}, as it is a managed Type",
                    "",
                    DiagnosticSeverity.Warning,
                    true), Location.None));

            messageTypes = messageTypes.Where(x => x.IsUnmanagedType).ToList();


            var typeToCode = new Dictionary<INamedTypeSymbol, ushort>();
            ushort c = 0;
            byte baseCode = 0;
            try
            {
                baseCode = GetMessageIdBase(context.Compilation.Assembly);
            }
            catch
            {
                context.ReportDiagnostic(Diagnostic.Create(new DiagnosticDescriptor(
                    "CG0001",
                    "CodeGen Precondition failed",
                    $"NetIndexedAttribute is not defined in Assembly {context.Compilation.Assembly.Name}",
                    "",
                    DiagnosticSeverity.Error,
                    true), Location.None));
                return;
            }

            foreach (var type in messageTypes)
                typeToCode[type] = (ushort)((ushort)(baseCode << 8) + (ushort)++c);

            try
            {
                CreateActions(context, typeToCode, "Client");
                CreateActions(context, typeToCode, "Server");
                CreateSerializers(context, typeToCode);
            }
            catch (Exception e)
            {
                context.ReportDiagnostic(Diagnostic.Create(new DiagnosticDescriptor(
                    "CG0002",
                    "CodeGen aborted",
                    $"Error during CodeGen: {e.StackTrace}",
                    "",
                    DiagnosticSeverity.Error,
                    true), Location.None));
            }
        }
    }
}
