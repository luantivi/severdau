using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class SkillEffectModel
    {
        public int Id
        { get; private set; }

        public string Name
        { get; private set; }

        public StartType StartType
        { get; private set; }

        public SplashType SplashType
        { get; private set; }

        public TargetType TargetType
        { get; private set; }

        public TargetFilterType TargetFilterType
        { get; private set; }

        public bool ContainTarget
        { get; private set; }

        public bool Alive
        { get; private set; }

        public float Range
        { get; private set; }

        public float SplashRange
        { get; private set; }

        public float Width
        { get; private set; }

        public int Pan
        { get; private set; }

        public float HalfPanTangent
        { get; private set; }

        public int TargetMaxCount
        { get; private set; }

        public string FixedPos
        { get; private set; }

        public KeyValuePair<float, float> AfterProbability
        { get; private set; }

        public SkillAfterEventType AfterEventType
        { get; private set; }

        public int AfterEventParam
        { get; private set; }
        public List<int> AfterEventParamList
        { get; private set; }

        public int AfterEventParam_2
        { get; private set; }

        public bool DoDamage
        { get; private set; }
        
        public bool MustHit
        { get; private set; }

        public float K
        { get; private set; }
        public float B
        { get; private set; }
        public float T
        { get; private set; }
        public float C
        { get; private set; }

        public List<float> MultipleT = new List<float>();

        public SkillEffectModel(Data data)
        {
            Id = data.ID;
            Name = data.Name;
            TargetType = (TargetType)(data.GetInt("TargetType"));
            TargetFilterType = (TargetFilterType)(data.GetInt("TargetFilterType"));
            StartType = (StartType)(data.GetInt("StartType"));
            SplashType = (SplashType)(data.GetInt("SplashType"));

            ContainTarget = data.GetBoolean("ContainTarget");
            Alive = data.GetBoolean("Alive");
            Range = data.GetFloat("Range");
            SplashRange = data.GetFloat("SplashRange");
            Width = data.GetFloat("Width");
            Pan = data.GetInt("Pan");
            if (Pan > 0)
            {
                if(Pan % 180 == 0)
                {
                    HalfPanTangent = float.MaxValue;
                }
                else
                {
                    HalfPanTangent = (float)Math.Tan(Pan * 0.5 / 180 * Math.PI);
                }
            }
            TargetMaxCount = data.GetInt("TargetMaxCount");
            FixedPos = data.GetString("FixedPos");
            DoDamage = data.GetBoolean("DoDamage");
            MustHit = data.GetBoolean("MustHit");
            K = data.GetFloat("K");
            B = data.GetFloat("B");
            T = data.GetFloat("T");
            C = data.GetFloat("C");
            AfterProbability = StringSplit.ParseToFloatPair(data.GetString("AfterProbability"));
            AfterEventType = (SkillAfterEventType)(data.GetInt("AfterEventType"));
            AfterEventParam = data.GetInt("AfterEventParam"); ;
            AfterEventParam_2 = data.GetInt("AfterEventParam_2");

            string paramStr = data.GetString("AfterEventParam");
            if (!string.IsNullOrEmpty(paramStr))
            {
                AfterEventParamList = data.GetString("AfterEventParam").Split('|').ToList().ConvertAll(x => int.Parse(x));
            }

            string multipleTString = data.GetString("MultipleT");
            SplitParamString(multipleTString, MultipleT);
        }

        private void SplitParamString(string paramString, List<float> list)
        {
            if (!string.IsNullOrEmpty(paramString))
            {
                string[] arryString = StringSplit.GetArray("|", paramString);
                for (int i = 0; i < arryString.Length; i++)
                {
                    list.Add(float.Parse(arryString[i]));
                }
            }
        }

        public  SkillEffectModel(SkillEffectModel model)
        {
            Id = model.Id;
            Name = model.Name;
            StartType = model.StartType;
            SplashType = model.SplashType;
            TargetType = model.TargetType;
            TargetFilterType = model.TargetFilterType;

            ContainTarget = model.ContainTarget;
            Alive = model.Alive;
            Range = model.Range;
            SplashRange = model.SplashRange;
            Width = model.Width;
            Pan = model.Pan;
            HalfPanTangent = model.HalfPanTangent;
            TargetMaxCount = model.TargetMaxCount;
            DoDamage = model.DoDamage;
            AfterProbability = model.AfterProbability;
            AfterEventType = model.AfterEventType;
            AfterEventParam = model.AfterEventParam;
        }
    }
}
