
using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;

namespace ServerModels
{
    public class PetInfo
    {
        public ulong PetUid
        { get; private set; }

        public int PetId
        { get; private set; }

        public int Aptitude
        { get; private set; }

        public int Level
        { get; private set; }

        public int BreakLevel
        { get; private set; }

        public bool Summoned
        { get; private set; }

        public float Shape
        { get; private set; }

        public int Satiety
        { get; private set; }

        public int LastFeedTime
        { get; private set; }

        public int SatietyUpdateTime
        { get; private set; }

        public bool SatietyProtectFlag
        { get; private set; }

        /// <summary>
        /// 天赋技能 key: slot, value: skillLevel
        /// </summary>
        private Dictionary<int, int> inbornSkillsLevel = new Dictionary<int, int>();
        public Dictionary<int, int> InbornSkillsLevel
        { get { return inbornSkillsLevel; } }

        /// <summary>
        /// 被动技能 key: slot, value: skillId
        /// </summary>
        private Dictionary<int, int> passiveSkills = new Dictionary<int, int>();
        public Dictionary<int, int> PassiveSkills
        { get { return passiveSkills; } }

        /// <summary>
        /// 某操作解锁的被动技能，用于给前端同步
        /// </summary>
        private List<int> addPassiveSkills = new List<int>();
        public List<int> AddPassiveSkills
        { get { return addPassiveSkills; } }

        private EnhancedNatures nature = new EnhancedNatures();
        public Natures Nature
        { get { return nature; } }

        private Data data = null;

        public PetInfo(ulong petUid, int petId, int aptitude, int level, int breakLevel, int summonState, Dictionary<int, int> inbornSkillsLevel, Dictionary<int, int> passiveSkills, float shape, int satiety, int lastFeedTime, int satietyUpdateTime, bool satietyProtectFlag)
        {
            PetUid = petUid;
            PetId = petId;
            Aptitude = aptitude;
            Level = level;
            BreakLevel = breakLevel;
            Summoned = summonState == 0 ? false : true;
            this.inbornSkillsLevel = inbornSkillsLevel;
            this.passiveSkills = passiveSkills;
            Shape = shape;
            Satiety = satiety;
            LastFeedTime = lastFeedTime;
            SatietyUpdateTime = satietyUpdateTime;
            SatietyProtectFlag = satietyProtectFlag;

            BindData();
        }

        public PetInfo(int petId, int aptitude, int level, int breakLevel, float shape)
        {
            PetId = petId;
            Aptitude = aptitude;
            Level = level;
            BreakLevel = breakLevel;
            Shape = shape;

            BindData();
        }

        public void SetSummoned(bool value)
        {
            Summoned = value;
        }

        private void BindData()
        {
            if (PetId > 0)
            {
                data = DataListManager.inst.GetData("Pet", PetId);
            }
            else
            {
                Logger.Log.Warn($"have no this pet model id");
            }
        }

        public Data GetData()
        {
            return data;
        }

        public void LevelUp(int upLevel)
        {
            Level += upLevel;
        }

        public void BreakLevelUp()
        {
            BreakLevel++;
        }

        public void SkillLevelUp(int slot, int addLevel)
        {
            if (!inbornSkillsLevel.ContainsKey(slot))
            {
                inbornSkillsLevel.Add(slot, addLevel);
            }
            else
            {
                inbornSkillsLevel[slot] += addLevel;
            }
        }

        public void SetLevel(int level)
        {
            Level = level;
        }

        public void SetPasiveSkill(int slot, int skillId)
        {
            passiveSkills[slot] = skillId;
        }

        public void AddPassiveSkill(int skillId)
        {
            if (!addPassiveSkills.Contains(skillId))
            {
                addPassiveSkills.Add(skillId);
            }         
        }

        public void AddPassiveSkillsClear()
        {
            if (AddPassiveSkills.Count > 0)
            {
                addPassiveSkills.Clear();
            }
        }

        public void SetAptitude(int aptitude)
        {
            Aptitude = aptitude;
        }

