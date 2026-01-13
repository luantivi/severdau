using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System.Collections.Generic;

namespace ServerModels
{
    public class SoulBoneSpecModel
    {
        public int Id
        { get; private set; }
        public SoulBoneSpecType Type
        { get; private set; }

        public int MainType { get; private set; }
        public int SubType { get; private set; }
        public int Param1 { get; private set; }

        public KeyValuePair<float, float> Param2;

        public float growth;

        public int BattlePower { get; private set; }
        public int Weight { get; private set; }

        public SoulBoneSpecModel(Data data)
        {
            Id = data.ID;
            MainType = data.GetInt("MainType");
            SubType = data.GetInt("SubType");
            Type = (SoulBoneSpecType)(data.GetInt("SpecType"));
            Param1 = data.GetInt("Param_1");
            Param2 = StringSplit.ParseToFloatPair(data.GetString("Param_2"));
            BattlePower = data.GetInt("BattlePower");
            Weight = data.GetInt("Weight");
        }

        public SoulBoneSpecModel()
        {

        }

        public SoulBoneSpecModel Clone()
        {
            SoulBoneSpecModel temp = new SoulBoneSpecModel();
            temp.Id = Id;
            temp.Type = this.Type;
            temp.Param1 = this.Param1;
            temp.Param2 = this.Param2;

            return temp;
        }
    }
}
