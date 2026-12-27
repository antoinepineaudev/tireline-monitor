namespace TireLine.PlcSimulator.Presses;

/// <summary>Atelier de cuisson : crée les presses et les fait avancer ensemble.</summary>
public sealed class CuringWorkshop
{
    /// <param name="pressCount">Nombre de presses de l'atelier.</param>
    /// <param name="startedAt">Heure de lancement, qui rend les numéros de pneus uniques d'un lancement à l'autre.</param>
    public CuringWorkshop(int pressCount, DateTime startedAt)
    {
        var settings = new PressSettings();

        Presses = Enumerable.Range(1, pressCount)
            .Select(number => new Press(
                $"Press{number:D2}",
                new PressSimulator($"P{number:D2}-{startedAt:yyMMddHHmmss}", settings, new Random())))
            .ToList();
    }

    public IReadOnlyList<Press> Presses { get; }

    public void Advance(TimeSpan elapsed)
    {
        foreach (Press press in Presses)
            press.Advance(elapsed);
    }
}