using ScriptInterfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ScriptFunctions
{
    public static class ScriptManager
    {
        public static IDamageManager Damage { get; set; }
        public static IChestManager Chest { get; set; }
        public static IRewardsManager Reward { get; set; }
        public static ITaskWrapper Task { get; set; }
        public static IShopWrapper Shop { get; set; }
        public static IRobotAIManager RobotAI { get; set; }
        public static ISoulBoneManager SoulBone { get; set; }
        public static ISoulRingManager SoulRing { get; set; }
        public static IEquipmentManager Equipment { get; set; }
        public static IBattlePower BattlePower { get; set; }
        public static IDrawManager Draw { get; set; }
        public static ITowerManager TowerManager { get; set; }

        public static void Init(string basePath)
        {
            Clear();

            ScriptPool scriptmanager = new ScriptPool();

            string path = Path.Combine(basePath, "ScriptWrapper.dll");

            scriptmanager.LoadCSharpDll(null, new string[] { path });

            IEnumerable<IDamageManager> scripts = scriptmanager.GetScripts<IDamageManager>();
            foreach (var script in scripts)
            {
                if (script is IDamageManager)
                {
                    Damage = script;
                    break;
                }

            }

            IEnumerable<IChestManager> ChestScripts = scriptmanager.GetScripts<IChestManager>();
            foreach (var script in ChestScripts)
            {
                if (script is IChestManager)
                {
                    Chest = script;
                    break;
                }
            }

            IEnumerable<IRewardsManager> RewardScripts = scriptmanager.GetScripts<IRewardsManager>();
            foreach (var script in RewardScripts)
            {
                if (script is IRewardsManager)
                {
                    Reward = script;
                    break;
                }
            }

            IEnumerable<ISoulBoneManager> soulboneScripts = scriptmanager.GetScripts<ISoulBoneManager>();
            foreach(var script in soulboneScripts)
            {
                if(script is ISoulBoneManager)
                {
                    SoulBone = script;
                    break;
                }
            }

            IEnumerable<IEquipmentManager> equipmentScripts = scriptmanager.GetScripts<IEquipmentManager>();
            foreach(var script in equipmentScripts)
            {
                if(script is IEquipmentManager)
                {
                    Equipment = script;
                    break;
                }
            }

            IEnumerable<IBattlePower> battlePowerScripts = scriptmanager.GetScripts<IBattlePower>();
            foreach (var script in battlePowerScripts)
            {
                if (script is IBattlePower)
                {
                    BattlePower = script;
                    break;
                }
            }

            IEnumerable<ISoulRingManager> soulringScripts = scriptmanager.GetScripts<ISoulRingManager>();
            foreach (var script in soulringScripts)
            {
                if (script is ISoulRingManager)
                {
                    SoulRing = script;
                    break;
                }
            }

            IEnumerable<ITaskWrapper> taskScripts = scriptmanager.GetScripts<ITaskWrapper>();
            foreach (var script in taskScripts)
            {
                if (script is ITaskWrapper)
                {
                    Task = script;
                    break;
                }
            }

            IEnumerable<IShopWrapper> shopScripts = scriptmanager.GetScripts<IShopWrapper>();
            foreach (var script in shopScripts)
            {
                if (script is IShopWrapper)
                {
                    Shop = script;
                    break;
                }
            }

            IEnumerable<IRobotAIManager> robotAiScripts = scriptmanager.GetScripts<IRobotAIManager>();
            foreach (var script in robotAiScripts)
            {
                if (script is IRobotAIManager)
                {
                    RobotAI = script;
                    break;
                }
            }

            IEnumerable<IDrawManager> drawScripts = scriptmanager.GetScripts<IDrawManager>();
            foreach (var script in drawScripts)
            {
                if (script is IDrawManager)
                {
                    Draw = script;
                    break;
                }
            }

            IEnumerable<ITowerManager> towerScripts = scriptmanager.GetScripts<ITowerManager>();
            foreach (var script in towerScripts)
            {
                if (script is ITowerManager)
                {
                    TowerManager = script;
                    break;
                }
            }
        }

        public static void Clear()
        {
            Damage = null;
        }
    }
}

