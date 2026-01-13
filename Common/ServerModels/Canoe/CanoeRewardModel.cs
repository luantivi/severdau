using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CanoeMathchReward
    {
        public int Id { get; private set; }       
        public string Reward { get; private set; }
        public int AvailableDistance { get; private set; }

        public CanoeMathchReward(Data data)
        {
            Id = data.ID;
            Reward = data.GetString("Reward");
            AvailableDistance = data.GetInt("AvailableDistance");
        }
    }

    public class CanoeOnceDistanceReward
    {
        public int Id { get; set; }
        public int RacingType { get; set; }
        public string Reward { get; set; }
        public int AvailableDistance { get; set; }

        public CanoeOnceDistanceReward(Data data)
        {
            Id = data.ID;
            RacingType = data.GetInt("RacingType");
            Reward = data.GetString("Reward");
            AvailableDistance = data.GetInt("AvailableDistance");
        }
    }
}
