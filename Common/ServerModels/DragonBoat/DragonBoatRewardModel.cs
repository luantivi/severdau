using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DragonBoatRewardModel
    {
        public int Id { get; set; }
        public int Period { get; set; }
        public int RewardType { get; set; }//2 买了通行证的 1 都有的
        public string Reward { get; set; }// 内容
        public int AvailableDistance { get; set; }// 可以获奖的距离

        public DragonBoatRewardModel(Data data, int period)
        {
            Id = data.ID;
            Period = period;
            RewardType = data.GetInt("RewardType");
            Reward = data.GetString("Reward");
            AvailableDistance = data.GetInt("AvailableDistance");
        }
    }
}
