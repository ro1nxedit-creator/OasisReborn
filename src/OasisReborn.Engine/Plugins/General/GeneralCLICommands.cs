#nullable disable warnings
using System;
using System.Threading.Tasks;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Components.Command;

namespace OasisReborn.Engine.Plugins.General;

public class StartClientCommand : ICLICommand
{
    public string Name => "start-client";
    public string Description => "Starts the Silkroad client.";

    public void Execute(string[] args)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                await GeneralPlugin.Instance.Manager.StartClientAsync().ConfigureAwait(false);
                Log.Notify("Client started");
            }
            catch (Exception ex)
            {
                Log.Error($"Failed to start client: {ex.Message}");
            }
        });
    }
}

public class ShowClientCommand : ICLICommand
{
    public string Name => "show";
    public string Description => "Shows the Silkroad client.";

    public void Execute(string[] args)
    {
        ClientManager.SetVisible(true);
    }
}

public class HideClientCommand : ICLICommand
{
    public string Name => "hide";
    public string Description => "Hides the Silkroad client.";

    public void Execute(string[] args)
    {
        ClientManager.SetVisible(false);
    }
}
