#nullable disable warnings
﻿using OasisReborn.FileSystem;
using OasisReborn.Core.Event;

namespace OasisReborn.Core.Client;

public class GatewayInfo
{
    #region Constants

    internal const string Filename = @"GATEPORT.TXT";

    #endregion Constants

    public ushort Port { get; set; }

    /// <summary>
    ///     Loads this instance.
    /// </summary>
    /// <returns></returns>
    internal static GatewayInfo Load(IFileSystem mediaPk2)
    {
        var result = new GatewayInfo();
        if (mediaPk2 == null)
        {
            Log.Notify("Could not load the GATEPORT.TXT file, because there is no active Archive.");
            return result;
        }

        if (!mediaPk2.TryGetFile(Filename, out var file))
        {
            Log.Error("Could not load the GATEPORT.txt file, because the file was not found.");
            return result;
        }

        if (!ushort.TryParse(file.ReadAllText(), out var port))
        {
            Log.Error("Could not load the GATEPORT.txt file, because the data doesn't contain port information");
            return result;
        }

        result.Port = port;

        EventManager.FireEvent("OnLoadGateport", result);

        return result;
    }
}
