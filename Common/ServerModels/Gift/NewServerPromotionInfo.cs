using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class NewServerPromotionInfo
    {
        public int Period { get; set; }
        public string Ids { get; set; }
        public string GetStates { get; set; }
    }

    public class NewServerPromotionModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int Days { get; private set; }
        public string Rewards { get; private set; }
        public string FinalRewards { get; private set; }

        public NewServerPromotionModel(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            Days = data.GetInt("Days");
            Rewards = data.GetString("Rewards");
            FinalRewards = data.GetString("FinalRewards");
        }
    }
}
