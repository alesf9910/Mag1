using MagFlow.Core.Graph;

namespace MagFlow.Sdk;

public sealed record NodePackageManifest(
    string PackageId,
    string Name,
    string Version,
    string Vendor,
    IReadOnlyList<NodeDefinition> Nodes);
