using System.Runtime.InteropServices;
using OpcDaTestServer.Interop.Enums;

namespace OpcDaTestServer.Interop.Interfaces;

[ComVisible(true)]
[Guid("39c13a4f-011e-11d0-9675-0020afd8adb3")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IOPCBrowseServerAddressSpace
{
    void QueryOrganization(
        [Out] out OPCNAMESPACETYPE pNameSpaceType);

    void ChangeBrowsePosition(
        [In] OPCBROWSEDIRECTION dwBrowseDirection,
        [In, MarshalAs(UnmanagedType.LPWStr)] string szName);

    [PreserveSig]
    int BrowseOPCItemIDs(
        [In] OPCBROWSETYPE dwBrowseFilterType,
        [In, MarshalAs(UnmanagedType.LPWStr)] string szFilterCriteria,
        [In] short vtDataTypeFilter,
        [In] int dwAccessRightsFilter,
        [Out, MarshalAs(UnmanagedType.IUnknown)] out object ppUnk);

    void GetItemID(
        [In, MarshalAs(UnmanagedType.LPWStr)] string szItemDataID,
        [Out, MarshalAs(UnmanagedType.LPWStr)] out string szItemID);

    [PreserveSig]
    int BrowseAccessPaths(
        [In, MarshalAs(UnmanagedType.LPWStr)] string szItemID,
        [Out, MarshalAs(UnmanagedType.IUnknown)] out object ppUnk);
}
