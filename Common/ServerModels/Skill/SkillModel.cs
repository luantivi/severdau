using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;

namespace ServerModels
{
    public class SkillModel
    {
        public int Id
        { get; private set; }

        public SkillType Type
        { get; private set; }

        public int SoulRingPos
        { get; private set; }

        public int Priority
        { get; private set; }

        public bool CastedByOwner
        { get; private set; }

        // 技能持续时间
        public float DuringTime
        { get; private set; }

        // 延迟释放事件，用于技能预警
        public float DelayTime
        { get; private set; }

        // 技能起效时间
        public float EffectTime
        { get; private set; }

        // 技能起效的次数
        public int EffectCount
        { get; private set; }

        // 多段时间配置
        public List<float> MultipleTime = new List<float>();
        public int Energy
        { get; private set; }

        public int InitEnergy
        { get; private set; }

        public int AddEnergy
        { get; private set; }

        public float CastRange
        { get; private set; }

        public float SkillPosRange
        { get; private set; }

        public SkillPositionType PositionType
        { get; private set; }

        public SkillPositionFilterType PositionFilterType
        { get; private set; }

        public List<SkillEffectModel> SkillEffectModelList
        { get; private set; }

        public bool Alarm
        { get; private set; }
        
        public float BattlePower
        { get; private set; }

        public bool IsDomainSkill { get; private set; }

        public SkillModel(Data data)
        {
            Id = data.ID;
            SkillEffectModelList = new List<SkillEffectModel>();
            Type = (SkillType)(data.GetInt("Type"));
            SoulRingPos = data.GetInt("SoulRingPos");
            Priority = data.GetInt("Priority");
            CastedByOwner = data.GetBoolean("CastedByOwner");

            DuringTime = data.GetFloat("DuringTime");
            DelayTime = data.GetFloat("DelayTime");
            EffectTime = data.GetFloat("EffectTime");
            EffectCount = data.GetInt("EffectCount");

            CastRange = data.GetFloat("CastRange");
            SkillPosRange=data.GetFloat("SkillPosRange");
            PositionType = (SkillPositionType)data.GetInt("PositionType");
            PositionFilterType = (SkillPositionFilterType)data.GetInt("PositionFilterType");
            Energy = data.GetInt("Energy");
            InitEnergy = data.GetInt("InitEnergy");
            AddEnergy = data.GetInt("AddEnergy");
            Alarm = data.GetBoolean("Alarm");
            BattlePower = data.GetFloat("BattlePower");
            IsDomainSkill = data.GetBoolean("IsDomainSkill");

            string multipleTimeString = data.GetString("MultipleTime");
            SplitParamString(multipleTimeString, MultipleTime);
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

        public void AddCalcModel(SkillEffectModel skillEffectModel)
        {
            SkillEffectModelList.Add(skillEffectModel);
        }

        public bool IsPassive()
        {
            return (Type == SkillType.Common_Passive_Skill);
        }

        // 是否为普攻
        public bool IsNormalAttack()
        {
            return (Type == SkillType.Normal_Attack_1 || Type == SkillType.Normal_Attack_2|| Type == SkillType.Normal_Attack_3);
        }

        // 是否为技能
        public bool IsSkill()
        {
            return !IsNormalAttack();
        }

        public bool IsNormalSkill()
        {
            if (Type == SkillType.Normal_Skill_1 || Type == SkillType.Normal_Skill_2 ||
                   Type == SkillType.Normal_Skill_3 || Type == SkillType.Normal_Skill_4 || Type == SkillType.Common_Normal_Skill)
            {
                return true;
            }
            return false;
        }

        public bool IsRealBodySkill()
        {
            return Type == SkillType.Body_Attack_1 || Type == SkillType.Body_Attack_2 || Type == SkillType.Body_Attack_3;
        }

        public void SetSkillPositionFilterType(SkillPositionFilterType skillPositionFilterType)
        {
            if (skillPositionFilterType > 0)
            {
                this.PositionFilterType = skillPositionFilterType;
            }
        }
    }
}
