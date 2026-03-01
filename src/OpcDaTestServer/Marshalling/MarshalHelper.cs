using System.Runtime.InteropServices;

namespace OpcDaTestServer.Marshalling;

public static class MarshalHelper
{
    public static readonly int VariantSize = IntPtr.Size == 8 ? 24 : 16;

    /// <summary>Native OPCITEMSTATE fixed fields: hClient(4) + FILETIME(8) + wQuality(2) + wReserved(2) = 16</summary>
    public const int OpcItemStateFixedSize = 16;

    /// <summary>Full stride of one OPCITEMSTATE including the trailing VARIANT.</summary>
    public static readonly int OpcItemStateStride = OpcItemStateFixedSize + VariantSize;

    [DllImport("oleaut32.dll")]
    public static extern int VariantClear(IntPtr pvarg);

    /// <summary>
    /// Allocates a CoTaskMem int array and writes values.
    /// </summary>
    public static IntPtr AllocIntArray(int[] values)
    {
        IntPtr ptr = Marshal.AllocCoTaskMem(sizeof(int) * values.Length);
        Marshal.Copy(values, 0, ptr, values.Length);
        return ptr;
    }

    /// <summary>
    /// Allocates a CoTaskMem short array and writes values.
    /// </summary>
    public static IntPtr AllocShortArray(short[] values)
    {
        IntPtr ptr = Marshal.AllocCoTaskMem(sizeof(short) * values.Length);
        Marshal.Copy(values, 0, ptr, values.Length);
        return ptr;
    }

    /// <summary>
    /// Allocates a CoTaskMem long array and writes values.
    /// </summary>
    public static IntPtr AllocLongArray(long[] values)
    {
        IntPtr ptr = Marshal.AllocCoTaskMem(sizeof(long) * values.Length);
        Marshal.Copy(values, 0, ptr, values.Length);
        return ptr;
    }
}
