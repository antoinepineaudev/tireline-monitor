using Microsoft.Extensions.Options;
using Opc.Ua;
using Opc.Ua.Server;

namespace TireLine.PlcSimulator.OpcUa;

/// <summary>Crée le <see cref="PressNodeManager"/> au démarrage du serveur OPC UA.</summary>
internal sealed class PressNodeManagerFactory(IOptions<SimulatorOptions> options) : IAsyncNodeManagerFactory
{
    public ArrayOf<string> NamespacesUris => [PressNodeManager.NamespaceUri];

    public ValueTask<IAsyncNodeManager> CreateAsync(
        IServerInternal server,
        ApplicationConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        IAsyncNodeManager nodeManager =
            new PressNodeManager(server, configuration, options.Value.PressCount);

        return ValueTask.FromResult(nodeManager);
    }
}