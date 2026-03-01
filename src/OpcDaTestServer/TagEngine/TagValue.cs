using OpcDaTestServer.Interop.Constants;

namespace OpcDaTestServer.TagEngine;

public class TagValue
{
    public object? Value { get; set; }
    public short Quality { get; set; } = OpcQuality.Good;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static readonly TagValue Bad = new()
    {
        Value = null,
        Quality = OpcQuality.Bad,
        Timestamp = DateTime.UtcNow
    };
}
