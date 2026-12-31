#nullable disable warnings
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Engine.Plugins.General.Components;

namespace OasisReborn.Engine.Plugins.General
{
    public class GeneralManager
    {
        public OasisReborn.Core.Sessions.BotSession Session { get; set; }

        private int _reloginSeq;
        public bool IsClientless =>
            Session.Clientless && Kernel.Proxy != null && Kernel.Proxy.IsConnectedToAgentserver;
        public bool IsConnected => Kernel.Proxy != null && Kernel.Proxy.IsConnectedToAgentserver;

        public GeneralManager()
        {
            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            ClientlessManager.RegionalAuthHandler = HandleRegionalAuth;

            EventManager.SubscribeEvent("OnAgentServerConnected", OnAgentServerConnected);
            EventManager.SubscribeEvent("OnAgentServerDisconnected", OnAgentServerDisconnected);
            EventManager.SubscribeEvent("OnGatewayServerDisconnected", OnGatewayServerDisconnected);
            EventManager.SubscribeEvent("OnEnterGame", OnEnterGame);
            EventManager.SubscribeEvent("OnExitClient", OnExitClient);
            EventManager.SubscribeEvent("OnProfileChanged", OnProfileChanged);
        }

        private async Task<bool> HandleRegionalAuth()
        {
            if (Session.ClientType == GameClientType.RuSro)
                return await RuSroAuthService.Auth();
            else if (Session.ClientType == GameClientType.Japanese)
                return await JSROAuthService.GetTokenAsync();
            return true;
        }

        private void OnAgentServerConnected()
        {
            Interlocked.Increment(ref _reloginSeq);
            AutoLogin.Pending = false;
            EventManager.FireEvent("OnAutoLoginAborted");
        }

        private async void OnAgentServerDisconnected()
        {
            Kernel.Bot.Stop();

            // Skiped: Cuz managing from ClientlessManager
            if (Session.Clientless)
                return;

            ClientManager.Kill();

            if (GlobalConfig.Profile.Bot.EnableAutomatedLogin)
            {
                var reloginSeq = Interlocked.Increment(ref _reloginSeq);

                EventManager.FireEvent("OnAutoReloginStarted");

                int delay = 10000;
                if (GlobalConfig.Profile.Bot.EnableWaitAfterDC)
                    delay = (int)GlobalConfig.Profile.Bot.WaitAfterDC * 60 * 1000;

                Log.Warn($"Attempting relogin in {delay / 1000} seconds...");
                await Task.Delay(delay);

                if (reloginSeq != Volatile.Read(ref _reloginSeq))
                    return;

                var userAuthenticated = await HandleRegionalAuth();
                if (!userAuthenticated)
                {
                    Log.Warn("Regional auth failed!");
                    return;
                }

                await StartClientProcess();
                return;
            }
            EventManager.FireEvent("OnClientDisconnected");
        }

        private async void OnGatewayServerDisconnected()
        {
            AutoLogin.Pending = false;
            EventManager.FireEvent("OnAutoLoginAborted");

            var wasClientless = Session.Clientless;

            if (!Kernel.Proxy.IsConnectedToAgentserver && !Kernel.Proxy.IsSwitchingToAgentserver)
            {
                if (GlobalConfig.Profile.Bot.EnableAutomatedLogin)
                {
                    var reloginSeq = Interlocked.Increment(ref _reloginSeq);

                    EventManager.FireEvent("OnAutoReloginStarted");

                    // Gateway disconnect can happen briefly during Gateway -> Agent switch (or the switch can start late
                    // due to thread scheduling). Give it a short grace period before we decide it's a real DC.
                    await Task.Delay(2000);

                    if (reloginSeq != Volatile.Read(ref _reloginSeq))
                        return;

                    if (Kernel.Proxy.IsConnectedToAgentserver || Kernel.Proxy.IsSwitchingToAgentserver)
                        return;

                    EventManager.FireEvent("OnAutoReloginOngoing");

                    Log.StatusLang("Ready");
                    Kernel.Proxy.Shutdown();

                    int delay = 10000;
                    if (GlobalConfig.Profile.Bot.EnableWaitAfterDC)
                        delay = (int)GlobalConfig.Profile.Bot.WaitAfterDC * 60 * 1000;

                    Log.Warn($"Attempting relogin in {delay / 1000} seconds...");
                    await Task.Delay(delay);

                    // Prevent double-start if the disconnect event fires multiple times.
                    if (reloginSeq != Volatile.Read(ref _reloginSeq))
                        return;

                    var userAuthenticated = await HandleRegionalAuth();
                    if (!userAuthenticated)
                    {
                        Log.Warn("Regional auth failed!");
                        return;
                    }

                    if (wasClientless)
                    {
                        // Clientless relogin: restart proxy flow only.
                        Session.Clientless = true;
                        Session.Start();
                    }
                    else
                    {
                        // Client relogin: restart client process.
                        ClientManager.Kill();
                        await StartClientProcess();
                    }

                    return;
                }

                EventManager.FireEvent("OnClientDisconnected");

                Log.StatusLang("Ready");
                Kernel.Proxy.Shutdown();

                Session.Clientless = false;
            }
        }

