using MagFlow.Core.Graph;

namespace MagFlow.Core.Execution;

public sealed class FlowRunner(IEnumerable<INodeExecutor> executors)
{
    private readonly Dictionary<string, INodeExecutor> _executors = executors.ToDictionary(executor => executor.TypeId, StringComparer.Ordinal);

    public async ValueTask<NodeExecutionContext> RunAsync(FlowGraph graph, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(graph);
        var context = new NodeExecutionContext();

        foreach (var node in TopologicalSort(graph))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!_executors.TryGetValue(node.TypeId, out var executor))
            {
                throw new InvalidOperationException($"No executor registered for node type '{node.TypeId}'.");
            }

            await executor.ExecuteAsync(node, context, cancellationToken).ConfigureAwait(false);
        }

        return context;
    }

    public static IReadOnlyList<FlowNode> TopologicalSort(FlowGraph graph)
    {
        var indegree = graph.Nodes.Values.ToDictionary(node => node.Id, _ => 0, StringComparer.Ordinal);
        foreach (var link in graph.Links.Values)
        {
            indegree[link.ToNodeId]++;
        }

        var ready = new Queue<FlowNode>(graph.Nodes.Values.Where(node => indegree[node.Id] == 0));
        var ordered = new List<FlowNode>();

        while (ready.Count > 0)
        {
            var node = ready.Dequeue();
            ordered.Add(node);

            foreach (var link in graph.OutgoingLinks(node.Id))
            {
                indegree[link.ToNodeId]--;
                if (indegree[link.ToNodeId] == 0)
                {
                    ready.Enqueue(graph.Nodes[link.ToNodeId]);
                }
            }
        }

        if (ordered.Count != graph.Nodes.Count)
        {
            throw new InvalidOperationException("The graph contains at least one cycle.");
        }

        return ordered;
    }
}
