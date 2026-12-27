using TireLine.PlcSimulator.Presses;

namespace TireLine.Tests;

public class CuringWorkshopTests
{
    [Fact]
    public void Every_press_publishes_its_values_at_each_step()
    {
        var workshop = new CuringWorkshop(pressCount: 4, startedAt: new DateTime(2027, 1, 4, 8, 0, 0));
        var updatedPresses = new List<string>();
        foreach (Press press in workshop.Presses)
            press.Updated += _ => updatedPresses.Add(press.Name);

        workshop.Advance(TimeSpan.FromSeconds(1));

        string[] expected = ["Press01", "Press02", "Press03", "Press04"];
        Assert.Equal(expected, updatedPresses);
    }

    [Fact]
    public void Tire_ids_differ_from_one_launch_to_the_next()
    {
        string firstLaunch = FirstTireId(new DateTime(2027, 1, 4, 8, 0, 0));
        string secondLaunch = FirstTireId(new DateTime(2027, 1, 4, 8, 0, 1));

        Assert.Equal("P01-270104080000-00001", firstLaunch);
        Assert.Equal("P01-270104080001-00001", secondLaunch);
    }

    private static string FirstTireId(DateTime startedAt)
    {
        var workshop = new CuringWorkshop(pressCount: 1, startedAt);
        Press press = workshop.Presses[0];

        while (press.Snapshot.TireId == string.Empty)
            workshop.Advance(TimeSpan.FromSeconds(1));

        return press.Snapshot.TireId;
    }
}