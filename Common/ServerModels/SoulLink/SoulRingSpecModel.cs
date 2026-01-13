using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class SpecModel
    {
        public int Id { get; private set; }
        public SoulRingSpecType Type { get; private set; }

        public int Param1;
        public KeyValuePair<float,float> Param2;

        public SpecModel(Data data)
        {
            Id = data.ID;
            Type = (SoulRingSpecType)(data.GetInt("SpecType"));
            
            Param1 = data.GetInt("Param_1");
            Param2 = StringSplit.ParseToFloatPair(data.GetString("Param_2"));
        }
    }

    public class SoulRingSpecModel : SpecModel
    {
        public SoulRingSpecModel(Data data) : base(data)
        {
        }
    }
    
    public class SoulRingElementModel : SpecModel
    {
        public SoulRingElementModel(Data data) : base(data)
        {
        }
    }
    
    public class HeroStepSpecialModel: SpecModel
    {
        public HeroStepSpecialModel(Data data) : base(data)
        {
        }
    }

    public class HiddenWeaponSpecialModel : SpecModel
    {
        public int BattlePower { get; set; }

        public HiddenWeaponSpecialModel(Data data) : base(data)
        {
            BattlePower = data.GetInt("BattlePower");
        }
    }

    public class EquipmentSpecialModel : SpecModel
    {
        public int BattlePower { get; private set; }

        public EquipmentSpecialModel(Data data) : base(data)
        {
            BattlePower = data.GetInt("BattlePower");
        }
    }

    public class SchoolSpecialModel : SpecModel
    {
        public SchoolSpecialModel(Data data) : base(data)
        {
        }
    }
}
