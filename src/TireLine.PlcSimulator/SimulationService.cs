using TireLine.PlcSimulator.Presses;

namespace TireLine.PlcSimulator;

/// <summary>Fait avancer l'atelier d'une seconde simulée à chaque seconde réelle.</summary>
internal sealed class SimulationService(CuringWorkshop workshop) : BackgroundService
{
    private static readonly TimeSpan Tick = TimeSpan.FromSeconds(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Tick);

        while (await timer.WaitForNextTickAsync(stoppingToken))
            workshop.Advance(Tick);
    }
}