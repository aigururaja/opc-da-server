using System.Runtime.InteropServices;
using OpcDaTestServer.Interop.Constants;
using OpcDaTestServer.Interop.Interfaces;
using OpcDaTestServer.Server;
using OpcDaTestServer.Simulation;
using OpcDaTestServer.TagEngine;

namespace OpcDaTestServer.ComServer;

[ComVisible(true)]
[ClassInterface(ClassInterfaceType.None)]
public class OpcServerClassFactory : IClassFactory
{
    private readonly TagStore _tagStore;
    private readonly SimulationEngine _simEngine;
    private int _lockCount;
    private int _instanceCount;

    public OpcServerClassFactory(TagStore tagStore, SimulationEngine simEngine)
    {
        _tagStore = tagStore;
        _simEngine = simEngine;
    }

    public int CreateInstance(object? pUnkOuter, ref Guid riid, out object ppvObject)
    {
        ppvObject = null!;

        if (pUnkOuter != null)
            return HResults.CLASS_E_NOAGGREGATION;

        int instance = Interlocked.Increment(ref _instanceCount);
        var server = new OpcServer(_tagStore, _simEngine);
        ppvObject = server;

        Console.WriteLine($"[ClassFactory] Created OpcServer instance #{instance}");
        return HResults.S_OK;
    }

    public int LockServer(bool fLock)
    {
        if (fLock) Interlocked.Increment(ref _lockCount);
        else Interlocked.Decrement(ref _lockCount);
        return HResults.S_OK;
    }
}
