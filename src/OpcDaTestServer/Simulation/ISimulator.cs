namespace OpcDaTestServer.Simulation;

public interface ISimulator
{
    bool ShouldUpdate(double elapsedMs);
    object NextValue(double elapsedMs);
}
