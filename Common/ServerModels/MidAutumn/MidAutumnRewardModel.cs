using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class MidAutumnRandomReward
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int RewardType { get; private set; }
        public int Weight { get; private set; }
        public string Reward { get; private set; }

        public MidAutumnRandomReward(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            RewardType = data.GetInt("RewardType");
            Weight = data.GetInt("Weight");
            Reward = data.GetString("Reward");
        }
    }

    public class MidAutumnScoreReward
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int Score { get; private set; }
        public string Reward { get; private set; }

        public MidAutumnScoreReward(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            Score = data.GetInt("Score");
            Reward = data.GetString("Reward");
        }
    }
}
