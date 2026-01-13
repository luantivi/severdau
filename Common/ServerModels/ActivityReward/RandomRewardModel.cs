using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class RandomRewardModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int RewardType { get; private set; }
        public int Weight { get; private set; }
        public string Reward { get; private set; }

        public RandomRewardModel(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            RewardType = data.GetInt("RewardType");
            Weight = data.GetInt("Weight");
            Reward = data.GetString("Reward");
        }
    }

    public class ShreklandRandReward : RandomRewardModel
    {
        public int LevelUpRewardId { get; private set; }
        public ShreklandRandReward(Data data) : base(data)
        {
            LevelUpRewardId = data.GetInt("LevelUpRewardId");
        }
    }
}
