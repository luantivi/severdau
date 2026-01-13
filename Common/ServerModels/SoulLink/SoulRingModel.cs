using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;

namespace ServerModels
{
    public class SoulRingModel
    {
        public int Id { get; set; }
        public int Position { get; set; }
        public int MaxYear { get; set; }
        public int SPAttrType { get; set; }
        public int IniLevel { get; set; }
        public List<NatureType> MainAttrTypes {get;set;}
        public Dictionary<NatureType, long> UltAttrValue {get;set; }
        public List<int> Element { get; set; }
        public int[] AdditionalNature { get; set; }
        public Data Data { get; set; }
    }

    public class SoulRingEnhanceModel
    {
        public int Level { get; set; }
        public int DustCost { get; set; }
        public int GoldCost { get; set; }
    }

    public class SoulRingBreakModel
    {
        public int Level { get; set; }
        public int BreathCost { get; set; }
        public int GoldCost { get; set; }
        //public int BreathTotalCost { get; set; }
        //public int GoldTotalCost { get; set; }
    }

    public class SoulRingSlotUnlockModel
    {
        public int Slot { get; set; }
        public int Level { get; set; }
        public int AwakeLevel { get; set; }
    }

    public class SoulRingAdditionalNatrueModel
    {
        public int Id { get; private set; }
        public int NatureType { get; private set; }
        public int Ratio { get; private set; }
        public int BattlePower { get; private set; }

        public SoulRingAdditionalNatrueModel(Data data)
        {
            Id = data.ID;
            NatureType = data.GetInt("NatureType");
            Ratio = data.GetInt("Ratio");
            BattlePower = data.GetInt("BattlePower");
        }
    }
}
