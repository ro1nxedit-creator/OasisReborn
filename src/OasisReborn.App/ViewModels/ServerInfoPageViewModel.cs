using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using OasisReborn.Core.Sessions;
using OasisReborn.Engine.Plugins.General.Models;
using OasisReborn.Engine.Plugins.ServerInfo;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     One server in the server info page.
/// </summary>
public sealed class ServerRowViewModel
{
    public ServerRowViewModel(Server server)
    {
        Name = server.Name ?? "—";
        Status = server.Status ? "متاح" : "مقفول";
        Capacity = $"{server.CurrentCapacity} / {server.MaxCapacity}";
        State = server.State ?? "—";
    }

    public string Name { get; }

    public string Status { get; }

    public string Capacity { get; }

    public string State { get; }
}

/// <summary>
///     The server info page: the server list the login server sent, and the server we joined.
/// </summary>
public partial class ServerInfoPageViewModel : ObservableObject
{
    public ObservableCollection<ServerRowViewModel> Servers { get; } = new();

    public string Summary => Servers.Count == 0 ? "مفيش سيرفرات" : $"{Servers.Count} سيرفر";

    public string JoinedServer => SessionManager.Current.JoinedServer ?? "—";

    /// <summary>
    ///     Re-reads the server list.
    /// </summary>
    public void Refresh()
    {
        Servers.Clear();

        var servers = ServerInfoManager.GetServers();
        if (servers != null)
        {
            foreach (var server in servers)
                Servers.Add(new ServerRowViewModel(server));
        }

        OnPropertyChanged(nameof(Summary));
        OnPropertyChanged(nameof(JoinedServer));
    }
}
