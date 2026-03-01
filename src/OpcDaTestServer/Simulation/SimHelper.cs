using System.Globalization;

namespace OpcDaTestServer.Simulation;

public static class SimHelper
{
    public static object ConvertToType(double value, string dataType)
    {
        return dataType.ToLowerInvariant() switch
        {
            "int16" or "short" => (object)(short)value,
            "int32" or "int" => (int)value,
            "float" or "single" => (float)value,
            "double" => value,
            "boolean" or "bool" => value > 0,
            "byte" => (byte)Math.Clamp(value, 0, 255),
            "uint16" or "ushort" => (ushort)Math.Clamp(value, 0, ushort.MaxValue),
            "uint32" or "uint" => (uint)Math.Clamp(value, 0, uint.MaxValue),
            "string" => value.ToString("F2", CultureInfo.InvariantCulture),
            _ => (int)value
        };
    }

    public static object ParseConstant(string? text, string dataType)
    {
        if (string.IsNullOrEmpty(text)) text = "0";

        return dataType.ToLowerInvariant() switch
        {
            "int16" or "short" =>
                short.TryParse(text, CultureInfo.InvariantCulture, out var s) ? (object)s : (short)0,
            "int32" or "int" =>
                int.TryParse(text, CultureInfo.InvariantCulture, out var i) ? (object)i : 0,
            "float" or "single" =>
                float.TryParse(text, CultureInfo.InvariantCulture, out var f) ? (object)f : 0f,
            "double" =>
                double.TryParse(text, CultureInfo.InvariantCulture, out var d) ? (object)d : 0.0,
            "boolean" or "bool" =>
                bool.TryParse(text, out var b) && b,
            "string" => text,
            "byte" =>
                byte.TryParse(text, CultureInfo.InvariantCulture, out var by) ? (object)by : (byte)0,
            "uint16" or "ushort" =>
                ushort.TryParse(text, CultureInfo.InvariantCulture, out var us) ? (object)us : (ushort)0,
            "uint32" or "uint" =>
                uint.TryParse(text, CultureInfo.InvariantCulture, out var ui) ? (object)ui : 0u,
            _ =>
                int.TryParse(text, CultureInfo.InvariantCulture, out var def) ? (object)def : 0
        };
    }
}
