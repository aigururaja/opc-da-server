using System.Runtime.InteropServices;
using OpcDaTestServer.Interop.Enums;

namespace OpcDaTestServer.Interop.Interfaces;

[ComVisible(true)]
[Guid("39c13a52-011e-11d0-9675-0020afd8adb3")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IOPCSyncIO
{
    [PreserveSig]
    int Read(
        [In] OPCDATASOURCE dwSource,
        [In] int dwCount,
        [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] int[] phServer,
        [Out] out IntPtr ppItemValues,
        [Out] out IntPtr ppErrors);

    [PreserveSig]
    int Write(
        [In] int dwCount,
        [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] int[] phServer,
        [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] object[] pItemValues,
        [Out] out IntPtr ppErrors);
}
