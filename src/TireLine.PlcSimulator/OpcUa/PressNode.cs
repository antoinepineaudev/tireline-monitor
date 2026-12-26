using Opc.Ua;
using Opc.Ua.Server.Fluent;
using TireLine.PlcSimulator.Presses;

namespace TireLine.PlcSimulator.OpcUa;

/// <summary>Représente une presse dans l'espace d'adressage OPC UA : un objet et ses variables.</summary>
internal sealed class PressNode
{
    private readonly IValueUpdater<int> _state;
    private readonly IValueUpdater<int> _faultCode;
    private readonly IValueUpdater<string> _tireId;
    private readonly IValueUpdater<double> _temperature;
    private readonly IValueUpdater<double> _pressure;
    private readonly IValueUpdater<double> _cycleTime;
    private readonly IValueUpdater<int> _goodCount;
    private readonly IValueUpdater<int> _rejectCount;

    public PressNode(INodeManagerBuilder builder, NodeId parentId, string name)
    {
        NodeId pressId = builder.AddObject(name, parentId).Node.NodeId;

        builder.AddVariable<int>("State", pressId).Bind(out _state);
        builder.AddVariable<int>("FaultCode", pressId).Bind(out _faultCode);
        builder.AddVariable<string>("TireId", pressId).Bind(out _tireId);
        builder.AddVariable<double>("Temperature", pressId).Bind(out _temperature);
        builder.AddVariable<double>("Pressure", pressId).Bind(out _pressure);
        builder.AddVariable<double>("CycleTime", pressId).Bind(out _cycleTime);
        builder.AddVariable<int>("GoodCount", pressId).Bind(out _goodCount);
        builder.AddVariable<int>("RejectCount", pressId).Bind(out _rejectCount);
    }

    /// <summary>Publie les valeurs de la presse et notifie les clients abonnés.</summary>
    public void Publish(PressSnapshot snapshot)
    {
        _state.SetValue((int)snapshot.State);
        _faultCode.SetValue(snapshot.FaultCode);
        _tireId.SetValue(snapshot.TireId);
        _temperature.SetValue(snapshot.Temperature);
        _pressure.SetValue(snapshot.Pressure);
        _cycleTime.SetValue(snapshot.CycleTime);
        _goodCount.SetValue(snapshot.GoodCount);
        _rejectCount.SetValue(snapshot.RejectCount);
    }
}