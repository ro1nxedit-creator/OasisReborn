using OasisReborn.Core.Plugins;
using OasisReborn.Plugins.Python.Views;

namespace OasisReborn.Plugins.Python
{
    public class PythonPlugin : IPlugin
    {
        public string InternalName => "OasisReborn.Plugins.Python";
        public static PythonPlugin Instance { get; private set; }
        public PythonManager Manager { get; private set; }

        public void Initialize()
        {
            Instance = this;
            Manager = new PythonManager();
            View.Instance.AttachManager(Manager);
            Manager.Initialize();
        }

        public void OnLoadCharacter() { }
    }
}
