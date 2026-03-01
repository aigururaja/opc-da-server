using System.Xml.Serialization;

namespace OpcDaTestServer.Configuration;

public static class ConfigLoader
{
    public static ServerConfig Load(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Config file not found: {path}");

        var serializer = new XmlSerializer(typeof(ServerConfig));
        using var stream = File.OpenRead(path);
        var config = (ServerConfig?)serializer.Deserialize(stream)
            ?? throw new InvalidOperationException("Failed to deserialize config");

        Console.WriteLine($"Loaded config: {config.Server.ProgId} - {config.Server.Description}");
        int tagCount = CountTags(config.Server.Branches);
        Console.WriteLine($"  {tagCount} tags defined");

        return config;
    }

    private static int CountTags(List<BranchConfig> branches)
    {
        int count = 0;
        foreach (var branch in branches)
        {
            count += branch.Tags.Count;
            count += CountTags(branch.Branches);
        }
        return count;
    }
}
