using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class RankRewardModel
    {
        public int Id { get; set; }
        public RankType type { get; set; }
        public int ConditionValue { get; set; }
        public string DropReward { get; set; }

        public RankRewardModel(Data data)
        {
            Id = data.ID;
            type = (RankType)data.GetInt("RankType");
            ConditionValue = data.GetInt("ConditionValue");
            DropReward = data.GetString("DropReward");
        }
    }
}
