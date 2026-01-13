using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class HeroDaysRewardsInfo
    {
        public int Period { get; set; }
        public string Rewards { get; set; }
        public DateTime HeroGetTime { get; set; }
    }

    public class HeroDaysRewardsModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int Day { get; private set; }
        public string Reward { get; private set; }

        public HeroDaysRewardsModel(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            Day = data.GetInt("Day");
            Reward = data.GetString("Reward");
        }
    }
}
