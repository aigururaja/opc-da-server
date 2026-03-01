using System.Runtime.InteropServices;

namespace OpcDaTestServer.Interop.Interfaces;

/// <summary>
/// IOPCDataCallback — keep [ComImport] because we CALL INTO the client's implementation.
/// The client provides the sink; we invoke OnDataChange on it via COM proxy.
/// </summary>
[ComVisible(true), ComImport]
[Guid("39c13a70-011e-11d0-9675-0020afd8adb3")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IOPCDataCallback
{
    void OnDataChange(
        [In] int dwTransid,
        [In] int hGroup,
        [In] int hrMasterQuality,
        [In] int hrMasterError,
        [In] int dwCount,
        [In] IntPtr phClientItems,
        [In] IntPtr pvValues,
        [In] IntPtr pwQualities,
        [In] IntPtr pftTimeStamps,
        [In] IntPtr pErrors);

    void OnReadComplete(
        [In] int dwTransid,
        [In] int hGroup,
        [In] int hrMasterQuality,
        [In] int hrMasterError,
        [In] int dwCount,
        [In] IntPtr phClientItems,
        [In] IntPtr pvValues,
        [In] IntPtr pwQualities,
        [In] IntPtr pftTimeStamps,
        [In] IntPtr pErrors);

    void OnWriteComplete(
        [In] int dwTransid,
        [In] int hGroup,
        [In] int hrMasterError,
        [In] int dwCount,
        [In] IntPtr pClientHandles,
        [In] IntPtr pErrors);

    void OnCancelComplete(
        [In] int dwTransid,
        [In] int hGroup);
}
