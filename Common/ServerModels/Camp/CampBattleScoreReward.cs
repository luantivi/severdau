using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CampBattleRewardModel
    {
        public int Id { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
        public int EmailId { get; set; }
        public string RewardsWin { get; set; }
        public string RewardsLose { get; set; }
        public string RewardsDeuce { get; set; }

        public CampBattleRewardModel(Data data)
        {
            Id = data.ID;
            EmailId = data.GetInt("EmailId");
            Min = data.GetInt("Min");
            Max = data.GetInt("Max");
            RewardsWin = data.GetString("RewardsWin");
            RewardsLose = data.GetString("RewardsLose");
            RewardsDeuce = data.GetString("RewardsDeuce");
        }
    }
}
