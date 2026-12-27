using Opc.Ua;
using Opc.Ua.Server;
using TireLine.PlcSimulator.Presses;

namespace TireLine.PlcSimulator.OpcUa;

/// <summary>Crée le <see cref="PressNodeManager"/> au démarrage du serveur OPC UA.</summary>
internal sealed class PressNodeManagerFactory(CuringWorkshop workshop) : IAsyncNodeManagerFactory
{
    public ArrayOf<string> NamespacesUris => [PressNodeManager.NamespaceUri];

    public ValueTask<IAsyncNodeManager> CreateAsync(
        IServerInternal server,
        ApplicationConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        IAsyncNodeManager nodeManager = new PressNodeManager(server, configuration, workshop);

        return ValueTask.FromResult(nodeManager);
    }
}