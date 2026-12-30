#nullable disable warnings
﻿using System.Linq;
using OasisReborn.Core;

namespace OasisReborn.Engine.Plugins.Protection.Components.Town;

public abstract class AbstractTownHandler
{

    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }
    private readonly ushort[] TownSpawnRegionIds =
    {
        22106,
        22617,
        22618,
        22874,
        23087,
        23088,
        23345,
        23346,
        23602,
        23603,
        23687,
        25000,
        26265,
        26959,
        27243,
        27244,
        27499,
        27500,
    };

    public bool PlayerInTownScriptRegion()
    {
        var regionId = Session.Player.Position.Region;

        return TownSpawnRegionIds.Contains(regionId);
    }
}
