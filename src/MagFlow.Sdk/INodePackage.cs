using MagFlow.Core.Execution;

namespace MagFlow.Sdk;

public interface INodePackage
{
    NodePackageManifest Manifest { get; }

    IEnumerable<INodeExecutor> CreateExecutors(IServiceProvider services);
}
