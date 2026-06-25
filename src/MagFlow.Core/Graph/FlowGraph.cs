namespace MagFlow.Core.Graph;

public sealed class FlowGraph
{
    private readonly Dictionary<string, FlowNode> _nodes = new(StringComparer.Ordinal);
    private readonly Dictionary<string, FlowLink> _links = new(StringComparer.Ordinal);

    public IReadOnlyDictionary<string, FlowNode> Nodes => _nodes;
    public IReadOnlyDictionary<string, FlowLink> Links => _links;

    public void AddNode(FlowNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (!_nodes.TryAdd(node.Id, node))
        {
            throw new InvalidOperationException($"A node with id '{node.Id}' already exists.");
        }
    }

    public void AddLink(FlowLink link)
    {
        ArgumentNullException.ThrowIfNull(link);
        if (!_nodes.ContainsKey(link.FromNodeId) || !_nodes.ContainsKey(link.ToNodeId))
        {
            throw new InvalidOperationException("Both link endpoints must exist in the graph.");
        }

        if (!_links.TryAdd(link.Id, link))
        {
            throw new InvalidOperationException($"A link with id '{link.Id}' already exists.");
        }
    }

    public IEnumerable<FlowLink> IncomingLinks(string nodeId) =>
        _links.Values.Where(link => string.Equals(link.ToNodeId, nodeId, StringComparison.Ordinal));

    public IEnumerable<FlowLink> OutgoingLinks(string nodeId) =>
        _links.Values.Where(link => string.Equals(link.FromNodeId, nodeId, StringComparison.Ordinal));
}
