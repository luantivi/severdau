using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class AccumulateRechargeModel
    {
        public int Id { get; private set; }
        public float AccumulatePrice { get; private set; }
        public string Rewards { get; private set; }

        public AccumulateRechargeModel(Data data)
        {
            Id = data.ID;
            AccumulatePrice = data.GetFloat("Accumulated");
            Rewards = data.GetString("Reward");
        }
    }

    public class AccumulateRechargeReward
    {
        public int Id { get; private set; }
        public float AccumulatePrice { get; private set; }
        public string Rewards { get; private set; }

        public AccumulateRechargeReward(Data data)
        {
            Id = data.ID;
            AccumulatePrice = data.GetFloat("AccumulatePrice");
            Rewards = data.GetString("Reward");
        }
    }
}
