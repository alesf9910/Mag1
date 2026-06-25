namespace MagFlow.Core.Graph;

public sealed record FlowNode(
    string Id,
    string TypeId,
    string Label,
    double X,
    double Y,
    IReadOnlyDictionary<string, object?> Parameters);
