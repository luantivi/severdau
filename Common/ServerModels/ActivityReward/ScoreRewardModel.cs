using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ScoreRewardModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int Score { get; private set; }
        public string Reward { get; private set; }

        public ScoreRewardModel(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            Score = data.GetInt("Score");
            Reward = data.GetString("Reward");
        }
    }
}
