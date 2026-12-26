namespace TireLine.PlcSimulator.Presses;

/// <summary>État d'une presse, tel qu'un automate le publierait.</summary>
public enum PressState
{
    Idle = 0,
    Curing = 1,
    Stopped = 2,
    Faulted = 3
}