using Opc.Ua;
using Opc.Ua.Server;
using Opc.Ua.Server.Fluent;
using TireLine.PlcSimulator.Presses;

namespace TireLine.PlcSimulator.OpcUa;

/// <summary>Construit l'espace d'adressage de l'atelier de cuisson et ses presses.</summary>
internal sealed class PressNodeManager(
    IServerInternal server,
    ApplicationConfiguration configuration,
    int pressCount)
    : FluentNodeManagerBase(server, configuration, NamespaceUri)
{
    public const string NamespaceUri = "urn:tireline:curing";

    private readonly List<PressNode> _presses = [];

    protected override ValueTask ConfigureAsync(
        INodeManagerBuilder builder,
        CancellationToken cancellationToken)
    {
        NodeId workshopId = builder.AddFolder("CuringWorkshop").Node.NodeId;

        for (int number = 1; number <= pressCount; number++)
        {
            var press = new PressNode(builder, workshopId, $"Press{number:D2}");
            press.Publish(PressSnapshot.Initial);
            _presses.Add(press);
        }

        return ValueTask.CompletedTask;
    }
}