using OpcDaTestServer.Configuration;

namespace OpcDaTestServer.Simulation;

public class SquareWaveSimulator : ISimulator
{
    private readonly double _min;
    private readonly double _max;
    private readonly double _period;
    private readonly int _updateRate;
    private readonly string _dataType;
    private double _lastUpdate;

    public SquareWaveSimulator(TagConfig config)
    {
        _min = config.Min;
        _max = config.Max > config.Min ? config.Max : 1;
        _period = config.Period > 0 ? config.Period : 5000;
        _updateRate = config.UpdateRate > 0 ? config.UpdateRate : 500;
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
        // High for first half of period, low for second half
        double phase = elapsedMs % _period;
        double value = phase < (_period / 2) ? _max : _min;

        if (_dataType.Equals("Boolean", StringComparison.OrdinalIgnoreCase) ||
            _dataType.Equals("Bool", StringComparison.OrdinalIgnoreCase))
            return value > 0;

        return SimHelper.ConvertToType(value, _dataType);
    }
}
