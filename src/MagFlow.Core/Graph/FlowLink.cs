namespace MagFlow.Core.Graph;

public sealed record FlowLink(
    string Id,
    string FromNodeId,
    string FromPortId,
    string ToNodeId,
    string ToPortId);
