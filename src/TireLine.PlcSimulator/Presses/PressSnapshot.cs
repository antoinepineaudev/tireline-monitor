namespace TireLine.PlcSimulator.Presses;

/// <summary>Photo de toutes les valeurs d'une presse à un instant donné.</summary>
public sealed record PressSnapshot(
    PressState State,
    int FaultCode,
    string TireId,
    double Temperature,
    double Pressure,
    double CycleTime,
    int GoodCount,
    int RejectCount)
{
    /// <summary>Presse au repos, à température ambiante, avant son premier cycle.</summary>
    public static PressSnapshot Initial { get; } = new(
        PressState.Idle,
        FaultCode: 0,
        TireId: string.Empty,
        Temperature: 20.0,
        Pressure: 0.0,
        CycleTime: 0.0,
        GoodCount: 0,
        RejectCount: 0);
}