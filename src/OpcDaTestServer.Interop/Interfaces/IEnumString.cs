using System.Runtime.InteropServices;

namespace OpcDaTestServer.Interop.Interfaces;

[ComVisible(true)]
[Guid("00000101-0000-0000-C000-000000000046")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IEnumString
{
    [PreserveSig]
    int Next(
        [In] int celt,
        [Out] IntPtr rgelt,
        [Out] out int pceltFetched);

    void Skip([In] int celt);
    void Reset();
    void Clone([Out, MarshalAs(UnmanagedType.IUnknown)] out object ppUnk);
}
