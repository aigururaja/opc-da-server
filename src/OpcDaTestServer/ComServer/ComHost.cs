using System.Runtime.InteropServices;
using OpcDaTestServer.Simulation;
using OpcDaTestServer.TagEngine;

namespace OpcDaTestServer.ComServer;

public class ComHost : IDisposable
{
    private uint _classRegistration;
    private volatile bool _running = true;

    private readonly TagStore _tagStore;
    private readonly SimulationEngine _simEngine;

    // COM hosting P/Invokes
    [DllImport("ole32.dll")]
    private static extern int CoRegisterClassObject(
        ref Guid rclsid,
        [MarshalAs(UnmanagedType.IUnknown)] object pUnk,
        uint dwClsContext,
        uint flags,
        out uint lpdwRegister);

    [DllImport("ole32.dll")]
    private static extern int CoRevokeClassObject(uint dwRegister);

    [DllImport("ole32.dll")]
    private static extern int CoInitializeEx(IntPtr pvReserved, uint dwCoInit);

    // Message pump P/Invokes
    [DllImport("user32.dll")]
    private static extern int GetMessage(out MSG lpMsg, IntPtr hWnd,
        uint wMsgFilterMin, uint wMsgFilterMax);

    [DllImport("user32.dll")]
    private static extern bool TranslateMessage(ref MSG lpMsg);

    [DllImport("user32.dll")]
    private static extern IntPtr DispatchMessage(ref MSG lpMsg);

    [DllImport("user32.dll")]
    private static extern void PostQuitMessage(int nExitCode);

    [StructLayout(LayoutKind.Sequential)]
    private struct MSG
    {
        public IntPtr hwnd;
        public uint message;
        public IntPtr wParam;
        public IntPtr lParam;
        public uint time;
        public int pt_x;
        public int pt_y;
    }

    private const uint COINIT_APARTMENTTHREADED = 0x2;
    private const uint CLSCTX_LOCAL_SERVER = 4;
    private const uint REGCLS_MULTIUSE = 1;

    public ComHost(TagStore tagStore, SimulationEngine simEngine)
    {
        _tagStore = tagStore;
        _simEngine = simEngine;
    }

    public void Run()
    {
        // Initialize COM as STA
        int hrInit = CoInitializeEx(IntPtr.Zero, COINIT_APARTMENTTHREADED);
        if (hrInit < 0)
            Marshal.ThrowExceptionForHR(hrInit);

        var factory = new OpcServerClassFactory(_tagStore, _simEngine);
        var clsid = ComRegistrar.ServerClsid;

        int hr = CoRegisterClassObject(
            ref clsid,
            factory,
            CLSCTX_LOCAL_SERVER,
            REGCLS_MULTIUSE,
            out _classRegistration);

        if (hr < 0)
        {
            Console.Error.WriteLine($"CoRegisterClassObject failed: 0x{hr:X8}");
            Marshal.ThrowExceptionForHR(hr);
        }

        Console.WriteLine($"COM class object registered. CLSID: {{{clsid}}}");
        Console.WriteLine("Server is running. Press Ctrl+C to stop.");
        Console.WriteLine();

        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            _running = false;
            PostQuitMessage(0);
        };

        // STA message pump — required for COM cross-apartment marshalling
        while (_running)
        {
            int result = GetMessage(out MSG msg, IntPtr.Zero, 0, 0);
            if (result <= 0) break; // WM_QUIT or error
            TranslateMessage(ref msg);
            DispatchMessage(ref msg);
        }

        Console.WriteLine("Message pump exited.");
    }

    public void Dispose()
    {
        if (_classRegistration != 0)
        {
            CoRevokeClassObject(_classRegistration);
            _classRegistration = 0;
            Console.WriteLine("COM class object revoked.");
        }
    }
}
