#nullable disable warnings
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using OasisReborn.Core.Sessions;

namespace OasisReborn.Core.Components;

/// <summary>
///     Starts the Silkroad client, injects the OasisReborn agent into it and stops it again.
///     The proxy port is passed to the agent through the OASISREBORN_PROXY_PORT environment variable.
/// </summary>
public sealed class GameClientLauncher : IGameClientLauncher
{
    private const string AgentDllName = "OasisRebornAgent.dll";

    /// <summary>The client executable used when no name is configured.</summary>
    private const string DefaultClientExecutable = "sro_client.exe";

    private const uint PROCESS_ALL_ACCESS = 0x1F0FFF;
    private const uint MEM_COMMIT = 0x1000;
    private const uint MEM_RESERVE = 0x2000;
    private const uint MEM_RELEASE = 0x8000;
    private const uint PAGE_READWRITE = 0x04;

    private Process _process;

    public bool IsRunning => _process != null && !_process.HasExited;

    /// <summary>
    ///     Finds the client executable: the configured name, or <c>sro_client.exe</c> when none is set.
    ///     Returns <c>null</c> when the file is not there.
    /// </summary>
    public static string ResolveClientPath(string directory, string executable)
    {
        if (string.IsNullOrWhiteSpace(directory))
            return null;

        var name = string.IsNullOrWhiteSpace(executable) ? DefaultClientExecutable : executable;
        var path = Path.Combine(directory, name);

        return File.Exists(path) ? path : null;
    }

    public Task<bool> Start()
    {
        var directory = GlobalConfig.Profile.SilkroadDirectory;

        var clientPath = ResolveClientPath(directory, GlobalConfig.Profile.SilkroadExecutable);
        if (clientPath == null)
        {
            Log.Warn("[Launcher] Set the Silkroad directory (and the client exe name) in the Settings page first.");
            return Task.FromResult(false);
        }

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = clientPath,
                WorkingDirectory = directory,
                UseShellExecute = false,
            };
            startInfo.Environment["OASISREBORN_PROXY_PORT"] = SessionManager.Current.Port.ToString();

            _process = Process.Start(startInfo);
            if (_process == null)
                return Task.FromResult(false);

            InjectAgent(_process);
            SessionManager.Current.Proxy?.AttachAgent(_process.Id);
            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            Log.Error($"[Launcher] Could not start the client: {ex.Message}");
            return Task.FromResult(false);
        }
    }

    public void Kill()
    {
        try
        {
            if (_process != null && !_process.HasExited)
                _process.Kill();

            _process = null;
        }
        catch (Exception ex)
        {
            Log.Error($"[Launcher] Could not stop the client: {ex.Message}");
        }
    }

    public void SetTitle(string title)
    {
        if (_process == null || _process.HasExited)
            return;

        SetWindowText(_process.MainWindowHandle, title);
    }

    public void SetVisible(bool visible)
    {
        if (_process == null || _process.HasExited)
            return;

        ShowWindow(_process.MainWindowHandle, visible ? SW_SHOW : SW_HIDE);
    }

    private static void InjectAgent(Process process)
    {
        var agentPath = Path.Combine(AppContext.BaseDirectory, AgentDllName);
        if (!File.Exists(agentPath))
        {
            Log.Error($"[Launcher] Agent not found: {agentPath}");
            return;
        }

        var pathBytes = Encoding.Unicode.GetBytes(agentPath + "\0");

        var handle = OpenProcess(PROCESS_ALL_ACCESS, false, process.Id);
        if (handle == IntPtr.Zero)
        {
            Log.Error($"[Launcher] Could not open the client process ({Marshal.GetLastWin32Error()}).");
            return;
        }

        try
        {
            var remotePath = VirtualAllocEx(
                handle,
                IntPtr.Zero,
                (uint)pathBytes.Length,
                MEM_COMMIT | MEM_RESERVE,
                PAGE_READWRITE
            );
            if (remotePath == IntPtr.Zero)
            {
                Log.Error($"[Launcher] Could not allocate memory in the client ({Marshal.GetLastWin32Error()}).");
                return;
            }

            try
            {
                WriteProcessMemory(handle, remotePath, pathBytes, pathBytes.Length, out _);

                var loadLibrary = GetProcAddress(GetModuleHandleW("kernel32.dll"), "LoadLibraryW");
                var thread = CreateRemoteThread(handle, IntPtr.Zero, 0, loadLibrary, remotePath, 0, IntPtr.Zero);

                if (thread == IntPtr.Zero)
                {
                    Log.Error($"[Launcher] Could not inject the agent ({Marshal.GetLastWin32Error()}).");
                    return;
                }

                WaitForSingleObject(thread, 5000);
                CloseHandle(thread);
            }
            finally
            {
                VirtualFreeEx(handle, remotePath, 0, MEM_RELEASE);
            }
        }
        finally
        {
            CloseHandle(handle);
        }
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint access, bool inheritHandle, int processId);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr VirtualAllocEx(
        IntPtr process,
        IntPtr address,
        uint size,
        uint allocationType,
        uint protect
    );

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool VirtualFreeEx(IntPtr process, IntPtr address, uint size, uint freeType);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool WriteProcessMemory(
        IntPtr process,
        IntPtr baseAddress,
        byte[] buffer,
        int size,
        out IntPtr written
    );

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr CreateRemoteThread(
        IntPtr process,
        IntPtr attributes,
        uint stackSize,
        IntPtr startAddress,
        IntPtr parameter,
        uint flags,
        IntPtr threadId
    );

    [DllImport("kernel32.dll")]
    private static extern uint WaitForSingleObject(IntPtr handle, uint milliseconds);

    [DllImport("kernel32.dll")]
    private static extern bool CloseHandle(IntPtr handle);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandleW(string moduleName);

    [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
    private static extern IntPtr GetProcAddress(IntPtr module, string name);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool SetWindowText(IntPtr window, string text);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr window, int command);

    private const int SW_HIDE = 0;
    private const int SW_SHOW = 5;
}
