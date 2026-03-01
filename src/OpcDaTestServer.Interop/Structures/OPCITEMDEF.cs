using System.Runtime.InteropServices;

namespace OpcDaTestServer.Interop.Structures;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct OPCITEMDEF
{
    [MarshalAs(UnmanagedType.LPWStr)]
    public string szAccessPath;
    [MarshalAs(UnmanagedType.LPWStr)]
    public string szItemID;
    [MarshalAs(UnmanagedType.Bool)]
    public bool bActive;
    public int hClient;
    public int dwBlobSize;
    public IntPtr pBlob;
    public short vtRequestedDataType;
    public short wReserved;
}
