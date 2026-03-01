namespace OpcDaTestServer.Interop.Constants;

public static class HResults
{
    public const int S_OK = 0;
    public const int S_FALSE = 1;
    public const int E_FAIL = unchecked((int)0x80004005);
    public const int E_NOTIMPL = unchecked((int)0x80004001);
    public const int E_INVALIDARG = unchecked((int)0x80070057);
    public const int E_ACCESSDENIED = unchecked((int)0x80070005);
    public const int CONNECT_E_NOCONNECTION = unchecked((int)0x80040200);
    public const int OPC_E_INVALIDHANDLE = unchecked((int)0xC0040006);
    public const int OPC_E_UNKNOWNITEMID = unchecked((int)0xC0040007);
    public const int OPC_E_DUPLICATENAME = unchecked((int)0xC004000C);
    public const int CLASS_E_NOAGGREGATION = unchecked((int)0x80040110);
}
