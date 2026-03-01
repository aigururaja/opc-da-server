using System.Runtime.InteropServices;

namespace OpcDaTestServer.Interop.Structures;

[StructLayout(LayoutKind.Sequential)]
public struct OPCITEMRESULT
{
    public int hServer;
    public short vtCanonicalDataType;
    public short wReserved;
    public int dwAccessRights;
    public int dwBlobSize;
    public IntPtr pBlob;
}
