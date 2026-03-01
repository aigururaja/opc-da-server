using System.Xml.Serialization;

namespace OpcDaTestServer.Configuration;

[XmlRoot("OpcServerConfig")]
public class ServerConfig
{
    [XmlElement("Server")]
    public ServerDefinition Server { get; set; } = new();
}

public class ServerDefinition
{
    [XmlAttribute]
    public string ProgId { get; set; } = "OpcDa.TestServer.1";

    [XmlAttribute]
    public string Description { get; set; } = "OPC DA Test Server";

    [XmlElement("Branch")]
    public List<BranchConfig> Branches { get; set; } = new();
}

public class BranchConfig
{
    [XmlAttribute]
    public string Name { get; set; } = "";

    [XmlElement("Branch")]
    public List<BranchConfig> Branches { get; set; } = new();

    [XmlElement("Tag")]
    public List<TagConfig> Tags { get; set; } = new();
}

public class TagConfig
{
    [XmlAttribute]
    public string Name { get; set; } = "";

    [XmlAttribute]
    public string DataType { get; set; } = "Int32";

    [XmlAttribute]
    public string SimType { get; set; } = "Constant";

    [XmlAttribute]
    public double Min { get; set; }

    [XmlAttribute]
    public double Max { get; set; } = 100;

    [XmlAttribute]
    public double Amplitude { get; set; } = 50;

    [XmlAttribute]
    public double Offset { get; set; }

    [XmlAttribute]
    public double Period { get; set; } = 10000;

    [XmlAttribute]
    public double Increment { get; set; } = 1;

    [XmlAttribute]
    public string Value { get; set; } = "0";

    [XmlAttribute]
    public int UpdateRate { get; set; } = 1000;
}
