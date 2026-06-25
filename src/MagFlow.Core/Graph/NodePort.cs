namespace MagFlow.Core.Graph;

public enum PortDirection
{
    Input,
    Output
}

public sealed record NodePort(
    string Id,
    string Name,
    string DataType,
    PortDirection Direction,
    bool AllowsMultipleLinks = false);
