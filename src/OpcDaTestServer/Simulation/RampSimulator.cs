using OpcDaTestServer.Configuration;

namespace OpcDaTestServer.Simulation;

public class RampSimulator : ISimulator
{
    private readonly double _min;
    private readonly double _max;
    private readonly double _increment;
    private readonly int _updateRate;
    private readonly string _dataType;
    private double _lastUpdate;
    private double _current;

    public RampSimulator(TagConfig config)
    {
        _min = config.Min;
        _max = config.Max > config.Min ? config.Max : config.Min + 100;
        _increment = config.Increment > 0 ? config.Increment : 1;
        _updateRate = config.UpdateRate > 0 ? config.UpdateRate : 1000;
        _dataType = config.DataType;
        _current = _min;
    }

    public bool ShouldUpdate(double elapsedMs)
    {
        if (elapsedMs - _lastUpdate >= _updateRate)
        {
            _lastUpdate = elapsedMs;
            return true;
        }
        return false;
    }

    public object NextValue(double elapsedMs)
    {
        double value = _current;
        _current += _increment;
        if (_current > _max)
            _current = _min;
        return SimHelper.ConvertToType(value, _dataType);
    }
}
