using System.Runtime.InteropServices;
using OpcDaTestServer.Interop.Constants;
using OpcDaTestServer.Interop.Interfaces;

namespace OpcDaTestServer.Server;

[ComVisible(true)]
[ClassInterface(ClassInterfaceType.None)]
public class EnumString : IEnumString
{
    private readonly string[] _items;
    private int _position;

    public EnumString(List<string> items)
    {
        _items = items.ToArray();
        _position = 0;
    }

    public int Next(int celt, IntPtr rgelt, out int pceltFetched)
    {
        int fetched = 0;
        while (fetched < celt && _position < _items.Length)
        {
            IntPtr strPtr = Marshal.StringToCoTaskMemUni(_items[_position]);
            Marshal.WriteIntPtr(rgelt, fetched * IntPtr.Size, strPtr);
            _position++;
            fetched++;
        }
        pceltFetched = fetched;
        return fetched == celt ? HResults.S_OK : HResults.S_FALSE;
    }

    public void Skip(int celt) => _position = Math.Min(_position + celt, _items.Length);

    public void Reset() => _position = 0;

    public void Clone(out object ppUnk)
    {
        var clone = new EnumString(_items.ToList()) { _position = _position };
        ppUnk = clone;
    }
}
