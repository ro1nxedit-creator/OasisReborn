#nullable disable warnings
using System;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Plugins;
using OasisReborn.Engine.Training.Bot;
using OasisReborn.Engine.Training.Bundle;
using OasisReborn.Engine.Training.Components;
using OasisReborn.Engine.Training.Subscriber;

namespace OasisReborn.Engine.Training
{
    public class TrainingBase : IBotbase
    {
        public OasisReborn.Core.Sessions.BotSession Session { get; set; }

        public TrainingManager Manager { get; private set; }
        public string Name => "OasisReborn.Engine.Training";
        public Area Area => Container.Bot.Area;

        /// <summary>
        ///     Ticks this instance. It's the botbase main-loop
        /// </summary>
        public void Tick()
        {
            if (!Kernel.Bot.Running)
                return;

            if (Session.Player.Exchanging)
                return;

            if (Session.Player.Untouchable)
                return;

            if (Session.Player.State.LifeState == LifeState.Dead)
                return;

            //Begin the loopback if needed
            if (Container.Bot.Area.Position.DistanceToPlayer() > Container.Bot.Area.Radius + 50)
                Bundles.Loop.Start();

            if (Bundles.Loop.Running)
                return;

            //Nothing if in scroll state!
            if (
                Session.Player.State.ScrollState == ScrollState.NormalScroll
                || Session.Player.State.ScrollState == ScrollState.ThiefScroll
            )
                return;

            try
            {
                Container.Bot.Tick();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex);
            }
        }

        /// <summary>
        ///     Starts this instance.
        /// </summary>
        public void Start()
        {
            if (Kernel.Bot.Botbase.Area.Position.X == 0)
            {
                Log.WarnLang("ConfigureTrainingAreaBeforeStartBot");
                Kernel.Bot.Stop();
            }

            //Already reloading when config saved via ConfigSubscriber
            //Bundles.Reload();
            //Container.Bot.Reload();
        }

        /// <summary>
        ///     Stops this instance.
        /// </summary>
        public void Stop()
        {
            lock (Container.Lock)
            {
                Bundles.Stop();
            }
        }

        /// <summary>
        ///     Always initialize the botbase so other botbases can make use of its otherwise internal features.
        /// </summary>
        public void Register()
        {
            Manager = new TrainingManager { Session = Session };
            Container.Lock = new object();
            Container.Bot = new Botbase { Session = Session };
            NavigationManager.Session = Session;

            //Bundles.Reload();

            Bundles.Attach(Session);

            BundleSubscriber.SubscribeEvents();
            ConfigSubscriber.SubscribeEvents();
            TeleportSubscriber.SubscribeEvents();

            Session.ScriptManager.AddCommand(new TrainingAreaScriptCommand());
            Log.Debug("[Training] Botbase registered to the kernel!");
        }
    }
}
