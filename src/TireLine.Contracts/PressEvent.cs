using System.Text.Json.Serialization;

namespace TireLine.Contracts;

/// <summary>Fait survenu sur une presse. Le champ « type » du JSON indique lequel.</summary>
/// <param name="PressName">Nom de la presse, par exemple « Press01 ».</param>
/// <param name="OccurredAt">Moment où le fait s'est produit, en UTC.</param>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(CycleCompleted), "cycleCompleted")]
[JsonDerivedType(typeof(FaultOccurred), "faultOccurred")]
[JsonDerivedType(typeof(PressStateChanged), "pressStateChanged")]
public abstract record PressEvent(string PressName, DateTimeOffset OccurredAt);