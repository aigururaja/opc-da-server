using System.Runtime.InteropServices;

namespace OpcDaTestServer.Interop.Interfaces;

[ComVisible(true)]
[Guid("B196B285-BAB4-101A-B69C-00AA00341D07")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IEnumConnectionPoints
{
    [PreserveSig]
    int Next(
        [In] int celt,
        [Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)]
        IConnectionPoint[] rgelt,
        [Out] out int pceltFetched);

    void Skip([In] int celt);
    void Reset();
    void Clone([Out] out IEnumConnectionPoints ppEnum);
}
