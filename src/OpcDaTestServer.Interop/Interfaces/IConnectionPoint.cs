using System.Runtime.InteropServices;

namespace OpcDaTestServer.Interop.Interfaces;

[ComVisible(true)]
[Guid("B196B286-BAB4-101A-B69C-00AA00341D07")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IConnectionPoint
{
    void GetConnectionInterface(
        [Out] out Guid pIID);

    void GetConnectionPointContainer(
        [Out] out IConnectionPointContainer ppCPC);

    void Advise(
        [In, MarshalAs(UnmanagedType.IUnknown)] object pUnkSink,
        [Out] out int pdwCookie);

    void Unadvise([In] int dwCookie);

    void EnumConnections(
        [Out, MarshalAs(UnmanagedType.IUnknown)] out object ppEnum);
}
