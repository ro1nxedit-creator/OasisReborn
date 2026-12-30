#nullable disable warnings
﻿using System.Collections.Generic;
using System.Threading;

namespace OasisReborn.Core.Components.Scripting.Commands;

internal class SuppliesScriptCommand : IScriptCommand
{
    public Sessions.BotSession Session { get; set; }

    #region Properties

    public string Name => "supply";

    public bool IsBusy { get; private set; }

    public Dictionary<string, string> Arguments => new() { { "Codename", "The code name of the NPC" } };

    #endregion Properties

    #region Methods

    public bool Execute(string[] arguments = null)
    {
        if (arguments == null || arguments.Length < Arguments.Count)
        {
            Log.Warn("[Script] Invalid buy command: NPC code name information missing.");

            return false;
        }

        try
        {
            IsBusy = true;
            Log.Notify("[Script] Receiving supplies...");

            Session.ShoppingManager.ReceiveSupplies(arguments[0]);
            while (!Session.ShoppingManager.Finished)
                Thread.Sleep(50);

            return true;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public void Stop()
    {
        IsBusy = false;
    }

    #endregion Methods
}
