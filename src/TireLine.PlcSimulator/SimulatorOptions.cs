namespace TireLine.PlcSimulator;

/// <summary>Réglages du simulateur, lus dans la section « Simulator » de la configuration.</summary>
public sealed class SimulatorOptions
{
    public const string SectionName = "Simulator";

    public int PressCount { get; set; } = 4;
}