using System.Runtime.InteropServices;

namespace OpcDaTestServer.Interop.Interfaces;

[ComVisible(true)]
[Guid("00000001-0000-0000-C000-000000000046")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IClassFactory
{
    [PreserveSig]
    int CreateInstance(
        [In, MarshalAs(UnmanagedType.IUnknown)] object? pUnkOuter,
        [In] ref Guid riid,
        [Out, MarshalAs(UnmanagedType.IUnknown)] out object ppvObject);

    [PreserveSig]
    int LockServer([In, MarshalAs(UnmanagedType.Bool)] bool fLock);
}
