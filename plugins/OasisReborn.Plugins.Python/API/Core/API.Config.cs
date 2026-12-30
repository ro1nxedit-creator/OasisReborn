using System.IO;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Plugins.Python.Runtime;

namespace OasisReborn.Plugins.Python.API.Core
{
    public class ConfigAPI : IPythonPlugin
    {
        private PythonContext _context;

        /// <summary>
        /// Unique module name of the plugin.
        /// </summary>
        public string ModuleName => "config";

        public void Init(PythonContext context) => _context = context;

        public string get_config_dir() => Path.Combine(Kernel.BasePath, "User");

        public string get_config_path()
        {
            var player = _context.Session.Player;
            return player == null
                ? ProfileManager.GetProfileDirectory(ProfileManager.SelectedProfile)
                : PlayerConfig.GetConfigPath(player.Name);
        }

        public string get_log_dir() => Path.Combine(get_config_dir(), "Logs");

        public string get_log_path()
        {
            var player = _context.Session.Player;
            var logDirectory = get_log_dir();
            return player == null
                ? logDirectory
                : Path.Combine(logDirectory, $"{ProfileManager.SelectedProfile}-{player.Name}");
        }

        public string get_python_dir() => PythonPaths.PythonRoot;

        public string get_plugin_dir() => PythonPaths.PluginsRoot;
    }
}
