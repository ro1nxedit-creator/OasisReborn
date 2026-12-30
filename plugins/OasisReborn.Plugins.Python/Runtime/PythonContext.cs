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
        }

        public PythonManager Manager { get; }
        public IPythonGuiHost GuiHost { get; }
        public PythonExecutor Executor { get; }
        public Action<string> Log { get; }
    }
}
