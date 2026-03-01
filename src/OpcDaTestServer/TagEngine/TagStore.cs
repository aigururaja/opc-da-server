using System.Collections.Concurrent;
using OpcDaTestServer.Configuration;
using OpcDaTestServer.Interop.Enums;

namespace OpcDaTestServer.TagEngine;

public class TagStore
{
    private readonly TagNode _root = new("", isLeaf: false);
    private readonly Dictionary<string, TagNode> _leafIndex = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, TagValue> _values = new(StringComparer.OrdinalIgnoreCase);

    public TagStore(ServerConfig config)
    {
        foreach (var branch in config.Server.Branches)
            AddBranch(_root, "", branch);
    }

    private void AddBranch(TagNode parent, string pathPrefix, BranchConfig branch)
    {
        string path = string.IsNullOrEmpty(pathPrefix)
            ? branch.Name : $"{pathPrefix}.{branch.Name}";

        var node = new TagNode(branch.Name, isLeaf: false);
        parent.Children[branch.Name] = node;

        foreach (var child in branch.Branches)
            AddBranch(node, path, child);

        foreach (var tag in branch.Tags)
        {
            string tagPath = $"{path}.{tag.Name}";
            var leaf = new TagNode(tag.Name, isLeaf: true)
            {
                FullItemId = tagPath,
                DataType = tag.DataType,
                VarType = MapDataTypeToVarEnum(tag.DataType),
                SimConfig = tag,
                AccessRights = tag.SimType.Equals("Writable", StringComparison.OrdinalIgnoreCase)
                    ? OPCACCESSRIGHTS.OPC_READABLE | OPCACCESSRIGHTS.OPC_WRITEABLE
                    : OPCACCESSRIGHTS.OPC_READABLE
            };
            node.Children[tag.Name] = leaf;
            _leafIndex[tagPath] = leaf;

            _values[tagPath] = new TagValue
            {
                Value = GetInitialValue(tag),
                Timestamp = DateTime.UtcNow
            };
        }
    }

    public TagNode? FindTag(string itemId)
        => _leafIndex.GetValueOrDefault(itemId);

    public TagValue GetValue(string itemId)
        => _values.GetValueOrDefault(itemId) ?? TagValue.Bad;

    public void UpdateValue(string itemId, object value)
    {
        _values[itemId] = new TagValue
        {
            Value = value,
            Timestamp = DateTime.UtcNow
        };
    }

    public bool WriteValue(string itemId, object value)
    {
        if (!_leafIndex.TryGetValue(itemId, out var tag)) return false;
        if (!tag.AccessRights.HasFlag(OPCACCESSRIGHTS.OPC_WRITEABLE)) return false;
        UpdateValue(itemId, value);
        return true;
    }

    public List<string> Browse(string position, OPCBROWSETYPE browseType)
    {
        if (browseType == OPCBROWSETYPE.OPC_FLAT)
            return _leafIndex.Keys.ToList();

        var node = NavigateTo(position);
        if (node == null) return new();

        return browseType switch
        {
            OPCBROWSETYPE.OPC_BRANCH =>
                node.Children.Values.Where(c => !c.IsLeaf).Select(c => c.Name).ToList(),
            OPCBROWSETYPE.OPC_LEAF =>
                node.Children.Values.Where(c => c.IsLeaf).Select(c => c.Name).ToList(),
            _ => new()
        };
    }

    public IEnumerable<(string ItemId, TagNode Node)> GetAllLeaves()
        => _leafIndex.Select(kv => (kv.Key, kv.Value));

    public int TagCount => _leafIndex.Count;

    private TagNode? NavigateTo(string path)
    {
        if (string.IsNullOrEmpty(path)) return _root;
        var parts = path.Split('.');
        var current = _root;
        foreach (var part in parts)
        {
            if (!current.Children.TryGetValue(part, out var child))
                return null;
            current = child;
        }
        return current;
    }

    private static object GetInitialValue(TagConfig tag)
    {
        return tag.DataType.ToLowerInvariant() switch
        {
            "int16" or "short" => ParseAs<short>(tag.Value, 0),
            "int32" or "int" => ParseAs<int>(tag.Value, 0),
            "float" or "single" => ParseAs<float>(tag.Value, 0f),
            "double" => ParseAs<double>(tag.Value, 0.0),
            "boolean" or "bool" => bool.TryParse(tag.Value, out var b) && b,
            "string" => tag.Value ?? "",
            "byte" => ParseAs<byte>(tag.Value, (byte)0),
            "uint16" or "ushort" => ParseAs<ushort>(tag.Value, (ushort)0),
            "uint32" or "uint" => ParseAs<uint>(tag.Value, 0u),
            _ => ParseAs<int>(tag.Value, 0)
        };
    }

    private static T ParseAs<T>(string? text, T defaultValue) where T : IParsable<T>
    {
        if (string.IsNullOrEmpty(text)) return defaultValue;
        return T.TryParse(text, System.Globalization.CultureInfo.InvariantCulture, out var result)
            ? result : defaultValue;
    }

    private static short MapDataTypeToVarEnum(string dataType)
    {
        return dataType.ToLowerInvariant() switch
        {
            "int16" or "short" => 2,      // VT_I2
            "int32" or "int" => 3,         // VT_I4
            "float" or "single" => 4,      // VT_R4
            "double" => 5,                 // VT_R8
            "string" => 8,                 // VT_BSTR
            "boolean" or "bool" => 11,     // VT_BOOL
            "byte" => 17,                  // VT_UI1
            "uint16" or "ushort" => 18,    // VT_UI2
            "uint32" or "uint" => 19,      // VT_UI4
            _ => 3                         // default VT_I4
        };
    }
}
