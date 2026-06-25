using MagFlow.Core.Graph;

namespace MagFlow.Core.Execution;

public interface INodeExecutor
{
    string TypeId { get; }

    ValueTask ExecuteAsync(FlowNode node, NodeExecutionContext context, CancellationToken cancellationToken);
}
