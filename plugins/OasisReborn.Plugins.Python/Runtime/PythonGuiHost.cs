#nullable disable warnings
namespace OasisReborn.Plugins.Python.Runtime;

/// <summary>
///     The tab surface the Python plugins can add pages to; the Avalonia UI implements it later.
/// </summary>
public interface IPythonGuiHost
{
    void Clear();

    void RemovePluginPage(string pluginId);
}

/// <summary>
///     Default host used when no UI is attached.
/// </summary>
internal sealed class NullPythonGuiHost : IPythonGuiHost
{
    public void Clear() { }

    public void RemovePluginPage(string pluginId) { }
}
