#nullable disable warnings
using OasisReborn.Core.Components.Command;
using OasisReborn.Core.Plugins;
using OasisReborn.Engine.Plugins.General.Components;

namespace OasisReborn.Engine.Plugins.General
{
    public class GeneralPlugin : IPlugin
    {
        public string InternalName => "OasisReborn.Engine.Plugins.General";
        public static GeneralPlugin Instance { get; private set; }
        public GeneralManager Manager { get; private set; }

        public void Initialize()
        {
            Instance = this;
            Manager = new GeneralManager { Session = OasisReborn.Core.Sessions.SessionManager.Current };
            AutoLogin.Session = Manager.Session;
            Serverlist.Session = Manager.Session;
            Accounts.Load();

            CLIManager.Register(new StartClientCommand());
            CLIManager.Register(new ShowClientCommand());
            CLIManager.Register(new HideClientCommand());
        }

        public void OnLoadCharacter() { }
    }
}
