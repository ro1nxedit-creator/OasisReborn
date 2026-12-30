using System;

namespace OasisReborn.Plugins.Python.Runtime
{
    public class PythonContext
    {
        public PythonContext(PythonManager manager, IPythonGuiHost guiHost, PythonExecutor executor, Action<string> log)
        {
            Manager = manager;
            GuiHost = guiHost;
            Executor = executor;
            Log = log;
            Session = OasisReborn.Core.Sessions.SessionManager.Current;
        }

        public PythonManager Manager { get; }

        /// <summary>The session the Python API reads and writes.</summary>
        public OasisReborn.Core.Sessions.BotSession Session { get; }
        public IPythonGuiHost GuiHost { get; }
        public PythonExecutor Executor { get; }
        public Action<string> Log { get; }
    }
}
