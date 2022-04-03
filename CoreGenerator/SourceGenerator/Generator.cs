using System.Collections;
using System.Reflection;
using Microsoft.CodeAnalysis;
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

        public void Execute(GeneratorExecutionContext context)
        {
            var namedTypes = new List<INamedTypeSymbol>();
            GetAllTypesRecursive(context.Compilation.GlobalNamespace, namedTypes);
            var messageTypes = namedTypes
                .Where(x => x.IsUnmanagedType && x.AllInterfaces.Any(y => y.Name == "INetMessage")).ToList();
            // Build up the source code
            context.AddSource($"NetCode.gen.cs", $@" // Auto-generated code
namespace Core;

public enum NetCode : ushort
{{{string.Join(",", messageTypes.Select(x => $@"
    {GetFullName(x, '_')}"))}
}}
");

            context.AddSource("Server.Actions.gen.cs", $@" // Auto-generated code
namespace Core;

public partial class Server
{{
    void InitializeMessages()
    {{{string.Join("", messageTypes.Select(x => $@"
        actions[(ushort) NetCode.{GetFullName(x, '_')}] = (id, data) => On_{GetFullName(x, '_')}(id, new {GetFullName(x)}().Receive(data));"))}
    }}
{string.Join("", messageTypes.Select(x => $@"
    public Action<int, {GetFullName(x)}> On_{GetFullName(x, '_')};"))}
}}
");

            var namespaces = new Dictionary<string, List<string>>();
            namespaces[""] = new List<string>();
            foreach (var symbol in messageTypes)
            {
                var fullname = GetFullName(symbol);
                var ns = fullname.LastIndexOf('.') <= 0 ? "" : fullname.Substring(0, fullname.LastIndexOf('.'));
                if (!namespaces.ContainsKey(ns))
                    namespaces[ns] = new();
                namespaces[ns].Add(symbol.Name);
            }

            context.AddSource("INetMessage.Serialization.gen.cs", $@" // Auto-generated code
using Core;
{string.Join("", namespaces[""].Select(t => $@"
public partial struct {t} : INetMessageComm<{t}>
{{
    public ArraySegment<byte> ToBytes()
    {{
        return new ArraySegment<byte>();
    }}
    
    public {t} Receive(ArraySegment<byte> data)
    {{
        return this;
    }}
}}
"))}{string.Join("", namespaces.Keys.Where(x => x.Length > 0).Select(x => $@"
namespace {x}
{{{ string.Join("", namespaces[x].Select(t => $@"
    public partial struct {t} : INetMessageComm<{t}>
    {{
        public ArraySegment<byte> ToBytes()
        {{
            return new ArraySegment<byte>();
        }}
        
        public {t} Receive(ArraySegment<byte> data)
        {{
            return this;
        }}
    }}"))}
}}
"))}
");

        }

        public void Initialize(GeneratorInitializationContext context)
        {
            // messageTypes = new();
            // context.RegisterForSyntaxNotifications(() => new NetMessageFinder(messageTypes));
            // messageTypes.Add("test");
        }
    }

    public class NetMessageFinder : ISyntaxReceiver
    {
        private List<string> types;

        public NetMessageFinder(List<string> types) : base()
        {
            this.types = types;
        }

        public void OnVisitSyntaxNode(SyntaxNode syntaxNode)
        {
            types.Clear();
            if (syntaxNode is TypeDeclarationSyntax syntax &&
                (syntax?.BaseList?.Types.Any(x => x.GetText().ToString().Contains("INetMessage")) ?? false))
            {
                types.Add(syntaxNode.ToString());
            }
        }
    }
}
