#nullable disable warnings
using System.Timers;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Config.PlayerConfigProfile;
using OasisReborn.Engine.Training.Bundle;

namespace OasisReborn.Engine.Training
{
    public class TrainingManager
    {
        public OasisReborn.Core.Sessions.BotSession Session { get; set; }

        private readonly System.Timers.Timer _pickPetTimer = new(200);

        public TrainingManager()
        {
            _pickPetTimer.Elapsed += OnPickPetTimerElapsed;
            _pickPetTimer.AutoReset = true;
            _pickPetTimer.Start();
        }

        public static void ApplyTrainingArea(float x, float y, ushort region)
        {
            Position pos = new(x, y, region);

            var currentArea = PlayerConfig.Profile.Training.Areas.Find(a => a.IsActive);

            if (currentArea == null)
            {
                currentArea = new TrainingAreaConfig
                {
                    Name = "Custom Area",
                    Region = pos.Region.Id,
                    X = pos.XOffset,
                    Y = pos.YOffset,
                    Z = pos.ZOffset,
                    IsActive = true,
                };

                PlayerConfig.Profile.Training.Areas.Add(currentArea);
            }

            currentArea.Region = pos.Region.Id;
            currentArea.X = pos.XOffset;
            currentArea.Y = pos.YOffset;
            currentArea.Z = pos.ZOffset;
            currentArea.IsActive = true;

            Log.Notify(
                "[Training area] New training area coordinates set. "
                    + $"X: {pos.XOffset}, Y: {pos.YOffset}, Z: {pos.ZOffset}, Region: {pos.Region}"
            );
            EventManager.FireEvent("OnSetTrainingArea");
        }

        private void OnPickPetTimerElapsed(object sender, ElapsedEventArgs e)
        {
            if (Kernel.Bot.Running || !Session.Ready)
                return;
            if (Bundles.Loop.Config == null || Session.Player == null)
                return;
            if (
                Bundles.Loot.Config.UseAbilityPet
                && Session.Player.HasActiveAbilityPet
                && !Session.PickupManager.RunningAbilityPetPickup
            )
                Session.PickupManager.RunAbilityPet(Session.Player.Position);
        }
    }
}
