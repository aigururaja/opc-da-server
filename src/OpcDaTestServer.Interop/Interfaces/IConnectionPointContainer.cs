using System.Runtime.InteropServices;

namespace OpcDaTestServer.Interop.Interfaces;

[ComVisible(true)]
[Guid("B196B284-BAB4-101A-B69C-00AA00341D07")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IConnectionPointContainer
{
    void EnumConnectionPoints(
        [Out, MarshalAs(UnmanagedType.IUnknown)] out object ppEnum);

    void FindConnectionPoint(
        [In] ref Guid riid,
        [Out] out IConnectionPoint ppCP);
}
