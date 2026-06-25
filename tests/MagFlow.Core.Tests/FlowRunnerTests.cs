using MagFlow.Core.Execution;
using MagFlow.Core.Graph;
using Xunit;

namespace MagFlow.Core.Tests;

public sealed class FlowRunnerTests
{
    [Fact]
    public void TopologicalSortOrdersDependenciesBeforeConsumers()
    {
        var graph = new FlowGraph();
        graph.AddNode(new FlowNode("a", "const", "A", 0, 0, new Dictionary<string, object?>()));
        graph.AddNode(new FlowNode("b", "log", "B", 240, 0, new Dictionary<string, object?>()));
        graph.AddLink(new FlowLink("a-b", "a", "value", "b", "input"));

        var ordered = FlowRunner.TopologicalSort(graph);

        Assert.Collection(ordered,
            node => Assert.Equal("a", node.Id),
            node => Assert.Equal("b", node.Id));
    }
}
