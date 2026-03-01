using OpcDaTestServer.Configuration;

namespace OpcDaTestServer.Simulation;

/// <summary>
/// Writable tags don't auto-generate values.
/// The tag store keeps whatever value was last written by a client.
/// We only send the initial value on first tick.
/// </summary>
public class WritableSimulator : ISimulator
{
    private bool _initialized;

    public WritableSimulator(TagConfig config)
    {
        // No simulation config needed — value comes from client writes
    }

    public bool ShouldUpdate(double elapsedMs)
    {
        // Only trigger once to set the initial timestamp
        if (!_initialized)
        {
            _initialized = true;
            return true;
        }
        return false;
    }

    public object NextValue(double elapsedMs)
    {
        // The actual value is managed by TagStore.WriteValue
        // Return a dummy — this won't overwrite because SimulationEngine
        // only calls UpdateValue for non-Writable simulators
        return 0;
    }
}
