using System.Runtime.InteropServices;

namespace OpcDaTestServer.Interop.Interfaces;

[ComVisible(true)]
[Guid("39c13a50-011e-11d0-9675-0020afd8adb3")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IOPCGroupStateMgt
{
    [PreserveSig]
    int GetState(
        [Out] out int pUpdateRate,
        [Out, MarshalAs(UnmanagedType.Bool)] out bool pActive,
        [Out, MarshalAs(UnmanagedType.LPWStr)] out string ppName,
        [Out] out int pTimeBias,
        [Out] out float pPercentDeadband,
        [Out] out int pLCID,
        [Out] out int phClientGroup,
        [Out] out int phServerGroup);

    [PreserveSig]
    int SetState(
        [In] IntPtr pRequestedUpdateRate,
        [Out] out int pRevisedUpdateRate,
        [In] IntPtr pActive,
        [In] IntPtr pTimeBias,
        [In] IntPtr pPercentDeadband,
        [In] IntPtr pLCID,
        [In] IntPtr phClientGroup);

    [PreserveSig]
    int SetName([In, MarshalAs(UnmanagedType.LPWStr)] string szName);

    [PreserveSig]
    int CloneGroup(
        [In, MarshalAs(UnmanagedType.LPWStr)] string szName,
        [In] ref Guid riid,
        [Out, MarshalAs(UnmanagedType.IUnknown)] out object ppUnk);
}
