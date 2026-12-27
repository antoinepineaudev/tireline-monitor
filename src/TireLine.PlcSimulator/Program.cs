using Microsoft.Extensions.Options;
using TireLine.PlcSimulator;
using TireLine.PlcSimulator.OpcUa;
using TireLine.PlcSimulator.Presses;

var builder = Host.CreateApplicationBuilder(args);

// Affiche les adresses et chemins dans les logs OPC UA (masqués par défaut).
builder.Logging.EnableOpcUaRedaction();

builder.Services.Configure<SimulatorOptions>(
    builder.Configuration.GetSection(SimulatorOptions.SectionName));

// Un seul atelier, partagé entre la simulation et le serveur OPC UA.
builder.Services.AddSingleton(services =>
{
    SimulatorOptions options = services.GetRequiredService<IOptions<SimulatorOptions>>().Value;
    return new CuringWorkshop(options.PressCount, DateTime.Now);
});

builder.Services
    .AddOpcUa()
    .AddServer(builder.Configuration)
    .AddNodeManager<PressNodeManagerFactory>();

builder.Services.AddHostedService<SimulationService>();

await builder.Build().RunAsync();