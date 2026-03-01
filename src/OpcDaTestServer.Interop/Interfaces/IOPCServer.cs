using System.Runtime.InteropServices;

namespace OpcDaTestServer.Interop.Interfaces;

/// <summary>Server-side IOPCServer — no [ComImport] so CLR generates CCW.</summary>
[ComVisible(true)]
[Guid("39c13a4d-011e-11d0-9675-0020afd8adb3")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IOPCServer
{
    [PreserveSig]
    int AddGroup(
        [In, MarshalAs(UnmanagedType.LPWStr)] string szName,
        [In, MarshalAs(UnmanagedType.Bool)] bool bActive,
        [In] int dwRequestedUpdateRate,
        [In] int hClientGroup,
        [In] IntPtr pTimeBias,
        [In] IntPtr pPercentDeadband,
        [In] int dwLCID,
        [Out] out int phServerGroup,
        [Out] out int pRevisedUpdateRate,
        [In] ref Guid riid,
        [Out, MarshalAs(UnmanagedType.IUnknown)] out object ppUnk);

    void GetErrorString(
        [In] int dwError,
        [In] int dwLocale,
        [Out, MarshalAs(UnmanagedType.LPWStr)] out string ppString);

    void GetGroupByName(
        [In, MarshalAs(UnmanagedType.LPWStr)] string szName,
        [In] ref Guid riid,
        [Out, MarshalAs(UnmanagedType.IUnknown)] out object ppUnk);

    void GetStatus(
        [Out] out IntPtr ppServerStatus);

    void RemoveGroup(
        [In] int hServerGroup,
        [In, MarshalAs(UnmanagedType.Bool)] bool bForce);

    [PreserveSig]
    int CreateGroupEnumerator(
        [In] int dwScope,
        [In] ref Guid riid,
        [Out, MarshalAs(UnmanagedType.IUnknown)] out object ppUnk);
}
