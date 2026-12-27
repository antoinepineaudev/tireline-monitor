namespace TireLine.Contracts;

/// <summary>Une presse est passée d'un état à un autre.</summary>
/// <param name="PreviousState">État que la presse vient de quitter.</param>
/// <param name="NewState">État dans lequel elle entre.</param>
public sealed record PressStateChanged(
    string PressName,
    DateTimeOffset OccurredAt,
    PressState PreviousState,
    PressState NewState)
    : PressEvent(PressName, OccurredAt);