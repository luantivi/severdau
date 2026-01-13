using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{   
    public class BasicNatureFactorModel
    {
        public int Id { get; private set; }
        public NatureType NatureType { get; private set; }
        public float B { get; private set; }     
        public float A { get; private set; }
        public int T { get; private set; }
        public float K { get; private set; }

        public BasicNatureFactorModel(Data data)
        {
            Id = data.ID;
            NatureType = (NatureType)Enum.Parse(typeof(NatureType), data.GetString("NatureType"));
            B = data.GetFloat("B");               
            A = data.GetFloat("a");
            T = data.GetInt("T");
            K = data.GetFloat("K");
        }
    }

    public class CommonNatureParamModel
    {
        public int LMax { get; private set; }
        public float Pf { get; private set; }
        public int FMax { get; private set; }
        public float B { get; private set; }
        public int CMax { get; private set; }

        public CommonNatureParamModel(Data data)
        {
            LMax = data.GetInt("Lmax");
            Pf = data.GetFloat("Pf");
            FMax = data.GetInt("Fmax");
            B = data.GetFloat("b");
            CMax = data.GetInt("Cmax");
        }
    }

    public class NatureDataModel
    {
        public int Id { get; private set; }

        public Dictionary<NatureType, float> NatureList = new Dictionary<NatureType, float>();
        //public int PRO_MAX_HP { get; private set; }
        //public int PRO_ATK { get; private set; }
        //public int PRO_DEF { get; private set; }
        //public int PRO_HIT { get; private set; }
        //public int PRO_FLEE { get; private set; }
        //public int PRO_CRI { get; private set; }
        //public int PRO_RES { get; private set; }
        //public int PRO_IMP { get; private set; }
        //public int PRO_ARM { get; private set; }
        //public int PRO_POW { get; private set; }
        //public int PRO_CON { get; private set; }
        //public int PRO_EXP { get; private set; }
        //public int PRO_AGI { get; private set; }


        public NatureDataModel(Data data)
        {
            Id = data.ID;
            foreach (NatureType item in Enum.GetValues(typeof(NatureType)))
            {
                Property property = data.Get(item.ToString());
                if (property != null)
                {
                    NatureList[item] = property.GetFloat();
                }
            }
            //PRO_MAX_HP = data.GetInt("PRO_MAX_HP");
            //PRO_ATK = data.GetInt("PRO_ATK");`
            //PRO_DEF = data.GetInt("PRO_DEF");
            //PRO_HIT = data.GetInt("PRO_HIT");
            //PRO_FLEE = data.GetInt("PRO_FLEE");
            //PRO_CRI = data.GetInt("PRO_CRI");
            //PRO_RES = data.GetInt("PRO_RES");
            //PRO_IMP = data.GetInt("PRO_IMP");
            //PRO_ARM = data.GetInt("PRO_ARM");
            //PRO_POW = data.GetInt("PRO_POW");
            //PRO_CON = data.GetInt("PRO_CON");
            //PRO_EXP = data.GetInt("PRO_EXP");
            //PRO_AGI = data.GetInt("PRO_AGI");
        }

        //public NatureDataModel(BasicFloatNatureModel heroBasicNatureModel, BasicNatureIncrModel tempNatureIncrModel, int extraValue)
        //{
        //    Id = heroBasicNatureModel.Id;
        //    PRO_MAX_HP = (int)(heroBasicNatureModel.PRO_MAX_HP * (tempNatureIncrModel.PRO_MAX_HP + extraValue));
        //    PRO_ATK = (int)(heroBasicNatureModel.PRO_ATK * (tempNatureIncrModel.PRO_ATK + extraValue));
        //    PRO_DEF = (int)(heroBasicNatureModel.PRO_DEF * (tempNatureIncrModel.PRO_DEF + extraValue));
        //    PRO_HIT = (int)(heroBasicNatureModel.PRO_HIT * (tempNatureIncrModel.PRO_HIT + extraValue));
        //    PRO_FLEE = (int)(heroBasicNatureModel.PRO_FLEE * (tempNatureIncrModel.PRO_FLEE + extraValue));
        //    PRO_CRI = (int)(heroBasicNatureModel.PRO_CRI * (tempNatureIncrModel.PRO_CRI + extraValue));
        //    PRO_RES = (int)(heroBasicNatureModel.PRO_RES * (tempNatureIncrModel.PRO_RES + extraValue));
        //    PRO_IMP = (int)(heroBasicNatureModel.PRO_IMP * (tempNatureIncrModel.PRO_IMP + extraValue));
        //    PRO_ARM = (int)(heroBasicNatureModel.PRO_ARM * (tempNatureIncrModel.PRO_ARM + extraValue));
        //    PRO_POW = (int)(heroBasicNatureModel.PRO_POW * (tempNatureIncrModel.PRO_POW + extraValue));
        //    PRO_CON = (int)(heroBasicNatureModel.PRO_CON * (tempNatureIncrModel.PRO_CON + extraValue));
        //    PRO_EXP = (int)(heroBasicNatureModel.PRO_EXP * (tempNatureIncrModel.PRO_EXP + extraValue));
        //    PRO_AGI = (int)(heroBasicNatureModel.PRO_AGI * (tempNatureIncrModel.PRO_AGI + extraValue));
        //}


        //public Dictionary<NatureType, int> ToDictionary()
        //{
        //    return new Dictionary<NatureType, int>()
        //    {
        //        { NatureType.PRO_MAX_HP, PRO_MAX_HP},
        //        { NatureType.PRO_ATK, PRO_ATK},
        //        { NatureType.PRO_DEF, PRO_DEF},
        //        { NatureType.PRO_HIT, PRO_HIT},
        //        { NatureType.PRO_FLEE, PRO_FLEE},
        //        { NatureType.PRO_CRI, PRO_CRI},
        //        { NatureType.PRO_RES, PRO_RES},
        //        { NatureType.PRO_IMP, PRO_IMP},
        //        { NatureType.PRO_ARM, PRO_ARM},
        //        { NatureType.PRO_POW, PRO_POW},
        //        { NatureType.PRO_CON, PRO_CON},
        //        { NatureType.PRO_EXP, PRO_EXP},
        //        { NatureType.PRO_AGI, PRO_AGI}
        //    };
        //}
    }

    //public class BasicFloatNatureModel
    //{
    //    public int Id { get; private set; }

    //    public Dictionary<NatureType, float> NatureList = new Dictionary<NatureType, float>();
    //    public float PRO_MAX_HP { get; private set; }
    //    public float PRO_ATK { get; private set; }
    //    public float PRO_DEF { get; private set; }
    //    public float PRO_HIT { get; private set; }
    //    public float PRO_FLEE { get; private set; }
    //    public float PRO_CRI { get; private set; }
    //    public float PRO_RES { get; private set; }
    //    public float PRO_IMP { get; private set; }
    //    public float PRO_ARM { get; private set; }
    //    public float PRO_POW { get; private set; }
    //    public float PRO_CON { get; private set; }
    //    public float PRO_EXP { get; private set; }
    //    public float PRO_AGI { get; private set; }


    //    public BasicFloatNatureModel(Data data)
    //    {
    //        Id = data.ID;
    //        foreach (NatureType item in Enum.GetValues(typeof(NatureType)))
    //        {
    //            Property property = data.Get(item.ToString());
    //            if (property != null)
    //            {
    //                NatureList[item] = property.GetInt();
    //            }
    //        }

    //        Id = data.ID;
    //        PRO_MAX_HP = data.GetFloat("PRO_MAX_HP");
    //        PRO_ATK = data.GetFloat("PRO_ATK");
    //        PRO_DEF = data.GetFloat("PRO_DEF");
    //        PRO_HIT = data.GetFloat("PRO_HIT");
    //        PRO_FLEE = data.GetFloat("PRO_FLEE");
    //        PRO_CRI = data.GetFloat("PRO_CRI");
    //        PRO_RES = data.GetFloat("PRO_RES");
    //        PRO_IMP = data.GetFloat("PRO_IMP");
    //        PRO_ARM = data.GetFloat("PRO_ARM");
    //        PRO_POW = data.GetFloat("PRO_POW");
    //        PRO_CON = data.GetFloat("PRO_CON");
    //        PRO_EXP = data.GetFloat("PRO_EXP");
    //        PRO_AGI = data.GetFloat("PRO_AGI");
    //    }

    //    public Dictionary<NatureType, float> ToDictionary()
    //    {
    //        return new Dictionary<NatureType, float>()
    //        {
    //            { NatureType.PRO_MAX_HP, PRO_MAX_HP},
    //            { NatureType.PRO_ATK, PRO_ATK},
    //            { NatureType.PRO_DEF, PRO_DEF},
    //            { NatureType.PRO_HIT, PRO_HIT},
    //            { NatureType.PRO_FLEE, PRO_FLEE},
    //            { NatureType.PRO_CRI, PRO_CRI},
    //            { NatureType.PRO_RES, PRO_RES},
    //            { NatureType.PRO_IMP, PRO_IMP},
    //            { NatureType.PRO_ARM, PRO_ARM},
    //            { NatureType.PRO_POW, PRO_POW},
    //            { NatureType.PRO_CON, PRO_CON},
    //            { NatureType.PRO_EXP, PRO_EXP},
    //            { NatureType.PRO_AGI, PRO_AGI}
    //        };
    //    }
    //}

    //public class BasicNatureIncrModel
    //{
    //    public int Id { get; private set; }
    //    public float PRO_MAX_HP { get; private set; }
    //    public float PRO_ATK { get; private set; }
    //    public float PRO_DEF { get; private set; }
    //    public float PRO_HIT { get; private set; }
    //    public float PRO_FLEE { get; private set; }
    //    public float PRO_CRI { get; private set; }
    //    public float PRO_RES { get; private set; }
    //    public float PRO_IMP { get; private set; }
    //    public float PRO_ARM { get; private set; }
    //    public float PRO_POW { get; private set; }
    //    public float PRO_CON { get; private set; }
    //    public float PRO_EXP { get; private set; }
    //    public float PRO_AGI { get; private set; }


    //    public BasicNatureIncrModel(Data data)
    //    {
    //        Id = data.ID;
    //        PRO_MAX_HP = data.GetFloat("PRO_MAX_HP");
    //        PRO_ATK = data.GetFloat("PRO_ATK");
    //        PRO_DEF = data.GetFloat("PRO_DEF");
    //        PRO_HIT = data.GetFloat("PRO_HIT");
    //        PRO_FLEE = data.GetFloat("PRO_FLEE");
    //        PRO_CRI = data.GetFloat("PRO_CRI");
    //        PRO_RES = data.GetFloat("PRO_RES");
    //        PRO_IMP = data.GetFloat("PRO_IMP");
    //        PRO_ARM = data.GetFloat("PRO_ARM");
    //        PRO_POW = data.GetFloat("PRO_POW");
    //        PRO_CON = data.GetFloat("PRO_CON");
    //        PRO_EXP = data.GetFloat("PRO_EXP");
    //        PRO_AGI = data.GetFloat("PRO_AGI");
    //    }
    //}

    public class GroValFactorModel
    {
        public int Id { get; private set; }
        public int StepsC { get; private set; }
        public int StepsS { get; private set; }
        public float AwakenC { get; private set; }
        public float PlayerAwakenC { get; private set; }

        public GroValFactorModel(Data data)
        {
            Id = data.ID;
            StepsC = data.GetInt("StepsC");
            StepsS = data.GetInt("StepsS");
            AwakenC = data.GetFloat("AwakenC");
            PlayerAwakenC = data.GetFloat("PlayerAwakenC");
        }
    }
}
