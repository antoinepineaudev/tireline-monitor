namespace TireLine.PlcSimulator.Presses;

/// <summary>Réglages physiques et aléatoires d'une presse. Durées raccourcies pour la démonstration.</summary>
public sealed record PressSettings
{
    // Durées, en secondes
    public double CureSeconds { get; init; } = 30;
    public double IdleSeconds { get; init; } = 5;
    public double StopSeconds { get; init; } = 20;
    public double RepairSeconds { get; init; } = 45;

    // Consignes de cuisson
    public double AmbientTemperature { get; init; } = 20;
    public double CureTemperature { get; init; } = 170;
    public double MinCureTemperature { get; init; } = 165;
    public double CurePressure { get; init; } = 15;

    // Aléas, tirés une fois par cycle (0 = jamais, 1 = toujours)
    public double StopProbability { get; init; } = 0.05;
    public double RejectProbability { get; init; } = 0.04;
    public double FaultProbability { get; init; } = 0.01;

    // Usure, de 0 (presse neuve ou réparée) à 1 : elle ralentit les cycles et favorise les pannes
    public double WearPerCycle { get; init; } = 0.02;
    public double MaxWearSlowdown { get; init; } = 0.4;
    public double MaxWearFaultProbability { get; init; } = 0.15;
}