using OpcDaTestServer.Configuration;

namespace OpcDaTestServer.Simulation;

public class RandomSimulator : ISimulator
{
    private readonly Random _rng = new();
    private readonly double _min;
    private readonly double _max;
    private readonly int _updateRate;
    private readonly string _dataType;
    private double _lastUpdate;

    public RandomSimulator(TagConfig config)
    {
        _min = config.Min;
        _max = config.Max;
        _updateRate = config.UpdateRate > 0 ? config.UpdateRate : 1000;
        _dataType = config.DataType;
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
        double value = _min + _rng.NextDouble() * (_max - _min);
        return SimHelper.ConvertToType(value, _dataType);
    }
}
