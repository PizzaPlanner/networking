using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Core.CodeGen;

namespace Core;

public abstract class TransportBase<TAction>
{
    protected const int MAX_MESSAGE_SIZE = 510;
    protected byte[] buffer = new byte[MAX_MESSAGE_SIZE];

    protected abstract Type HookType { get; }
    private Dictionary<ushort, TAction?> actions;
    private Dictionary<Type, ushort> callbackTypes;

    public TransportBase()
    {
        actions = new Dictionary<ushort, TAction?>();
        callbackTypes = new Dictionary<Type, ushort>();

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (var type in assembly.GetTypes())
            {
                if (!typeof(INetMessage).IsAssignableFrom(type) || type.IsInterface)
                    continue;

                var code = type.GetCustomAttribute<NetCodeAttribute>()?.Id;
                if (!code.HasValue)
                    continue;

                callbackTypes[type] = code.Value;
            }

            foreach (var type in assembly.GetTypes())
            {
                var hook = type.GetMethods(BindingFlags.Static | BindingFlags.NonPublic)
                    .FirstOrDefault(x => (x.GetCustomAttributes(HookType, false)?.Length > 0));
                if (hook != default)
                {
                    if (hook.GetParameters().Length != 1 ||
                        !GetType().IsAssignableFrom(hook.GetParameters()[0].ParameterType))
                    {
                        throw new MethodAccessException(
                            $"Method {hook.Name} has invalid parameters for use with {HookType.Name}");
                    }
                    hook.Invoke(null, new object?[] { this });
                }
            }
        }
    }

    public void RegisterDataCallbackType<T>(TAction? onDataWrapper) where T : unmanaged, INetMessage, INetMessageComm<T>
    {
        if (!callbackTypes.TryGetValue(typeof(T), out var code) || actions.ContainsKey(code))
            return;

        actions[code] = onDataWrapper;
    }

    protected bool TryGetAction(ushort code, [MaybeNullWhen(false)] out TAction action)
    {
        return actions.TryGetValue(code, out action);
    }
}
