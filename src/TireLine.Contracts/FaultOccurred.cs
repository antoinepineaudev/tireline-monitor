namespace TireLine.Contracts;

/// <summary>Une presse est tombée en panne.</summary>
/// <param name="FaultCode">Code de panne donné par l'automate.</param>
/// <param name="LostTireId">Pneu perdu dans la panne, ou null si la presse était vide.</param>
/// <param name="Temperature">Température au moment de la panne, en °C.</param>
/// <param name="Pressure">Pression au moment de la panne, en bar.</param>
public sealed record FaultOccurred(
    string PressName,
    DateTimeOffset OccurredAt,
    int FaultCode,
    string? LostTireId,
    double Temperature,
    double Pressure)
    : PressEvent(PressName, OccurredAt);