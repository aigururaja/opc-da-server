using OpcDaTestServer.Configuration;
using OpcDaTestServer.TagEngine;

namespace OpcDaTestServer.Simulation;

public class SimulationEngine : IDisposable
{
    private readonly TagStore _tagStore;
    private readonly Dictionary<string, ISimulator> _simulators = new();
    private readonly HashSet<string> _writableTags = new();
    private Timer? _timer;
    private readonly DateTime _startTime;

    public SimulationEngine(TagStore tagStore)
    {
        _tagStore = tagStore;
        _startTime = DateTime.UtcNow;

        foreach (var (itemId, node) in tagStore.GetAllLeaves())
        {
            if (node.SimConfig == null) continue;

            var sim = CreateSimulator(node.SimConfig);
            _simulators[itemId] = sim;

            if (node.SimConfig.SimType.Equals("Writable", StringComparison.OrdinalIgnoreCase))
                _writableTags.Add(itemId);
        }
    }

    private static ISimulator CreateSimulator(TagConfig config)
    {
        return config.SimType.ToLowerInvariant() switch
        {
            "random" => new RandomSimulator(config),
            "sine" => new SineWaveSimulator(config),
            "ramp" => new RampSimulator(config),
            "constant" => new ConstantSimulator(config),
            "squarewave" => new SquareWaveSimulator(config),
            "writable" => new WritableSimulator(config),
            _ => new ConstantSimulator(config)
        };
    }

    public void Start()
    {
        _timer = new Timer(Tick, null, 0, 100);
    }

    private void Tick(object? state)
    {
        double elapsed = (DateTime.UtcNow - _startTime).TotalMilliseconds;

        foreach (var (itemId, simulator) in _simulators)
        {
            // Don't overwrite writable tags with simulated values
            if (_writableTags.Contains(itemId)) continue;

            if (simulator.ShouldUpdate(elapsed))
            {
                object value = simulator.NextValue(elapsed);
                _tagStore.UpdateValue(itemId, value);
            }
        }
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}
