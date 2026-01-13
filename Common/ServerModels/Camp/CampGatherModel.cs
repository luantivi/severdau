using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CampGatherModel
    {
        public int Id { get; private set; }
        public int Type { get; private set; }
        public int DungeonId { get; private set; }
        public int Weight { get; private set; }
        public string SuccessReward { get; private set; }
        public string FailReward { get; private set; }
        public int SuccessScore { get; private set; }
        public string ExtraReward { get; private set; }
        public string BasicReward { get; private set; }

        public CampGatherModel(Data data)
        {
            Id = data.ID;
            Type = data.GetInt("Type");
            DungeonId = data.GetInt("DungeonId");
            Weight = data.GetInt("Weight");
            SuccessReward = data.GetString("SuccessReward");
            FailReward = data.GetString("FailReward");
            SuccessScore = data.GetInt("SuccessScore");
            ExtraReward = data.GetString("ExtraReward");
            BasicReward = data.GetString("BasicReward");
        }
    }
}
