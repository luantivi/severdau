using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ShovelRewardModel
    {
        public int Id { get; private set; }
        public int Quality { get; private set; }
        public int Weight { get; private set; }
        public string Rewards { get; private set; }

        public ShovelRewardModel(Data data)
        {
            Id = data.ID;
            Quality = data.GetInt("Quality");
            Weight = data.GetInt("Weight");
            Rewards = data.GetString("Rewards");
        }
    }

    public class TreasureCheckPointReward
    {
        public int Id { get; private set; }
        public int Quality { get; private set; }
        public string BasicRewards { get; private set; }
        
        public TreasureCheckPointReward(Data data)
        {
            Id = data.ID;
            Quality = data.GetInt("Quality");
            BasicRewards = data.GetString("StartRewards");
        }
    }
}
