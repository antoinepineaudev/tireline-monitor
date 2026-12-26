using TireLine.PlcSimulator.Presses;

namespace TireLine.Tests;

public class PressSimulatorTests
{
    /// <summary>Presse sans aucun aléa : chaque test active seulement celui qu'il vérifie.</summary>
    private static readonly PressSettings Reliable = new()
    {
        StopProbability = 0,
        RejectProbability = 0,
        FaultProbability = 0,
        WearPerCycle = 0
    };

    [Fact]
    public void New_press_is_idle_at_ambient_temperature()
    {
        PressSimulator press = CreatePress(Reliable);

        Assert.Equal(PressSnapshot.Initial, press.Snapshot);
    }

    [Fact]
    public void Cycle_starts_with_a_new_tire_after_the_idle_time()
    {
        PressSimulator press = CreatePress(Reliable);

        Run(press, seconds: 4);
        Assert.Equal(PressState.Idle, press.Snapshot.State);

        Run(press, seconds: 1);
        Assert.Equal(PressState.Curing, press.Snapshot.State);
        Assert.Equal("P01-00001", press.Snapshot.TireId);
    }

    [Fact]
    public void Temperature_and_pressure_rise_during_curing()
    {
        PressSimulator press = CreatePress(Reliable);
        RunUntil(press, PressState.Curing);

        Run(press, seconds: 5);
        PressSnapshot early = press.Snapshot;
        Run(press, seconds: 20);
        PressSnapshot late = press.Snapshot;

        Assert.InRange(early.Temperature, 100, 140);
        Assert.InRange(late.Temperature, 168, 172);
        Assert.True(late.Pressure > early.Pressure);
        Assert.Equal(15, late.Pressure);
    }

    [Fact]
    public void Completed_cycle_counts_a_good_tire_and_keeps_its_values()
    {
        PressSimulator press = CreatePress(Reliable);

        CompleteCycle(press);

        PressSnapshot snapshot = press.Snapshot;
        Assert.Equal(PressState.Idle, snapshot.State);
        Assert.Equal(1, snapshot.GoodCount);
        Assert.Equal(0, snapshot.RejectCount);
        Assert.Equal("P01-00001", snapshot.TireId);
        Assert.InRange(snapshot.CycleTime, 29, 32);
        Assert.InRange(snapshot.Temperature, 168, 172);
    }

    [Fact]
    public void Tire_cured_below_the_minimum_temperature_is_rejected()
    {
        PressSimulator press = CreatePress(Reliable with { RejectProbability = 1 });

        CompleteCycle(press);

        Assert.True(press.Snapshot.Temperature < Reliable.MinCureTemperature);
        Assert.Equal(0, press.Snapshot.GoodCount);
        Assert.Equal(1, press.Snapshot.RejectCount);
    }

    [Fact]
    public void Fault_interrupts_the_cycle_and_loses_the_tire()
    {
        PressSimulator press = CreatePress(Reliable with { FaultProbability = 1 });

        RunUntil(press, PressState.Faulted);

        PressSnapshot snapshot = press.Snapshot;
        Assert.Contains(snapshot.FaultCode, FaultCodes.All);
        Assert.Equal(1, snapshot.RejectCount);
        Assert.True(snapshot.CycleTime < Reliable.CureSeconds);
    }

    [Fact]
    public void Repair_clears_the_fault()
    {
        PressSimulator press = CreatePress(Reliable with { FaultProbability = 1 });
        RunUntil(press, PressState.Faulted);

        Run(press, seconds: 44);
        Assert.Equal(PressState.Faulted, press.Snapshot.State);

        Run(press, seconds: 1);
        Assert.Equal(PressState.Idle, press.Snapshot.State);
        Assert.Equal(FaultCodes.None, press.Snapshot.FaultCode);
    }

    [Fact]
    public void Stopped_press_resumes_with_a_new_cycle()
    {
        PressSimulator press = CreatePress(Reliable with { StopProbability = 1 });
        RunUntil(press, PressState.Stopped);

        Run(press, seconds: 19);
        Assert.Equal(PressState.Stopped, press.Snapshot.State);

        Run(press, seconds: 1);
        Assert.Equal(PressState.Curing, press.Snapshot.State);
    }

    [Fact]
    public void Wear_makes_cycles_longer()
    {
        PressSimulator press = CreatePress(
            Reliable with { WearPerCycle = 0.5, MaxWearFaultProbability = 0 });

        CompleteCycle(press);
        double newPressCycle = press.Snapshot.CycleTime;
        CompleteCycle(press);
        CompleteCycle(press);
        double wornPressCycle = press.Snapshot.CycleTime;

        Assert.True(wornPressCycle > newPressCycle * 1.3);
    }

    [Fact]
    public void Same_seed_gives_the_same_production()
    {
        PressSimulator first = CreatePress(new PressSettings(), seed: 7);
        PressSimulator second = CreatePress(new PressSettings(), seed: 7);

        for (int i = 0; i < 3600; i++)
        {
            Run(first, seconds: 1);
            Run(second, seconds: 1);
            Assert.Equal(first.Snapshot, second.Snapshot);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Time_cannot_stand_still_or_go_backwards(int seconds)
    {
        PressSimulator press = CreatePress(Reliable);

        Assert.Throws<ArgumentOutOfRangeException>(() => press.Advance(TimeSpan.FromSeconds(seconds)));
    }

    private static PressSimulator CreatePress(PressSettings settings, int seed = 42) =>
        new("P01", settings, new Random(seed));

    private static void Run(PressSimulator press, int seconds)
    {
        for (int i = 0; i < seconds; i++)
            press.Advance(TimeSpan.FromSeconds(1));
    }

    private static void RunUntil(PressSimulator press, PressState state)
    {
        for (int i = 0; i < 1000; i++)
        {
            if (press.Snapshot.State == state)
                return;

            Run(press, seconds: 1);
        }

        Assert.Fail($"La presse n'a jamais atteint l'état {state}.");
    }

    private static void CompleteCycle(PressSimulator press)
    {
        RunUntil(press, PressState.Curing);
        RunUntil(press, PressState.Idle);
    }
}