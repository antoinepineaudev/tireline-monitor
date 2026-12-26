using TireLine.PlcSimulator;
using TireLine.PlcSimulator.OpcUa;

var builder = Host.CreateApplicationBuilder(args);

// Affiche les adresses et chemins dans les logs OPC UA (masqués par défaut).
builder.Logging.EnableOpcUaRedaction();

builder.Services.Configure<SimulatorOptions>(
    builder.Configuration.GetSection(SimulatorOptions.SectionName));

builder.Services
    .AddOpcUa()
    .AddServer(builder.Configuration)
    .AddNodeManager<PressNodeManagerFactory>();

await builder.Build().RunAsync();