using System.Runtime.InteropServices;

namespace OpcDaTestServer.Interop.Interfaces;

[ComVisible(true)]
[Guid("39c13a54-011e-11d0-9675-0020afd8adb3")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IOPCItemMgt
{
    [PreserveSig]
    int AddItems(
        [In] int dwCount,
        [In] IntPtr pItemArray,
        [Out] out IntPtr ppAddResults,
        [Out] out IntPtr ppErrors);

    [PreserveSig]
    int ValidateItems(
        [In] int dwCount,
        [In] IntPtr pItemArray,
        [In, MarshalAs(UnmanagedType.Bool)] bool bBlobUpdate,
        [Out] out IntPtr ppValidationResults,
        [Out] out IntPtr ppErrors);

    [PreserveSig]
    int RemoveItems(
        [In] int dwCount,
        [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] int[] phServer,
        [Out] out IntPtr ppErrors);

    [PreserveSig]
    int SetActiveState(
        [In] int dwCount,
        [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] int[] phServer,
        [In, MarshalAs(UnmanagedType.Bool)] bool bActive,
        [Out] out IntPtr ppErrors);

    [PreserveSig]
    int SetClientHandles(
        [In] int dwCount,
        [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] int[] phServer,
        [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] int[] phClient,
        [Out] out IntPtr ppErrors);

    [PreserveSig]
    int SetDatatypes(
        [In] int dwCount,
        [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] int[] phServer,
        [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] short[] pRequestedDatatypes,
        [Out] out IntPtr ppErrors);

    [PreserveSig]
    int CreateEnumerator(
        [In] ref Guid riid,
        [Out, MarshalAs(UnmanagedType.IUnknown)] out object ppUnk);
}
