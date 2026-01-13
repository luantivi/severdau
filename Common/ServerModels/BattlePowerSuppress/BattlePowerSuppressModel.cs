using CommonUtility;
using DataProperty;
using System.Collections.Generic;

namespace ServerModels
{
    public class BattlePowerSuppressModel
    {
        public int Id { get; }

        public int DisparityRatio { get; }

        public Dictionary<NatureType, int> IncreaseRatio { get; }

        public BattlePowerSuppressModel(Data data)
        {
            Id = data.ID;

            DisparityRatio = data.GetInt("DisparityRatio");

            IncreaseRatio = new Dictionary<NatureType, int>();
            IncreaseRatio.Add(NatureType.PRO_HIT, data.GetInt("PRO_HIT"));
            IncreaseRatio.Add(NatureType.PRO_FLEE, data.GetInt("PRO_FLEE"));
            IncreaseRatio.Add(NatureType.PRO_CRI, data.GetInt("PRO_CRI"));
            IncreaseRatio.Add(NatureType.PRO_RES, data.GetInt("PRO_RES"));
        }
    }
}
