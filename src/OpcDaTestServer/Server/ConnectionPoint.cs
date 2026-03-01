using System.Runtime.InteropServices;
using OpcDaTestServer.Interop.Interfaces;

namespace OpcDaTestServer.Server;

[ComVisible(true)]
[ClassInterface(ClassInterfaceType.None)]
public class ConnectionPoint : IConnectionPoint, IDisposable
{
    private readonly Guid _iid;
    private readonly object _container;
    private readonly Dictionary<int, object> _sinks = new();
    private int _nextCookie = 1;

    public ConnectionPoint(Guid iid, object container)
    {
        _iid = iid;
        _container = container;
    }

    public void GetConnectionInterface(out Guid pIID) => pIID = _iid;

    public void GetConnectionPointContainer(out IConnectionPointContainer ppCPC)
        => ppCPC = (IConnectionPointContainer)_container;

    public void Advise(object pUnkSink, out int pdwCookie)
    {
        pdwCookie = _nextCookie++;
        _sinks[pdwCookie] = pUnkSink;
        Console.WriteLine($"[ConnectionPoint] Advise: cookie={pdwCookie}, sink type={pUnkSink.GetType().Name}");
    }

    public void Unadvise(int dwCookie)
    {
        _sinks.Remove(dwCookie);
        Console.WriteLine($"[ConnectionPoint] Unadvise: cookie={dwCookie}");
    }

    public void EnumConnections(out object ppEnum)
    {
        ppEnum = null!;
    }

    public List<T> GetCallbacks<T>() where T : class
    {
        var result = new List<T>();
        foreach (var sink in _sinks.Values)
        {
            if (sink is T typed)
                result.Add(typed);
        }
        return result;
    }

    public bool HasCallbacks => _sinks.Count > 0;

    public void Dispose()
    {
        _sinks.Clear();
    }
}
