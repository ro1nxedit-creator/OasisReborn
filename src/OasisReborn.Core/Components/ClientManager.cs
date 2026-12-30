#nullable disable warnings
using System.Threading.Tasks;

namespace OasisReborn.Core.Components;

/// <summary>
///     Starts and stops the game client. The launcher is rewritten together with the agent;
///     this is the seam the plugins talk to.
/// </summary>
public interface IGameClientLauncher
{
    bool IsRunning { get; }

    Task<bool> Start();

    void Kill();

    void SetTitle(string title);

    void SetVisible(bool visible);
}

/// <summary>
///     Static facade over the current <see cref="IGameClientLauncher" />.
/// </summary>
public static class ClientManager
{
    public static IGameClientLauncher Launcher { get; set; } = new NullGameClientLauncher();

    public static bool IsRunning => Launcher.IsRunning;

    public static Task<bool> Start() => Launcher.Start();

    public static void Kill() => Launcher.Kill();

    public static void SetTitle(string title) => Launcher.SetTitle(title);

    public static void SetVisible(bool visible) => Launcher.SetVisible(visible);
}

/// <summary>
///     Default launcher: logs and reports that no client was started.
/// </summary>
internal sealed class NullGameClientLauncher : IGameClientLauncher
{
    public bool IsRunning => false;

    public Task<bool> Start()
    {
        Log.Warn("[ClientManager] No game client launcher is wired yet.");
        return Task.FromResult(false);
    }

    public void Kill() { }

    public void SetTitle(string title) { }

    public void SetVisible(bool visible) { }
}
