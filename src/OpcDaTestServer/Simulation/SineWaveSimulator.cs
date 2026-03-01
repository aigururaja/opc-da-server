using OpcDaTestServer.Configuration;

namespace OpcDaTestServer.Simulation;

public class SineWaveSimulator : ISimulator
{
    private readonly double _amplitude;
    private readonly double _period;
    private readonly double _offset;
    private readonly int _updateRate;
    private readonly string _dataType;
    private double _lastUpdate;

    public SineWaveSimulator(TagConfig config)
    {
        _amplitude = config.Amplitude;
        _period = config.Period > 0 ? config.Period : 10000;
        _offset = config.Offset;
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
        double radians = 2 * Math.PI * elapsedMs / _period;
        double value = _offset + _amplitude * Math.Sin(radians);
        return SimHelper.ConvertToType(value, _dataType);
    }
}
