using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System.Collections.Generic;

namespace ServerModels
{
    public class GodPathTaskModel
    {
        public int Id { get; private set; }
        public int Stage { get; private set; }
        public GodPathTaskType GodPathType { get; private set; }

        public int Position { get; private set; }
        public int Level { get; private set; }
        public int DungeonId { get; private set; }
        public int SoulRingMaxLevelCount { get; private set; }
        public int SuperSoulRingCount { get; private set; }

        public int HungingDiffcute { get; private set; }
        public int HungingCount { get; private set; }
        public int SecretAreaTireCount { get; private set; }

        public Data Data { get; private set; }

        public string GetReward()
        {
            return Data.GetString("Reward");
        }

        public GodPathTaskModel(Data data)
        {
            Init(data);
        }

        private void Init(Data data)
        {
            Data = data;

            Id = data.ID;
            Stage = data.GetInt("Stage");
            GodPathType = (GodPathTaskType)data.GetInt("Type");
            DungeonId = data.GetInt("DungeonId");
            Position = data.GetInt("Position");
            Level = data.GetInt("Level");
            SoulRingMaxLevelCount = data.GetInt("SoulRingMaxLevelCount");
            SuperSoulRingCount = data.GetInt("SuperSoulRingCount");
            HungingDiffcute = data.GetInt("HungingDiffcute");
            HungingCount = data.GetInt("HungingCount");
            SecretAreaTireCount = data.GetInt("SecretAreaTireCount");
        }
    }
}
