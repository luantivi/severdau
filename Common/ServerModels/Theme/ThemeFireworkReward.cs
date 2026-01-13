using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ThemeFireworkAccumulateReward
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int RewardType { get; private set; }//1:累计开启4级烟花奖励 2:烟花积分奖励
        public int Count { get; private set; }
        public string Reward { get; private set; }

        public ThemeFireworkAccumulateReward(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            RewardType = data.GetInt("RewardType");
            Count = data.GetInt("Count");
            Reward = data.GetString("Reward");
        }
    }
}
