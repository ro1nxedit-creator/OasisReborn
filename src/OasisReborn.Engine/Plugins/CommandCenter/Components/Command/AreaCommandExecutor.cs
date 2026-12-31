#nullable disable warnings
using OasisReborn.Core;
using OasisReborn.Core.Components.Command;
using OasisReborn.Core.Event;

namespace OasisReborn.Engine.Plugins.CommandCenter.Components.Command;

internal class AreaCommandExecutor : ICommandExecutor
{
    public OasisReborn.Core.Sessions.BotSession Session { get; set; }

    public string CommandName => "area";

    public string CommandDescription => "Set the training area";

    public bool Execute(bool silent)
    {
        if (!silent)
            Session.ShowNotification(
                $"[RSBot] Setting training area to X={Session.Player.Position.X:0.00} Y={Session.Player.Position.Y:0.00} R=50"
            );

        var activeArea = PlayerConfig.Profile.Training.Areas.Find(a => a.IsActive);
        if (activeArea == null)
            return false;

        activeArea.X = Session.Player.Position.XOffset;
        activeArea.Y = Session.Player.Position.YOffset;
        activeArea.Z = Session.Player.Position.ZOffset;
        activeArea.Region = Session.Player.Position.Region.Id;
        activeArea.Radius = 50;

        PlayerConfig.Save();

        EventManager.FireEvent("OnSetTrainingArea");

        return true;
    }
}
