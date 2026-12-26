namespace TireLine.PlcSimulator.Presses;

/// <summary>Codes de panne publiés par une presse.</summary>
public static class FaultCodes
{
    public const int None = 0;
    public const int HeatingFailure = 101;
    public const int PressureLeak = 102;
    public const int MoldJam = 103;

    /// <summary>Codes qu'une panne peut prendre.</summary>
    public static IReadOnlyList<int> All { get; } = [HeatingFailure, PressureLeak, MoldJam];
}