namespace MagFlow.Core.Graph;

public sealed record NodeDefinition(
    string TypeId,
    string DisplayName,
    string Category,
    string Description,
    IReadOnlyList<NodePort> Inputs,
    IReadOnlyList<NodePort> Outputs);
