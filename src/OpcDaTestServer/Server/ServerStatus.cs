using System.Runtime.InteropServices;
using OpcDaTestServer.Interop.Enums;
using OpcDaTestServer.TagEngine;

namespace OpcDaTestServer.Server;

/// <summary>
/// Builds an OPCSERVERSTATUS structure in unmanaged memory.
/// The client is responsible for freeing this memory via CoTaskMemFree.
/// </summary>
public static class ServerStatus
{
    private static readonly DateTime _startTime = DateTime.UtcNow;

    /// <summary>
    /// Native OPCSERVERSTATUS layout:
    ///   ftStartTime       (8)  offset 0
    ///   ftCurrentTime     (8)  offset 8
    ///   ftLastUpdateTime  (8)  offset 16
    ///   dwServerState     (4)  offset 24
    ///   dwGroupCount      (4)  offset 28
    ///   dwBandWidth       (4)  offset 32
    ///   wMajorVersion     (2)  offset 36
    ///   wMinorVersion     (2)  offset 38
    ///   wBuildNumber      (2)  offset 40
    ///   wReserved         (2)  offset 42
    ///   // padding to pointer alignment on x64
    ///   szVendorInfo      (ptr) offset 44 (x86) or 48 (x64)
    /// </summary>
    public static IntPtr Build(int groupCount)
    {
        // Use a generous size to cover alignment differences
        int ptrOffset = IntPtr.Size == 8 ? 48 : 44;
        int totalSize = ptrOffset + IntPtr.Size;

        IntPtr ptr = Marshal.AllocCoTaskMem(totalSize);
        // Zero-fill
        for (int i = 0; i < totalSize; i++)
            Marshal.WriteByte(ptr, i, 0);

        // ftStartTime
        Marshal.WriteInt64(ptr, 0, _startTime.ToFileTimeUtc());
        // ftCurrentTime
        Marshal.WriteInt64(ptr, 8, DateTime.UtcNow.ToFileTimeUtc());
        // ftLastUpdateTime
        Marshal.WriteInt64(ptr, 16, DateTime.UtcNow.ToFileTimeUtc());
        // dwServerState = RUNNING
        Marshal.WriteInt32(ptr, 24, (int)OPCSERVERSTATE.OPC_STATUS_RUNNING);
        // dwGroupCount
        Marshal.WriteInt32(ptr, 28, groupCount);
        // dwBandWidth (0 = not available)
        Marshal.WriteInt32(ptr, 32, 0);
        // Version 1.0.0
        Marshal.WriteInt16(ptr, 36, 1);  // major
        Marshal.WriteInt16(ptr, 38, 0);  // minor
        Marshal.WriteInt16(ptr, 40, 0);  // build
        Marshal.WriteInt16(ptr, 42, 0);  // reserved
        // szVendorInfo
        IntPtr vendorStr = Marshal.StringToCoTaskMemUni("OPC DA Test Server");
        Marshal.WriteIntPtr(ptr, ptrOffset, vendorStr);

        return ptr;
    }
}
