#nullable disable warnings
﻿using OasisReborn.Core.Plugins;
using OasisReborn.Engine.Plugins.Protection.Components.Pet;
using OasisReborn.Engine.Plugins.Protection.Components.Player;
using OasisReborn.Engine.Plugins.Protection.Components.Town;

namespace OasisReborn.Engine.Plugins.Protection
{
    public class ProtectionPlugin : IPlugin
    {
        public string InternalName => "OasisReborn.Engine.Plugins.Protection";
        public static ProtectionPlugin Instance { get; private set; }
        public ProtectionManager Manager { get; private set; }

        public void Initialize()
        {
            Instance = this;
            Manager = new ProtectionManager();

            //Player handlers
            new HealthManaRecoveryHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new UniversalPillHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new VigorRecoveryHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new StatPointsHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();

            //Pet handlers
            new CosHealthRecoveryHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new CosHGPRecoveryHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initiliaze();
            new CosBadStatusHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new CosReviveHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new AutoSummonAttackPet { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();

            //Back town
            new DeadHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new AmmunitionHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new InventoryFullHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new PetInventoryFullHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new NoManaPotionsHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new NoHealthPotionsHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new LevelUpHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new DurabilityLowHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
            new FatigueHandler { Session = OasisReborn.Core.Sessions.SessionManager.Current }.Initialize();
        }

        public void OnLoadCharacter() { }
    }
}
