using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using Logger;

namespace ServerModels
{
    public class MonsterModel
    {
        public int Id
        { get; private set; }

        public int Level
        { get; private set; }

        public float Radius
        { get; private set; }

        public float SearchRange
        { get; private set; }

        public float FollowRange
        { get; private set; }


        public float HateRange 
        { get; private set; }

        public float HateRatio
        { get; private set; }

        public float HateRefreshTime
        { get; private set; }

        public float ForgiveTime
        { get; private set; }

        //public int ProSpd
        //{ get; private set; }

        public float BornTime
        { get; private set; }

        public int ModelSizeType
        { get; private set; }


        public Dictionary<NatureType, long> NatureList = new Dictionary<NatureType, long>();


        //public int ProMaxHp
        //{ get; private set; }

        //public int ProAtk
        //{ get; private set; }

        //public int ProDef
        //{ get; private set; }

        //public int ProHit
        //{ get; private set; }

        //public int ProFlee
        //{ get; private set; }

        //public int ProCri
        //{ get; private set; }

        //public int ProRes
        //{ get; private set; }

        //public int ProImp
        //{ get; private set; }

        //public int ProArm
        //{ get; private set; }

        //public int ProMulCri
        //{ get; private set; }

        // skillId:skillLevel
        public List<string> SkillList
        { get; private set; }

        public List<int> TriggerList
        { get; private set; }

        public float DeadDelay
        { get; private set; }

        public int IsBoss
        { get; private set; }

        public MonsterModel(Data data)
        {
            Id = data.ID;
            Level = data.GetInt("Level");
            Radius = data.GetFloat("Radius");
            SearchRange = (int)data.GetFloat("SearchRange");
            FollowRange = data.GetInt("FollowRange");
            HateRange = data.GetFloat("HateRange");
            HateRatio = data.GetFloat("HateRatio");
            HateRefreshTime = data.GetFloat("HateRefreshTime");
            ForgiveTime = data.GetFloat("ForgiveTime");
            BornTime = data.GetFloat("BornTime");
            DeadDelay = data.GetFloat("DeadDelay");
            ModelSizeType = data.GetInt("ModelSizeType");
            IsBoss = data.GetInt("IsBoss");

            foreach (NatureType item in Enum.GetValues(typeof(NatureType)))
            {
                Property property = data.Get(item.ToString());
                if (property != null)
                {
                    try
                    {
                        NatureList[item] = property.GetLong();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(($"model id {Id} item {item.ToString()} data {property.GetString()}"));
                    }
                }
            }

            //ProMaxHp = data.GetInt("PRO_MAX_HP");
            //ProAtk = data.GetInt("PRO_ATK");
            //ProDef = data.GetInt("PRO_DEF");
            //ProHit = data.GetInt("PRO_HIT");
            //ProFlee = data.GetInt("PRO_FLEE");
            //ProCri = data.GetInt("PRO_CRI");
            //ProRes = data.GetInt("PRO_RES");
            //ProImp = data.GetInt("PRO_IMP");
            //ProArm = data.GetInt("PRO_ARM");
            //ProMulCri = data.GetInt("PRO_MUL_CRI");
            //ProSpd = data.GetInt("PRO_SPD");

            TriggerList = new List<int>();
            string[] triggers = data.GetString("Triggers").Split('|');
            foreach (var item in triggers)
            {
                if(!string.IsNullOrEmpty(item))
                {
                    TriggerList.Add(int.Parse(item));
                }
            }


            SkillList = new List<string>();
            string[] skills = data.GetString("Skills").Split('|');
            foreach(var item in skills)
            {
                SkillList.Add(item);
            }
        }

        public long GetNature(NatureType type)
        {
            long value;
            NatureList.TryGetValue(type, out value);
            return value;
        }
    }
}
