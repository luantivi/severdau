using System.Collections.Generic;
using CommonUtility;
using DataProperty;

namespace ServerModels
{
    public class HiddenWeaponUpgradeModel
    {
        public int Id { get; }
        public int Pool { get; }
        public int Level { get; }
        public int CostGold { get; }
        public int ReturnGold { get; }
        public bool IsNeedStar { get; }
        public Data Data { get; }

        public Dictionary<NatureType, long> UpgradeAddNature = new Dictionary<NatureType, long>();

        public HiddenWeaponUpgradeModel(Data data)
        {
            Data = data;
            Id = data.ID;

            Pool = data.GetInt("Pool");
            Level = data.GetInt("Level");
            CostGold = data.GetInt("CostGold");
            IsNeedStar = data.GetBoolean("NeedStar");
            ReturnGold = data.GetInt("ReturnGold");

            UpgradeAddNature[NatureType.PRO_POW] = data.GetInt("PRO_POW");
            UpgradeAddNature[NatureType.PRO_EXP] = data.GetInt("PRO_EXP");
            UpgradeAddNature[NatureType.PRO_CON] = data.GetInt("PRO_CON");
            UpgradeAddNature[NatureType.PRO_AGI] = data.GetInt("PRO_AGI");
        }
    }
}
