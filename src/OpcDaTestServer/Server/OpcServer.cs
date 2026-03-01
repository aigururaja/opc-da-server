using System.Runtime.InteropServices;
using OpcDaTestServer.Interop.Constants;
using OpcDaTestServer.Interop.Enums;
using OpcDaTestServer.Interop.Interfaces;
using OpcDaTestServer.Simulation;
using OpcDaTestServer.TagEngine;

namespace OpcDaTestServer.Server;

[ComVisible(true)]
[ClassInterface(ClassInterfaceType.None)]
public class OpcServer :
    IOPCServer,
    IOPCBrowseServerAddressSpace,
    IConnectionPointContainer
{
    private readonly TagStore _tagStore;
    private readonly SimulationEngine _simEngine;
    private readonly Dictionary<int, OpcGroup> _groups = new();
    private int _nextGroupHandle = 1;
    private string _currentBrowsePosition = "";

    public OpcServer(TagStore tagStore, SimulationEngine simEngine)
    {
        _tagStore = tagStore;
        _simEngine = simEngine;
        Console.WriteLine("[OpcServer] New instance created");
    }

    // --- IOPCServer ---

    public int AddGroup(
        string szName, bool bActive, int dwRequestedUpdateRate,
        int hClientGroup, IntPtr pTimeBias, IntPtr pPercentDeadband,
        int dwLCID, out int phServerGroup, out int pRevisedUpdateRate,
        ref Guid riid, out object ppUnk)
    {
        int handle = _nextGroupHandle++;
        string name = string.IsNullOrEmpty(szName) ? $"Group{handle}" : szName;

        // Check for duplicate name
        if (_groups.Values.Any(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            phServerGroup = 0;
            pRevisedUpdateRate = 0;
            ppUnk = null!;
            return HResults.OPC_E_DUPLICATENAME;
        }

        int revisedRate = Math.Max(dwRequestedUpdateRate, 100);
        var group = new OpcGroup(name, bActive, revisedRate, hClientGroup, handle, _tagStore);

        _groups[handle] = group;
        phServerGroup = handle;
        pRevisedUpdateRate = revisedRate;
        ppUnk = group;

        Console.WriteLine($"[OpcServer] AddGroup '{name}' handle={handle} active={bActive} rate={revisedRate}ms");
        return HResults.S_OK;
    }

    public void GetErrorString(int dwError, int dwLocale, out string ppString)
    {
        ppString = $"Error 0x{dwError:X8}";
    }

    public void GetGroupByName(string szName, ref Guid riid, out object ppUnk)
    {
        var group = _groups.Values.FirstOrDefault(
            g => g.Name.Equals(szName, StringComparison.OrdinalIgnoreCase));

        ppUnk = group ?? throw new COMException("Group not found", HResults.E_INVALIDARG);
    }

    public void GetStatus(out IntPtr ppServerStatus)
    {
        ppServerStatus = ServerStatus.Build(_groups.Count);
    }

    public void RemoveGroup(int hServerGroup, bool bForce)
    {
        if (_groups.TryGetValue(hServerGroup, out var group))
        {
            Console.WriteLine($"[OpcServer] RemoveGroup '{group.Name}' handle={hServerGroup}");
            group.Dispose();
            _groups.Remove(hServerGroup);
        }
    }

    public int CreateGroupEnumerator(int dwScope, ref Guid riid, out object ppUnk)
    {
        ppUnk = null!;
        return HResults.E_NOTIMPL;
    }

    // --- IOPCBrowseServerAddressSpace ---

    public void QueryOrganization(out OPCNAMESPACETYPE pNameSpaceType)
    {
        pNameSpaceType = OPCNAMESPACETYPE.OPC_NS_HIERARCHIAL;
    }

    public void ChangeBrowsePosition(OPCBROWSEDIRECTION dwBrowseDirection, string szName)
    {
        switch (dwBrowseDirection)
        {
            case OPCBROWSEDIRECTION.OPC_BROWSE_UP:
                int lastDot = _currentBrowsePosition.LastIndexOf('.');
                _currentBrowsePosition = lastDot >= 0
                    ? _currentBrowsePosition[..lastDot] : "";
                break;

            case OPCBROWSEDIRECTION.OPC_BROWSE_DOWN:
                _currentBrowsePosition = string.IsNullOrEmpty(_currentBrowsePosition)
                    ? szName : $"{_currentBrowsePosition}.{szName}";
                break;

            case OPCBROWSEDIRECTION.OPC_BROWSE_TO:
                _currentBrowsePosition = szName ?? "";
                break;
        }
    }

    public int BrowseOPCItemIDs(
        OPCBROWSETYPE dwBrowseFilterType, string szFilterCriteria,
        short vtDataTypeFilter, int dwAccessRightsFilter, out object ppUnk)
    {
        var items = _tagStore.Browse(_currentBrowsePosition, dwBrowseFilterType);
        ppUnk = new EnumString(items);
        return HResults.S_OK;
    }

    public void GetItemID(string szItemDataID, out string szItemID)
    {
        szItemID = string.IsNullOrEmpty(_currentBrowsePosition)
            ? szItemDataID
            : $"{_currentBrowsePosition}.{szItemDataID}";
    }

    public int BrowseAccessPaths(string szItemID, out object ppUnk)
    {
        ppUnk = new EnumString(new List<string>());
        return HResults.S_OK;
    }

    // --- IConnectionPointContainer ---

    public void EnumConnectionPoints(out object ppEnum)
    {
        ppEnum = null!;
    }

    public void FindConnectionPoint(ref Guid riid, out IConnectionPoint ppCP)
    {
        throw new COMException("Connection point not found", HResults.CONNECT_E_NOCONNECTION);
    }
}
