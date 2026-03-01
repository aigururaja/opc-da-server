using System.Runtime.InteropServices;

namespace OpcDaTestServer.Interop.Structures;

/// <summary>
/// OPCITEMSTATE — native layout (not safe to use Marshal.SizeOf due to alignment).
/// Native layout: hClient(4) + ftTimeStamp(8) + wQuality(2) + wReserved(2) = 16 bytes
/// followed by a VARIANT (24 bytes on x64, 16 on x86).
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct OPCITEMSTATE
{
    public int hClient;
    public long ftTimeStamp;    // FILETIME as Int64
    public short wQuality;
    public short wReserved;
}
