using Microsoft.Win32;
using OpcDaTestServer.Interop.Constants;

namespace OpcDaTestServer.ComServer;

public static class ComRegistrar
{
    public static readonly Guid ServerClsid = new(OpcGuids.ServerClsid);
    private static readonly Guid CATID_OPCDAServer20 = new(OpcGuids.CATID_OPCDAServer20);

    public static void Register(string progId, string description)
    {
        string exePath = Environment.ProcessPath
            ?? throw new InvalidOperationException("Cannot determine executable path");

        // HKCR\CLSID\{guid}
        using var clsidKey = Registry.ClassesRoot.CreateSubKey(
            $@"CLSID\{{{ServerClsid}}}");
        clsidKey.SetValue("", description);

        // LocalServer32 entry
        using var ls32 = clsidKey.CreateSubKey("LocalServer32");
        ls32.SetValue("", $"\"{exePath}\"");

        // ProgID entry under CLSID
        using var progIdRef = clsidKey.CreateSubKey("ProgID");
        progIdRef.SetValue("", progId);

        // Implemented Categories for OpcEnum discovery
        clsidKey.CreateSubKey($@"Implemented Categories\{{{CATID_OPCDAServer20}}}");

        // HKCR\<ProgId>
        using var rootProgId = Registry.ClassesRoot.CreateSubKey(progId);
        rootProgId.SetValue("", description);
        using var clsidBack = rootProgId.CreateSubKey("CLSID");
        clsidBack.SetValue("", $"{{{ServerClsid}}}");

        Console.WriteLine($"Registered: {progId} -> {{{ServerClsid}}}");
        Console.WriteLine($"  LocalServer32 = \"{exePath}\"");
        Console.WriteLine($"  Category: CATID_OPCDAServer20");
    }

    public static void Unregister(string progId)
    {
        Registry.ClassesRoot.DeleteSubKeyTree(
            $@"CLSID\{{{ServerClsid}}}", throwOnMissingSubKey: false);
        Registry.ClassesRoot.DeleteSubKeyTree(
            progId, throwOnMissingSubKey: false);

        Console.WriteLine($"Unregistered: {progId}");
    }
}
