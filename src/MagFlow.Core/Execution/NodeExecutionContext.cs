namespace MagFlow.Core.Execution;

public sealed class NodeExecutionContext
{
    private readonly Dictionary<string, object?> _values = new(StringComparer.Ordinal);

    public IReadOnlyDictionary<string, object?> Values => _values;

    public T? Get<T>(string key) => _values.TryGetValue(key, out var value) ? (T?)value : default;

    public void Set(string key, object? value) => _values[key] = value;
}
