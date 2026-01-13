using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CampBattleBoxReward
    {
        public int Id { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
        public string Rewards { get; set; }

        public CampBattleBoxReward(Data data)
        {
            Id = data.ID;
            Min = data.GetInt("Min");
            Max = data.GetInt("Max");
            Rewards = data.GetString("Rewards");
        }
    }
}
