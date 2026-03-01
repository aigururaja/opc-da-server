using OpcDaTestServer.Configuration;

namespace OpcDaTestServer.Simulation;

public class ConstantSimulator : ISimulator
{
    private readonly object _value;
    private readonly int _updateRate;
    private double _lastUpdate;
    private bool _firstUpdate = true;

    public ConstantSimulator(TagConfig config)
    {
        _updateRate = config.UpdateRate > 0 ? config.UpdateRate : 5000;
        _value = SimHelper.ParseConstant(config.Value, config.DataType);
    }

    public bool ShouldUpdate(double elapsedMs)
    {
        // Only send on first tick and periodically to confirm quality
        if (_firstUpdate || elapsedMs - _lastUpdate >= _updateRate)
        {
            _firstUpdate = false;
            _lastUpdate = elapsedMs;
            return true;
        }
        return false;
    }

    public object NextValue(double elapsedMs) => _value;
}
