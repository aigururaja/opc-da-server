using System.Runtime.InteropServices;
using OpcDaTestServer.Interop.Constants;
using OpcDaTestServer.Interop.Enums;
using OpcDaTestServer.Interop.Interfaces;
using OpcDaTestServer.Marshalling;
using OpcDaTestServer.TagEngine;

namespace OpcDaTestServer.Server;

[ComVisible(true)]
[ClassInterface(ClassInterfaceType.None)]
public class OpcGroup :
    IOPCItemMgt,
    IOPCSyncIO,
    IOPCGroupStateMgt,
    IConnectionPointContainer,
    IDisposable
{
    public string Name { get; private set; }
    private bool _active;
    private int _updateRate;
    private int _clientGroup;
    private readonly int _serverGroup;
    private readonly TagStore _tagStore;

    private readonly Dictionary<int, OpcGroupItem> _items = new();
    private int _nextItemHandle = 1;

    private readonly ConnectionPoint _dataCallbackCP;
    private Timer? _scanTimer;

    public OpcGroup(string name, bool active, int updateRate,
        int clientGroup, int serverGroup, TagStore tagStore)
    {
        Name = name;
        _active = active;
        _updateRate = Math.Max(updateRate, 100);
        _clientGroup = clientGroup;
        _serverGroup = serverGroup;
        _tagStore = tagStore;

        _dataCallbackCP = new ConnectionPoint(
            typeof(IOPCDataCallback).GUID, this);

        if (_active)
            StartScanning();
    }

    // --- IOPCItemMgt ---

    public int AddItems(int dwCount, IntPtr pItemArray, out IntPtr ppAddResults, out IntPtr ppErrors)
    {
        int defSize = Marshal.SizeOf<Interop.Structures.OPCITEMDEF>();
        int resultSize = Marshal.SizeOf<Interop.Structures.OPCITEMRESULT>();

        ppAddResults = Marshal.AllocCoTaskMem(resultSize * dwCount);
        ppErrors = Marshal.AllocCoTaskMem(sizeof(int) * dwCount);

        for (int i = 0; i < dwCount; i++)
        {
            var def = Marshal.PtrToStructure<Interop.Structures.OPCITEMDEF>(
                pItemArray + (i * defSize));

            var tag = _tagStore.FindTag(def.szItemID);

            if (tag != null)
            {
                int handle = _nextItemHandle++;
                var item = new OpcGroupItem(handle, def.hClient, def.szItemID, def.bActive);
                _items[handle] = item;

                var result = new Interop.Structures.OPCITEMRESULT
                {
                    hServer = handle,
                    vtCanonicalDataType = tag.VarType,
                    dwAccessRights = (int)tag.AccessRights,
                    dwBlobSize = 0,
                    pBlob = IntPtr.Zero
                };
                Marshal.StructureToPtr(result, ppAddResults + (i * resultSize), false);
                Marshal.WriteInt32(ppErrors, i * sizeof(int), HResults.S_OK);
            }
            else
            {
                // Zero-fill the result slot
                var emptyResult = new Interop.Structures.OPCITEMRESULT();
                Marshal.StructureToPtr(emptyResult, ppAddResults + (i * resultSize), false);
                Marshal.WriteInt32(ppErrors, i * sizeof(int), HResults.OPC_E_UNKNOWNITEMID);
            }
        }

        return HResults.S_OK;
    }

    public int ValidateItems(int dwCount, IntPtr pItemArray, bool bBlobUpdate,
        out IntPtr ppValidationResults, out IntPtr ppErrors)
    {
        // Same as AddItems but without actually adding
        int defSize = Marshal.SizeOf<Interop.Structures.OPCITEMDEF>();
        int resultSize = Marshal.SizeOf<Interop.Structures.OPCITEMRESULT>();

        ppValidationResults = Marshal.AllocCoTaskMem(resultSize * dwCount);
        ppErrors = Marshal.AllocCoTaskMem(sizeof(int) * dwCount);

        for (int i = 0; i < dwCount; i++)
        {
            var def = Marshal.PtrToStructure<Interop.Structures.OPCITEMDEF>(
                pItemArray + (i * defSize));
            var tag = _tagStore.FindTag(def.szItemID);

            var result = new Interop.Structures.OPCITEMRESULT
            {
                hServer = 0,
                vtCanonicalDataType = tag?.VarType ?? 0,
                dwAccessRights = tag != null ? (int)tag.AccessRights : 0,
                dwBlobSize = 0,
                pBlob = IntPtr.Zero
            };
            Marshal.StructureToPtr(result, ppValidationResults + (i * resultSize), false);
            Marshal.WriteInt32(ppErrors, i * sizeof(int),
                tag != null ? HResults.S_OK : HResults.OPC_E_UNKNOWNITEMID);
        }

        return HResults.S_OK;
    }

    public int RemoveItems(int dwCount, int[] phServer, out IntPtr ppErrors)
    {
        ppErrors = Marshal.AllocCoTaskMem(sizeof(int) * dwCount);
        for (int i = 0; i < dwCount; i++)
        {
            bool removed = _items.Remove(phServer[i]);
            Marshal.WriteInt32(ppErrors, i * sizeof(int),
                removed ? HResults.S_OK : HResults.OPC_E_INVALIDHANDLE);
        }
        return HResults.S_OK;
    }

    public int SetActiveState(int dwCount, int[] phServer, bool bActive, out IntPtr ppErrors)
    {
        ppErrors = Marshal.AllocCoTaskMem(sizeof(int) * dwCount);
        for (int i = 0; i < dwCount; i++)
        {
            if (_items.TryGetValue(phServer[i], out var item))
            {
                item.Active = bActive;
                Marshal.WriteInt32(ppErrors, i * sizeof(int), HResults.S_OK);
            }
            else
            {
                Marshal.WriteInt32(ppErrors, i * sizeof(int), HResults.OPC_E_INVALIDHANDLE);
            }
        }
        return HResults.S_OK;
    }

    public int SetClientHandles(int dwCount, int[] phServer, int[] phClient, out IntPtr ppErrors)
    {
        ppErrors = Marshal.AllocCoTaskMem(sizeof(int) * dwCount);
        for (int i = 0; i < dwCount; i++)
        {
            if (_items.TryGetValue(phServer[i], out var item))
            {
                item.ClientHandle = phClient[i];
                Marshal.WriteInt32(ppErrors, i * sizeof(int), HResults.S_OK);
            }
            else
            {
                Marshal.WriteInt32(ppErrors, i * sizeof(int), HResults.OPC_E_INVALIDHANDLE);
            }
        }
        return HResults.S_OK;
    }

    public int SetDatatypes(int dwCount, int[] phServer, short[] pRequestedDatatypes, out IntPtr ppErrors)
    {
        ppErrors = Marshal.AllocCoTaskMem(sizeof(int) * dwCount);
        for (int i = 0; i < dwCount; i++)
        {
            Marshal.WriteInt32(ppErrors, i * sizeof(int),
                _items.ContainsKey(phServer[i]) ? HResults.S_OK : HResults.OPC_E_INVALIDHANDLE);
        }
        return HResults.S_OK;
    }

    public int CreateEnumerator(ref Guid riid, out object ppUnk)
    {
        ppUnk = null!;
        return HResults.E_NOTIMPL;
    }

    // --- IOPCSyncIO ---

    public int Read(OPCDATASOURCE dwSource, int dwCount, int[] phServer,
        out IntPtr ppItemValues, out IntPtr ppErrors)
    {
        int stride = MarshalHelper.OpcItemStateStride;

        ppItemValues = Marshal.AllocCoTaskMem(stride * dwCount);
        ppErrors = Marshal.AllocCoTaskMem(sizeof(int) * dwCount);

        // Zero-fill
        for (int b = 0; b < stride * dwCount; b++)
            Marshal.WriteByte(ppItemValues, b, 0);

        for (int i = 0; i < dwCount; i++)
        {
            IntPtr statePtr = ppItemValues + (i * stride);

            if (_items.TryGetValue(phServer[i], out var item))
            {
                var tv = _tagStore.GetValue(item.TagId);

                // Write native OPCITEMSTATE fields at correct offsets
                Marshal.WriteInt32(statePtr, 0, item.ClientHandle);           // hClient
                Marshal.WriteInt64(statePtr, 4, tv.Timestamp.ToFileTimeUtc()); // ftTimeStamp
                Marshal.WriteInt16(statePtr, 12, tv.Quality);                 // wQuality
                Marshal.WriteInt16(statePtr, 14, 0);                          // wReserved

                // VARIANT at offset 16
                if (tv.Value != null)
                    Marshal.GetNativeVariantForObject(tv.Value, statePtr + MarshalHelper.OpcItemStateFixedSize);

                Marshal.WriteInt32(ppErrors, i * sizeof(int), HResults.S_OK);
            }
            else
            {
                Marshal.WriteInt32(ppErrors, i * sizeof(int), HResults.OPC_E_INVALIDHANDLE);
            }
        }

        return HResults.S_OK;
    }

    public int Write(int dwCount, int[] phServer, object[] pItemValues, out IntPtr ppErrors)
    {
        ppErrors = Marshal.AllocCoTaskMem(sizeof(int) * dwCount);

        for (int i = 0; i < dwCount; i++)
        {
            if (_items.TryGetValue(phServer[i], out var item))
            {
                bool ok = _tagStore.WriteValue(item.TagId, pItemValues[i]);
                Marshal.WriteInt32(ppErrors, i * sizeof(int),
                    ok ? HResults.S_OK : HResults.E_ACCESSDENIED);
            }
            else
            {
                Marshal.WriteInt32(ppErrors, i * sizeof(int), HResults.OPC_E_INVALIDHANDLE);
            }
        }

        return HResults.S_OK;
    }

    // --- IOPCGroupStateMgt ---

    public int GetState(out int pUpdateRate, out bool pActive, out string ppName,
        out int pTimeBias, out float pPercentDeadband, out int pLCID,
        out int phClientGroup, out int phServerGroup)
    {
        pUpdateRate = _updateRate;
        pActive = _active;
        ppName = Name;
        pTimeBias = 0;
        pPercentDeadband = 0f;
        pLCID = 0;
        phClientGroup = _clientGroup;
        phServerGroup = _serverGroup;
        return HResults.S_OK;
    }

    public int SetState(IntPtr pRequestedUpdateRate, out int pRevisedUpdateRate,
        IntPtr pActive, IntPtr pTimeBias, IntPtr pPercentDeadband,
        IntPtr pLCID, IntPtr phClientGroup)
    {
        if (pRequestedUpdateRate != IntPtr.Zero)
            _updateRate = Math.Max(Marshal.ReadInt32(pRequestedUpdateRate), 100);

        if (pActive != IntPtr.Zero)
        {
            bool newActive = Marshal.ReadInt32(pActive) != 0;
            if (newActive && !_active)
                StartScanning();
            else if (!newActive && _active)
                StopScanning();
            _active = newActive;
        }

        if (phClientGroup != IntPtr.Zero)
            _clientGroup = Marshal.ReadInt32(phClientGroup);

        pRevisedUpdateRate = _updateRate;

        // Restart timer with new rate if active
        if (_active)
        {
            StopScanning();
            StartScanning();
        }

        return HResults.S_OK;
    }

    public int SetName(string szName)
    {
        Name = szName;
        return HResults.S_OK;
    }

    public int CloneGroup(string szName, ref Guid riid, out object ppUnk)
    {
        ppUnk = null!;
        return HResults.E_NOTIMPL;
    }

    // --- IConnectionPointContainer ---

    public void EnumConnectionPoints(out object ppEnum)
    {
        ppEnum = null!;
    }

    public void FindConnectionPoint(ref Guid riid, out IConnectionPoint ppCP)
    {
        if (riid == typeof(IOPCDataCallback).GUID)
        {
            ppCP = _dataCallbackCP;
            return;
        }
        throw new COMException("Connection point not found", HResults.CONNECT_E_NOCONNECTION);
    }

    // --- Data Change Scanning ---

    private void StartScanning()
    {
        _scanTimer?.Dispose();
        _scanTimer = new Timer(ScanAndNotify, null, _updateRate, _updateRate);
    }

    private void StopScanning()
    {
        _scanTimer?.Dispose();
        _scanTimer = null;
    }

    private void ScanAndNotify(object? state)
    {
        if (!_dataCallbackCP.HasCallbacks) return;

        var callbacks = _dataCallbackCP.GetCallbacks<IOPCDataCallback>();
        if (callbacks.Count == 0) return;

        var changedItems = new List<OpcGroupItem>();
        foreach (var item in _items.Values)
        {
            if (!item.Active) continue;
            var tv = _tagStore.GetValue(item.TagId);
            if (tv.Timestamp > item.LastSentTimestamp)
            {
                item.LastSentTimestamp = tv.Timestamp;
                changedItems.Add(item);
            }
        }

        if (changedItems.Count == 0) return;

        FireDataChangeCallback(callbacks, changedItems);
    }

    private void FireDataChangeCallback(
        List<IOPCDataCallback> callbacks, List<OpcGroupItem> changedItems)
    {
        int count = changedItems.Count;
        int variantSize = MarshalHelper.VariantSize;

        IntPtr phClientItems = Marshal.AllocCoTaskMem(sizeof(int) * count);
        IntPtr pvValues = Marshal.AllocCoTaskMem(variantSize * count);
        IntPtr pwQualities = Marshal.AllocCoTaskMem(sizeof(short) * count);
        IntPtr pftTimeStamps = Marshal.AllocCoTaskMem(sizeof(long) * count);
        IntPtr pErrors = Marshal.AllocCoTaskMem(sizeof(int) * count);

        try
        {
            // Zero-fill variants
            for (int b = 0; b < variantSize * count; b++)
                Marshal.WriteByte(pvValues, b, 0);

            for (int i = 0; i < count; i++)
            {
                var item = changedItems[i];
                var tv = _tagStore.GetValue(item.TagId);

                Marshal.WriteInt32(phClientItems, i * sizeof(int), item.ClientHandle);

                if (tv.Value != null)
                    Marshal.GetNativeVariantForObject(tv.Value, pvValues + (i * variantSize));

                Marshal.WriteInt16(pwQualities, i * sizeof(short), tv.Quality);
                Marshal.WriteInt64(pftTimeStamps, i * sizeof(long), tv.Timestamp.ToFileTimeUtc());
                Marshal.WriteInt32(pErrors, i * sizeof(int), 0);
            }

            foreach (var cb in callbacks)
            {
                try
                {
                    cb.OnDataChange(0, _serverGroup, HResults.S_OK, HResults.S_OK,
                        count, phClientItems, pvValues, pwQualities, pftTimeStamps, pErrors);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[OpcGroup] Callback failed: {ex.Message}");
                }
            }
        }
        finally
        {
            for (int i = 0; i < count; i++)
                MarshalHelper.VariantClear(pvValues + (i * variantSize));
            Marshal.FreeCoTaskMem(phClientItems);
            Marshal.FreeCoTaskMem(pvValues);
            Marshal.FreeCoTaskMem(pwQualities);
            Marshal.FreeCoTaskMem(pftTimeStamps);
            Marshal.FreeCoTaskMem(pErrors);
        }
    }

    public void Dispose()
    {
        StopScanning();
        _dataCallbackCP.Dispose();
    }
}
