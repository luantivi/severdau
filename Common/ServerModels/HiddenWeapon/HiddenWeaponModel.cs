using System.Collections.Generic;
using CommonUtility;
using DataProperty;

namespace ServerModels
{
    public class HiddenWeaponModel
    {
        public int Id { get; }
        public int Quality { get; }
        public int Score { get; }
        public int Part { get; }
        public int StarCostItem { get; }
        public int UpgradePool { get; }

        public Data Data { get; }

        public List<int> SpecList = new List<int>();

        public Dictionary<NatureType, long> BaseNatureDic = new Dictionary<NatureType, long>();

        public HiddenWeaponModel(Data data)
        {
            Data = data;
            Id = data.ID;
            Score = data.GetInt("Score");
            Quality = data.GetInt("Color");
            Part = data.GetInt("Part");
            StarCostItem = data.GetInt("StarCostItem");
            UpgradePool = data.GetInt("UpgradePool");

            BaseNatureDic[NatureType.PRO_POW] = data.GetInt("PRO_POW");
            BaseNatureDic[NatureType.PRO_EXP] = data.GetInt("PRO_EXP");
            BaseNatureDic[NatureType.PRO_CON] = data.GetInt("PRO_CON");
            BaseNatureDic[NatureType.PRO_AGI] = data.GetInt("PRO_AGI");

            SpecList = data.GetIntList("SpecList", "|");
        }
    }
}
