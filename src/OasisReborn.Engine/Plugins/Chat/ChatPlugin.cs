#nullable disable warnings
using OasisReborn.Core.Components.Command;
using OasisReborn.Core.Plugins;

namespace OasisReborn.Engine.Plugins.Chat
{
    public class ChatPlugin : IPlugin
    {
        public string InternalName => "OasisReborn.Engine.Plugins.Chat";
        public static ChatPlugin Instance { get; private set; }
        public ChatManager Manager { get; private set; }

        public void Initialize()
        {
            Instance = this;
            Manager = new ChatManager();
            Bundle.Chat.Session = OasisReborn.Core.Sessions.SessionManager.Current;

            CLIManager.Register(new ChatCLICommand());
        }

        public void OnLoadCharacter() { }
    }
}
