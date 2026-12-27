namespace TireLine.PlcSimulator.Presses;

/// <summary>Presse de l'atelier : un nom, un moteur, et un signal émis à chaque mise à jour.</summary>
public sealed class Press(string name, PressSimulator simulator)
{
    /// <summary>Émis après chaque avancée, avec les nouvelles valeurs de la presse.</summary>
    public event Action<PressSnapshot>? Updated;

    public string Name { get; } = name;

    public PressSnapshot Snapshot => simulator.Snapshot;

    public void Advance(TimeSpan elapsed)
    {
        simulator.Advance(elapsed);
        Updated?.Invoke(simulator.Snapshot);
    }
}