using OpcDaTestServer.Configuration;
using OpcDaTestServer.Interop.Enums;

namespace OpcDaTestServer.TagEngine;

public class TagNode
{
    public string Name { get; }
    public bool IsLeaf { get; }
    public string FullItemId { get; set; } = "";
    public short VarType { get; set; }
    public string DataType { get; set; } = "Int32";
    public OPCACCESSRIGHTS AccessRights { get; set; } = OPCACCESSRIGHTS.OPC_READABLE;
    public TagConfig? SimConfig { get; set; }
    public Dictionary<string, TagNode> Children { get; } = new(StringComparer.OrdinalIgnoreCase);

    public TagNode(string name, bool isLeaf)
    {
        Name = name;
        IsLeaf = isLeaf;
    }
}
