namespace TireLine.Contracts;

/// <summary>Une cuisson est allée à son terme : un pneu sort de la presse, bon ou rebuté.</summary>
/// <param name="TireId">Numéro du pneu cuit.</param>
/// <param name="IsGood">Vrai si le pneu est bon, faux s'il est rebuté.</param>
/// <param name="CycleTime">Durée de la cuisson, en secondes.</param>
/// <param name="Temperature">Température en fin de cuisson, en °C.</param>
/// <param name="Pressure">Pression en fin de cuisson, en bar.</param>
public sealed record CycleCompleted(
    string PressName,
    DateTimeOffset OccurredAt,
    string TireId,
    bool IsGood,
    double CycleTime,
    double Temperature,
    double Pressure)
    : PressEvent(PressName, OccurredAt);