        public void SetSatiety(int satiety)
        {
            Satiety = satiety;
        }

        public void SetShape(float shape)
        {
            Shape = shape;
        }

        public void SetLastFeedTime(int lastFeedTime)
        {
            LastFeedTime = lastFeedTime;
        }

        public void SetSatietyUpdateTime(int updateTime)
        {
            SatietyUpdateTime = updateTime;
        }

        public void SetSatietyProtectFlag(bool satietyProtectFlag)
        {
            SatietyProtectFlag = satietyProtectFlag;
        }

        public int GetSkillLevel()
        {
            int skillLevel = 1;
            foreach (var kv in InbornSkillsLevel)
            {
                if (kv.Value > skillLevel)
                {
                    skillLevel = kv.Value;
                }
            }
            return skillLevel;
        }

        public int GetInbornSkillLevel(int skillId)
        {
            List<int> skills = data.GetIntList("Skills", "|");
            int index = skills.IndexOf(skillId);
            int skillLevel;
            InbornSkillsLevel.TryGetValue(index+1, out skillLevel);
            return skillLevel;
        }
        
        public int GetBattlePower()
        {
            return nature.GetBattlePower();
        }

        public void UpdateBattlePower(int power)
        {
            nature.SetBattlePower(power);
        }

        public void SetNatureBaseValue(NatureType type, Int64 value)
        {
            nature.SetNatureBaseValue(type, value);
        }

        public void AddNatureBaseValue(NatureType type, Int64 value)
        {
            nature.AddNatureBaseValue(type, value);
            //SetNatureValue(type, GetNatureValue(type) + deltaValue);
        }

        public void AddNatureAddedValue(NatureType type, Int64 value)
        {
            nature.AddNatureAddedValue(type, value);
        }

        public void AddNatureRatio(NatureType type, int ratio)
        {
            nature.AddNatureRatio(type, ratio);
        }

        public Int64 GetNatureValue(NatureType type)
        {
            return nature.GetNatureValue(type);
        }

        public Int64 GetNatureBaseValue(NatureType type)
        {
            return nature.GetNatureBaseValue(type);
        }

        public void InitHp()
        {
            SetNatureBaseValue(NatureType.PRO_HP, GetNatureValue(NatureType.PRO_MAX_HP));
        }

        public void InitBasicNature(Dictionary<NatureType, Int64> natureList)
        {
            foreach (var nature in natureList)
            {
                AddNatureBaseValue(nature.Key, nature.Value);
            }          
        }

        public void InitSpeed(int runInBattle, int runOutBattle)
        {
            // 速度相关
            AddNatureBaseValue(NatureType.PRO_RUN_IN_BATTLE, runInBattle);
            AddNatureBaseValue(NatureType.PRO_RUN_OUT_BATTLE, runOutBattle);
            // 默认速度设置为非战斗下跑到速度
            AddNatureBaseValue(NatureType.PRO_SPD, runOutBattle);
        }

        public void LevelUpUpdateNature(Dictionary<NatureType, Int64> newNatures, Dictionary<NatureType, Int64> oldNatures)
        {
            foreach (var newValue in newNatures)
            {
                Int64 oldValue;
                if (oldNatures.TryGetValue(newValue.Key, out oldValue))
                {
                    AddNatureBaseValue(newValue.Key, newValue.Value - oldValue);
                }
                else
                {
                    SetNatureBaseValue(newValue.Key, newValue.Value);
                }
            }
        }

        public PetInfo Clone()
        {
            PetInfo info = new PetInfo(PetUid, PetId, Aptitude, Level, BreakLevel, Summoned? 1: 0, InbornSkillsLevel, PassiveSkills, Shape, Satiety, LastFeedTime, SatietyUpdateTime, SatietyProtectFlag);
            foreach (var item in Nature.GetNatureList())
            {
                info.nature.SetNewNature(item.Key, item.Value.BaseValue, item.Value.AddedValue, item.Value.Ratio);
            }
            return info;
        }
    }
}
