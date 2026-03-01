namespace OpcDaTestServer.Server;

public class OpcGroupItem
{
    public int ServerHandle { get; }
    public int ClientHandle { get; set; }
    public string TagId { get; }
    public bool Active { get; set; }
    public DateTime LastSentTimestamp { get; set; } = DateTime.MinValue;

    public OpcGroupItem(int serverHandle, int clientHandle, string tagId, bool active)
    {
        ServerHandle = serverHandle;
        ClientHandle = clientHandle;
        TagId = tagId;
        Active = active;
    }
}
