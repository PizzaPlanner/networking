using System.Collections;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;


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

namespace Core.{target};
public static class Hooks
{{
    [Core.CodeGen.{target}TransportHook]
    static void Register(Core.{target}.Transport transport)
    {{{string.Join("", symbolToCode.Keys.Select(x => $@"
        transport.RegisterDataCallbackType<{GetFullName(x)}>(({(isServer ? "id, " : "")}data) => On_{GetFullName(x, '_')}?.Invoke({(isServer ? "id, " : "")}new global::{GetFullName(x)}().Receive(data)));"))}
    }}
{string.Join("", symbolToCode.Keys.Select(x => $@"
    public static Action<{(isServer ? "int, " : "")}global::{GetFullName(x)}> On_{GetFullName(x, '_')};"))}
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
using System.Runtime.InteropServices;
using Core;
using Core.CodeGen;
{string.Join("", namespaces[""].Select(t => $@"
[NetCode(0x{symbolToCode[t]:X4})]
public partial struct {t.Name} : INetMessageComm<{t.Name}>
{{
    public ArraySegment<byte> ToBytes()
    {{{MakeSerializeBody(t, symbolToCode[t])}
    }}
    
    public {t} Receive(ArraySegment<byte> data)
    {{
        return this;
    }}
}}
"))}{string.Join("", namespaces.Keys.Where(x => x.Length > 0).Select(x => $@"
namespace {x}
{{{string.Join("", namespaces[x].Select(t => $@"
    [NetCode(0x{symbolToCode[t]:X4})]
    public partial struct {t.Name} : INetMessageComm<{t.Name}>
    {{
        public ArraySegment<byte> ToBytes()
        {{{MakeSerializeBody(t, symbolToCode[t])}
        }}
        
        public {t.Name} Receive(ArraySegment<byte> data)
        {{
            return this;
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
            return $@"
var length = 2;
var data = new byte[length];
data[0] = {(code & 0xFF00) >> 8};
data[1] = {(code & 0x00FF) >> 0};
return new ArraySegment<byte>(data);";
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
                .Where(x => x.IsUnmanagedType && x.AllInterfaces.Any(y => y.Name == "INetMessage")).ToList();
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
