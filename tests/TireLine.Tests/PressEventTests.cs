using System.Text.Json;
using TireLine.Contracts;

namespace TireLine.Tests;

public class PressEventTests
{
    private static readonly DateTimeOffset Now = new(2027, 1, 4, 8, 0, 0, TimeSpan.Zero);

    public static TheoryData<PressEvent> AllEvents =>
    [
        new CycleCompleted("Press01", Now, "P01-00001", IsGood: true, CycleTime: 30.4, Temperature: 170.2, Pressure: 15),
        new FaultOccurred("Press02", Now, FaultCode: 101, LostTireId: "P02-00007", Temperature: 142.5, Pressure: 14.8),
        new FaultOccurred("Press03", Now, FaultCode: 103, LostTireId: null, Temperature: 21.3, Pressure: 0),
        new PressStateChanged("Press04", Now, PressState.Idle, PressState.Curing)
    ];

    [Theory]
    [MemberData(nameof(AllEvents))]
    public void Event_is_unchanged_after_a_round_trip_through_json(PressEvent original)
    {
        string json = Serialize(original);

        PressEvent? received = JsonSerializer.Deserialize<PressEvent>(json, JsonSerializerOptions.Web);

        Assert.Equal(original, received);
    }

    [Fact]
    public void Json_message_has_the_expected_shape()
    {
        var stateChanged = new PressStateChanged("Press01", Now, PressState.Curing, PressState.Faulted);

        string json = Serialize(stateChanged);

        const string expected = """
            {
              "type": "pressStateChanged",
              "previousState": "Curing",
              "newState": "Faulted",
              "pressName": "Press01",
              "occurredAt": "2027-01-04T08:00:00+00:00"
            }
            """;
        Assert.True(JsonElement.DeepEquals(Parse(expected), Parse(json)), json);
    }

    private static string Serialize(PressEvent pressEvent) =>
        JsonSerializer.Serialize(pressEvent, JsonSerializerOptions.Web);

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;
}