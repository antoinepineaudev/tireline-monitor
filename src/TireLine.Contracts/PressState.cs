using System.Text.Json.Serialization;

namespace TireLine.Contracts;

/// <summary>État d'une presse, écrit en toutes lettres dans les messages.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<PressState>))]
public enum PressState
{
    Idle = 0,
    Curing = 1,
    Stopped = 2,
    Faulted = 3
}