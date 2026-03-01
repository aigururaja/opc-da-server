using OpcDaTestServer.ComServer;
using OpcDaTestServer.Configuration;
using OpcDaTestServer.Simulation;
using OpcDaTestServer.TagEngine;

namespace OpcDaTestServer;

class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        Console.WriteLine("=== OPC DA Test Server ===");
        Console.WriteLine();

        // Determine config path (default: config/server-config.xml next to exe)
        string configPath = args.FirstOrDefault(a => !a.StartsWith('/'))
            ?? Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "config", "server-config.xml");
        configPath = Path.GetFullPath(configPath);

        // Handle /regserver and /unregserver
        if (args.Any(a => a.Equals("/regserver", StringComparison.OrdinalIgnoreCase)))
        {
            var config = ConfigLoader.Load(configPath);
            ComRegistrar.Register(config.Server.ProgId, config.Server.Description);
            return;
        }

        if (args.Any(a => a.Equals("/unregserver", StringComparison.OrdinalIgnoreCase)))
        {
            var config = ConfigLoader.Load(configPath);
            ComRegistrar.Unregister(config.Server.ProgId);
            return;
        }

        // Normal run: load config, start simulation, register COM, run message pump
        Console.WriteLine($"Config: {configPath}");
        var serverConfig = ConfigLoader.Load(configPath);
        var tagStore = new TagStore(serverConfig);
        Console.WriteLine($"Tag store initialized: {tagStore.TagCount} tags");

        var simEngine = new SimulationEngine(tagStore);
        simEngine.Start();
        Console.WriteLine("Simulation engine started.");

        using var comHost = new ComHost(tagStore, simEngine);
        comHost.Run();

        simEngine.Dispose();
        Console.WriteLine("Server stopped.");
    }
}
