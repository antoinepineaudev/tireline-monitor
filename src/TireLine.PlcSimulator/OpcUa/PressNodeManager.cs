using Opc.Ua;
using Opc.Ua.Server;
using Opc.Ua.Server.Fluent;
using TireLine.PlcSimulator.Presses;

namespace TireLine.PlcSimulator.OpcUa;

/// <summary>Construit l'espace d'adressage de l'atelier de cuisson et ses presses.</summary>
internal sealed class PressNodeManager(
    IServerInternal server,
    ApplicationConfiguration configuration,
    CuringWorkshop workshop)
    : FluentNodeManagerBase(server, configuration, NamespaceUri)
{
    public const string NamespaceUri = "urn:tireline:curing";

    protected override ValueTask ConfigureAsync(
        INodeManagerBuilder builder,
        CancellationToken cancellationToken)
    {
        NodeId workshopId = builder.AddFolder("CuringWorkshop").Node.NodeId;

        foreach (Press press in workshop.Presses)
        {
            var node = new PressNode(builder, workshopId, press.Name);
            node.Publish(press.Snapshot);
            press.Updated += node.Publish;
        }

        return ValueTask.CompletedTask;
    }
}