        private async void OnEnterGame()
        {
            while (!Session.Ready)
                await Task.Delay(100);

            var startBot = GlobalConfig.Profile.Bot.StartBot;
            var useReturnScroll = GlobalConfig.Profile.Bot.UseReturnScroll;

            if (useReturnScroll)
                Session.Player.UseReturnScroll();

            if (startBot)
                Kernel.Bot.Start();
        }

        private void OnExitClient()
        {
            Log.StatusLang("Ready");

            if (Session.Clientless)
                return;

            if (!GlobalConfig.Profile.Bot.StayConnected)
            {
                Kernel.Proxy.Shutdown();
            }
            else
            {
                if (!Kernel.Proxy.IsConnectedToAgentserver)
                    return;

                if (!ClientlessManager.TryGoClientless())
                    return;

                EventManager.FireEvent("OnSwitchToClientless");

                Log.NotifyLang("ClientlessModeActivated");
            }
        }

        private void OnProfileChanged()
        {
            Accounts.Load();
        }

        private async Task StartClientProcess()
        {
            EventManager.FireEvent("OnClientProcessStarted");
            Session.Start();

            await Task.Run(async () =>
            {
                var startedResult = await ClientManager.Start();
                if (!startedResult)
                {
                    OnExitClient();
                    Log.WarnLang("ClientStartingError");
                }
            });
        }

        public void ChangeSilkroadPath(string path)
        {
            GlobalConfig.Profile.SilkroadDirectory = Path.GetDirectoryName(path);
            GlobalConfig.Profile.SilkroadExecutable = Path.GetFileName(path);
            GlobalConfig.Save();
        }

        public void GoClientless()
        {
            if (Session.Clientless)
                return;

            if (!ClientlessManager.TryGoClientless())
                return;
            ClientManager.Kill();

            EventManager.FireEvent("OnSwitchToClientless");
        }

        public async Task StartClientlessAsync()
        {
            await Task.Run(async () =>
            {
                if (Session.Clientless)
                    return;

                var started = false;
                Session.Clientless = true;
                try
                {
                    Log.StatusLang("StartingClientless");
                    EventManager.FireEvent("OnClientlessProcessStarted");

                    var userAuthenticated = await HandleRegionalAuth();
                    if (!userAuthenticated)
                    {
                        Log.Warn("Regional auth failed!");
                        return;
                    }

                    Session.Start();
                    started = true;
                }
                finally
                {
                    if (!started)
                    {
                        Session.Clientless = false;
                        EventManager.FireEvent("OnClientDisconnected");
                    }
                }
            });
        }

        public async Task DisconnectAsync()
        {
            var proxy = Kernel.Proxy;
            await Task.Run(() =>
            {
                Session.Clientless = false;
                AutoLogin.Pending = false;
                EventManager.FireEvent("OnAutoLoginAborted");
                EventManager.FireEvent("OnAutoReloginOngoing");
                proxy?.Shutdown();
            });
        }

        public async Task StartClientAsync()
        {
            try
            {
                var userAuthenticated = await HandleRegionalAuth();
                if (!userAuthenticated)
                {
                    Log.Warn("Regional auth failed!");
                    return;
                }

                // the game data is loaded at startup only when the Silkroad directory is set;
                // it may have been set later in the Settings page
                if (!Startup.EnsureGameData(Session))
                {
                    Log.Error("[General] The game data is not loaded: set the Silkroad directory in the Settings page.");
                    return;
                }

                await StartClientProcess();
            }
            catch (Exception ex)
            {
                Log.Error($"[General] Could not start the client: {ex.Message}");
            }
        }

        public void KillClient()
        {
            if (!IsClientless)
            {
                ClientManager.Kill();
            }
        }
    }
}
