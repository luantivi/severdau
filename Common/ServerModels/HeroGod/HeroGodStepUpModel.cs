using System.Collections.Generic;
using CommonUtility;
using DataProperty;

namespace ServerModels
{
    public class HeroGodStepUpModel
    {
        public int HeroId { get; }
        public int ShipId { get; }
        public int GodLimit { get; }
        public int StepsLimit { get; }

        public Dictionary<int, int> ShipCost { get; }
        public Dictionary<int, int> ItemCost { get; }

        public HeroGodStepUpModel(Data data)
        {
            HeroId = data.ID;
            ShipId = data.GetInt("ShipId");
            GodLimit = data.GetInt("GodLimit");
            StepsLimit = data.GetInt("StepsLimit");
            ShipCost = data.GetString("ShipCost").GetKVPairs();
            ItemCost = data.GetString("ItemCost").GetKVPairs();
        }
    }
}