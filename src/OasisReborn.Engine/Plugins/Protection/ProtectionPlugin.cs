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
            HealthManaRecoveryHandler.Initialize();
            UniversalPillHandler.Initialize();
            VigorRecoveryHandler.Initialize();
            StatPointsHandler.Initialize();

            //Pet handlers
            CosHealthRecoveryHandler.Initialize();
            CosHGPRecoveryHandler.Initiliaze();
            CosBadStatusHandler.Initialize();
            CosReviveHandler.Initialize();
            AutoSummonAttackPet.Initialize();

            //Back town
            DeadHandler.Initialize();
            AmmunitionHandler.Initialize();
            InventoryFullHandler.Initialize();
            PetInventoryFullHandler.Initialize();
            NoManaPotionsHandler.Initialize();
            NoHealthPotionsHandler.Initialize();
            LevelUpHandler.Initialize();
            DurabilityLowHandler.Initialize();
            FatigueHandler.Initialize();
        }

        public void OnLoadCharacter() { }
    }
}
