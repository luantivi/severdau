using CommonUtility;
using DataProperty;
using EnumerateUtility;
using Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class HeroInfo
    {
        public int Id { get; set; }

        public int Level { get; set; }

        public int SoulSkillLevel { get; set; }    
        public int Exp { get; set; }
        public int EquipIndex { get; set; }
        public WuhunState State { get; set; }
        public int TitleLevel { get; set; }
        /// <summary>
        /// 觉醒等级
        /// </summary>
        public int AwakenLevel { get; set; }

        /// <summary>
        /// 武魂共鳴位置
        /// </summary>
        public int ResonanceIndex { get; set; }

        /// <summary>
        /// 进阶等级
        /// </summary>
        public int StepsLevel { get; set; }
        public bool IsGod { get; set; }

        public int DefensiveQueueNum { get; set; }
        public int DefensivePositionNum { get; set; }

        public int CrossQueueNum { get; set; }
        public int CrossPositionNum { get; set; }
        public int GodType { get; set; }

        public int ThemeBossQueueNum { get; set; }
        public int ThemeBossPositionNum { get; set; }

        public int CrossBossQueueNum { get; set; }
        public int CrossBossPositionNum { get; set; }

        public int CarnivalBossQueueNum { get; set; }
        public int CarnivalBossPositionNum { get; set; }
        public int HiddenWeaponId { get; set; }

        public int CrossChallengeQueueNum { get; set; }
        public int CrossChallengePositionNum { get; set; }

        public TalentManager TalentMng { get; set; }

        private EnhancedNatures nature = new EnhancedNatures();
        public Natures Nature
        { get { return nature; } }

        public Natures NatureClone
        { get { return nature.Clone(); } }

        private Data data = null;

        public void BindData()
        {
            if (Id > 0)
            {
                data = DataListManager.inst.GetData("HeroCard", Id);
            }
        }

        public Data GetData()
        {
            return data;
        }

        public void InitTalentManager(int totalTalent, int strength, int physical, int agility, int outburst)
        {
            TalentMng = new TalentManager(totalTalent, strength, physical, agility, outburst);
        }

        public bool IsPlayer()
        {
            //if (EquipIndex == 1)
            //{
            //    return true;
            //}
            //else
            {
                return false;
            }
        }

        public bool IsRobotHero;

        public RobotHeroInfo RobotInfo = new RobotHeroInfo();

        public int GetBattlePower()
        {
            return nature.GetBattlePower();
        }

        public void UpdateBattlePower(int power)
        {
            nature.SetBattlePower(power);
        }

        public void SetAwakenLevel(HeroAwakenModel awaken)
        {
            AwakenLevel = 0;

            if (CheckAddAwakenLevel(awaken.InitLevel))
            {
                //等级大于初始等级
                foreach (var checkAwakenLevel in awaken.AwakenLevelList)
                {
                    if (!CheckAddAwakenLevel(checkAwakenLevel))
                    {
                        //等待觉醒，直接返回
                        break;
                    }
                }
            }
        }

        private bool CheckAddAwakenLevel(int checkAwakenLevel)
        {
            //判断初始等级
            if (Level > checkAwakenLevel)
            {
                //不是初始觉醒等级，说明已经觉醒
                AwakenLevel++;
                return true; ;
            }
            if (Level == checkAwakenLevel)
            {
                //是初始等级，判断觉醒状态
                if (State != WuhunState.WaitAwaken)
                {
                    //不是等待觉醒状态说明已经觉醒过
                    AwakenLevel++;
                    //直接返回
                    return true; ;
                }
                else
                {
                    //等待觉醒，直接返回
                    return false; ;
                }
            }
            else
            {
                //未到觉醒等级
                return false;
            }
        }

        public void SetState(int state)
        {
            SetState((WuhunState)state);
        }

        public void SetState(WuhunState state)
        {
            State = state;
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
            //// 成长值 基础四项 HP 不支持ratio变化 
            //if (type == NatureType.PRO_GRO_VAL || type == NatureType.PRO_HP)// || NatureLibrary.IsBasic4Nature(type) 
            //{
            //    return;
            //}
            nature.AddNatureRatio(type, ratio);
        }

        public Int64 GetNatureValue(NatureType type)
        {
            return nature.GetNatureValue(type);
        }

        public void InitHp()
        {
            SetNatureBaseValue(NatureType.PRO_HP, GetNatureValue(NatureType.PRO_MAX_HP));
        }

        //初始化不同等级时的基础属性值
        public void InitBasicNature(Dictionary<NatureType, Int64> natureList)
        {
            foreach (var nature in natureList)
            {
                AddNatureBaseValue(nature.Key, nature.Value);
            }
            //AddNatureBaseValue(NatureType.PRO_MAX_HP, model.PRO_MAX_HP);
            //AddNatureBaseValue(NatureType.PRO_ATK, model.PRO_ATK);
            //AddNatureBaseValue(NatureType.PRO_DEF, model.PRO_DEF);
            //AddNatureBaseValue(NatureType.PRO_HIT, model.PRO_HIT);
            //AddNatureBaseValue(NatureType.PRO_FLEE, model.PRO_FLEE);
            //AddNatureBaseValue(NatureType.PRO_CRI, model.PRO_CRI);
            //AddNatureBaseValue(NatureType.PRO_RES, model.PRO_RES);
            //AddNatureBaseValue(NatureType.PRO_IMP, model.PRO_IMP);
            //AddNatureBaseValue(NatureType.PRO_ARM, model.PRO_ARM);
            //AddNatureBaseValue(NatureType.PRO_POW, model.PRO_POW);
            //AddNatureBaseValue(NatureType.PRO_CON, model.PRO_CON);
            //AddNatureBaseValue(NatureType.PRO_EXP, model.PRO_EXP);
            //AddNatureBaseValue(NatureType.PRO_AGI, model.PRO_AGI);

            InitBasic4Nature();
        }

        public void InitBasic4Nature()
        {
            AddNatureBaseValue(NatureType.PRO_POW, TalentMng.StrengthNum);
            AddNatureBaseValue(NatureType.PRO_CON, TalentMng.PhysicalNum);
            AddNatureBaseValue(NatureType.PRO_EXP, TalentMng.OutburstNum);
            AddNatureBaseValue(NatureType.PRO_AGI, TalentMng.AgilityNum);
        }

        //public void InitBasicNature(BasicNatureModel baseModel,BasicNatureIncrModel model)
        //{
        //    AddNatureValue(NatureType.PRO_MAX_HP, model.PRO_MAX_HP);
        //    AddNatureValue(NatureType.PRO_ATK, model.PRO_ATK);
        //    AddNatureValue(NatureType.PRO_DEF, model.PRO_DEF);
        //    AddNatureValue(NatureType.PRO_HIT, model.PRO_HIT);
        //    AddNatureValue(NatureType.PRO_FLEE, model.PRO_FLEE);
        //    AddNatureValue(NatureType.PRO_CRI, model.PRO_CRI);
        //    AddNatureValue(NatureType.PRO_RES, model.PRO_RES);
        //    AddNatureValue(NatureType.PRO_IMP, model.PRO_IMP);
        //    AddNatureValue(NatureType.PRO_ARM, model.PRO_ARM);
        //    AddNatureValue(NatureType.PRO_POW, model.PRO_POW);
        //    AddNatureValue(NatureType.PRO_CON, model.PRO_CON);
        //    AddNatureValue(NatureType.PRO_EXP, model.PRO_EXP);
        //    AddNatureValue(NatureType.PRO_AGI, model.PRO_AGI);

        //    AddNatureValue(NatureType.PRO_POW, TalentMng.StrengthNum);
        //    AddNatureValue(NatureType.PRO_CON, TalentMng.PhysicalNum);
        //    AddNatureValue(NatureType.PRO_EXP, TalentMng.OutburstNum);
        //    AddNatureValue(NatureType.PRO_AGI, TalentMng.AgilityNum);
        //}

        public void InitSpeed(int runInBattle, int runOutBattle)
        {
            // 速度相关
            AddNatureBaseValue(NatureType.PRO_RUN_IN_BATTLE, runInBattle);
            AddNatureBaseValue(NatureType.PRO_RUN_OUT_BATTLE, runOutBattle);
            // 默认速度设置为非战斗下跑到速度
            AddNatureBaseValue(NatureType.PRO_SPD, runOutBattle);

        }

        //武魂升级属性加成
        public void HeroLevelUpUpdateNature(Dictionary<NatureType, Int64> newLevel, Dictionary<NatureType, Int64> oldLevel)
        {
            foreach (var newValue in newLevel)
            {
                Int64 oldValue;
                if (oldLevel.TryGetValue(newValue.Key, out oldValue))
                {
                    AddNatureBaseValue(newValue.Key, (Int64)(newValue.Value - oldValue));
                }
            }
            //AddNatureValue(NatureType.PRO_MAX_HP, newLevel.PRO_MAX_HP - oldLevel.PRO_MAX_HP);
            //AddNatureValue(NatureType.PRO_ATK, newLevel.PRO_ATK - oldLevel.PRO_ATK);
            //AddNatureValue(NatureType.PRO_DEF, newLevel.PRO_DEF - oldLevel.PRO_DEF);
            //AddNatureValue(NatureType.PRO_HIT, newLevel.PRO_HIT - oldLevel.PRO_HIT);
            //AddNatureValue(NatureType.PRO_FLEE, newLevel.PRO_FLEE - oldLevel.PRO_FLEE);
            //AddNatureValue(NatureType.PRO_CRI, newLevel.PRO_CRI - oldLevel.PRO_CRI);
            //AddNatureValue(NatureType.PRO_RES, newLevel.PRO_RES - oldLevel.PRO_RES);
            //AddNatureValue(NatureType.PRO_IMP, newLevel.PRO_IMP - oldLevel.PRO_IMP);
            //AddNatureValue(NatureType.PRO_ARM, newLevel.PRO_ARM - oldLevel.PRO_ARM);

            //AddNatureValue(NatureType.PRO_POW, newLevel.PRO_POW - oldLevel.PRO_POW);
            //AddNatureValue(NatureType.PRO_CON, newLevel.PRO_CON - oldLevel.PRO_CON);
            //AddNatureValue(NatureType.PRO_EXP, newLevel.PRO_EXP - oldLevel.PRO_EXP);
            //AddNatureValue(NatureType.PRO_AGI, newLevel.PRO_AGI - oldLevel.PRO_AGI);
        }

        ////魂环属性加成
        //public void EquipedSoulRingNatureEffect(KeyValuePair<NatureType, int> kv)
        //{
        //    AddNatureBaseValue(kv.Key, kv.Value);
        //}

        public HeroInfo Clone()
        {
            HeroInfo info = new HeroInfo();
            info.Id = Id;
            info.Level = Level;
            info.ResonanceIndex = ResonanceIndex;
            
            info.Exp = Exp;
            info.EquipIndex = EquipIndex;
            info.State = State;
            info.TitleLevel = TitleLevel;
            info.AwakenLevel = AwakenLevel;
            info.StepsLevel = StepsLevel;
            info.TitleLevel = TitleLevel;
            info.IsGod = IsGod;
            info.SoulSkillLevel = SoulSkillLevel;
            info.TalentMng = new TalentManager(TalentMng.TotalNum, TalentMng.StrengthNum, TalentMng.PhysicalNum, TalentMng.AgilityNum, TalentMng.OutburstNum);

            foreach (var item in Nature.GetNatureList())
            {
                info.nature.SetNewNature(item.Key, item.Value.BaseValue, item.Value.AddedValue, item.Value.Ratio);
            }
            //info.SetNatureBaseValue(NatureType.PRO_HP, GetNatureValue(NatureType.PRO_HP));
            //info.SetNatureBaseValue(NatureType.PRO_MAX_HP, GetNatureValue(NatureType.PRO_MAX_HP));
            //info.SetNatureBaseValue(NatureType.PRO_ATK, GetNatureValue(NatureType.PRO_ATK));
            //info.SetNatureBaseValue(NatureType.PRO_DEF, GetNatureValue(NatureType.PRO_DEF));
            //info.SetNatureBaseValue(NatureType.PRO_HIT, GetNatureValue(NatureType.PRO_HIT));
            //info.SetNatureBaseValue(NatureType.PRO_FLEE, GetNatureValue(NatureType.PRO_FLEE));
            //info.SetNatureBaseValue(NatureType.PRO_CRI, GetNatureValue(NatureType.PRO_CRI));
            //info.SetNatureBaseValue(NatureType.PRO_RES, GetNatureValue(NatureType.PRO_RES));
            //info.SetNatureBaseValue(NatureType.PRO_IMP, GetNatureValue(NatureType.PRO_IMP));
            //info.SetNatureBaseValue(NatureType.PRO_ARM, GetNatureValue(NatureType.PRO_ARM));
            //info.SetNatureBaseValue(NatureType.PRO_POW, GetNatureValue(NatureType.PRO_POW));
            //info.SetNatureBaseValue(NatureType.PRO_CON, GetNatureValue(NatureType.PRO_CON));
            //info.SetNatureBaseValue(NatureType.PRO_EXP, GetNatureValue(NatureType.PRO_EXP));
            //info.SetNatureBaseValue(NatureType.PRO_AGI, GetNatureValue(NatureType.PRO_AGI));
            //info.SetNatureBaseValue(NatureType.PRO_RUN_IN_BATTLE, GetNatureValue(NatureType.PRO_RUN_IN_BATTLE));
            //info.SetNatureBaseValue(NatureType.PRO_RUN_OUT_BATTLE, GetNatureValue(NatureType.PRO_RUN_OUT_BATTLE));
            //info.SetNatureBaseValue(NatureType.PRO_SPD, GetNatureValue(NatureType.PRO_RUN_IN_BATTLE));
            info.BindData();
            return info;
        }

        public void SetInfo(HeroInfo heroInfo)
        {
            Id = heroInfo.Id;
            Level = heroInfo.Level;
            ResonanceIndex = heroInfo.ResonanceIndex;

            Exp = heroInfo.Exp;
            EquipIndex = heroInfo.EquipIndex;
            State = heroInfo.State;
            TitleLevel = heroInfo.TitleLevel;
            AwakenLevel = heroInfo.AwakenLevel;
            StepsLevel = heroInfo.StepsLevel;
            IsGod = heroInfo.IsGod;
            TalentMng = new TalentManager(heroInfo.TalentMng.TotalNum, heroInfo.TalentMng.StrengthNum, heroInfo.TalentMng.PhysicalNum, heroInfo.TalentMng.AgilityNum, heroInfo.TalentMng.OutburstNum);

            foreach (var item in heroInfo.Nature.GetNatureList())
            {
                nature.SetNewNature(item.Key, item.Value.BaseValue, item.Value.AddedValue, item.Value.Ratio);
            }
            BindData();
        }

        public void CancelResonance(ResonanceHeroInfo backInfo)
        {
            Level = backInfo.Level;
            ResonanceIndex = 0;
            Exp = backInfo.Exp;
            AwakenLevel = backInfo.AwakenLevel;

            //State = backHeroInfo.State;
            //IsGod = backHeroInfo.IsGod;
            //foreach (var item in backHeroInfo.Nature.GetNatureList())
            //{
            //    nature.SetNewNature(item.Key, item.Value.BaseValue, item.Value.AddedValue, item.Value.Ratio);
            //}
        }


        public void InitFromRobotInfo(RobotHeroInfo info, float ratio = 1)
        {
            Id = info.HeroId;
            Level = info.Level;
            AwakenLevel = info.AwakenLevel;
            StepsLevel = info.StepsLevel;
            SoulSkillLevel = info.SoulSkillLevel;

            foreach (var item in info.NatureList)
            {
                SetNatureBaseValue(item.Key, (long)(item.Value * ratio));
            }
            //SetNatureBaseValue(NatureType.PRO_ATK, (int)(info.PRO_ATK * ratio));
            //SetNatureBaseValue(NatureType.PRO_DEF, (int)(info.PRO_DEF * ratio));
            //SetNatureBaseValue(NatureType.PRO_HIT, (int)(info.PRO_HIT * ratio));
            //SetNatureBaseValue(NatureType.PRO_FLEE, (int)(info.PRO_FLEE * ratio));
            //SetNatureBaseValue(NatureType.PRO_CRI, (int)(info.PRO_CRI * ratio));
            //SetNatureBaseValue(NatureType.PRO_RES, (int)(info.PRO_RES * ratio));
            //SetNatureBaseValue(NatureType.PRO_IMP, (int)(info.PRO_IMP * ratio));
            //SetNatureBaseValue(NatureType.PRO_ARM, (int)(info.PRO_ARM * ratio));
            //SetNatureBaseValue(NatureType.PRO_MAX_HP, (int)(info.PRO_MAX_HP * ratio));
            SetNatureBaseValue(NatureType.PRO_HP, info.PRO_HP <= 0 ? GetNatureValue(NatureType.PRO_MAX_HP) : info.PRO_HP);//有些地方需要外部传入血量，阵营战
            TalentMng = new TalentManager(0, 0, 0, 0, 0);
            IsRobotHero = true;
            RobotInfo = info;
            BindData();
        }

        //    foreach (var item in NatureLibrary.Basic9Nature)
        //    {
        //        Hero_Nature_Item info = GetNatureItemMsg(item.Key, heroInfo.Nature);
        //        heroNature.List.Add(info);
        //    }

        //    SetNatureBaseValue(NatureType.PRO_ATK, (int)(info.PRO_ATK * ratio));
        //    SetNatureBaseValue(NatureType.PRO_DEF, (int)(info.PRO_DEF * ratio));
        //    SetNatureBaseValue(NatureType.PRO_HIT, (int)(info.PRO_HIT * ratio));
        //    SetNatureBaseValue(NatureType.PRO_FLEE, (int)(info.PRO_FLEE * ratio));
        //    SetNatureBaseValue(NatureType.PRO_CRI, (int)(info.PRO_CRI * ratio));
        //    SetNatureBaseValue(NatureType.PRO_RES, (int)(info.PRO_RES * ratio));
        //    SetNatureBaseValue(NatureType.PRO_IMP, (int)(info.PRO_IMP * ratio));
        //    SetNatureBaseValue(NatureType.PRO_ARM, (int)(info.PRO_ARM * ratio));
        //    SetNatureBaseValue(NatureType.PRO_MAX_HP, (int)(info.PRO_MAX_HP * ratio));



        //    SetNatureBaseValue(NatureType.PRO_HP, info.PRO_HP <= 0 ? (int)(info.PRO_MAX_HP * ratio) : info.PRO_HP);//有些地方需要外部传入血量，阵营战
        //    TalentMng = new TalentManager(0, 0, 0, 0, 0);
        //    IsRobotHero = true;
        //    RobotInfo = info;
        //    BindData();
        //}

        //减掉旧魂骨属性变化
        public void ReduceBoneNatureEffect(SoulBone bone)
        {
            //主属性 + 附加属性
            AddNatureAddedValue((NatureType)bone.MainNatureType, bone.MainNatureValue * -1);
            if (bone.AdditionType1 > 0 && bone.AdditionValue1 > 0)
            {
                AddNatureAddedValue((NatureType)bone.AdditionType1, bone.AdditionValue1 * -1);
            }
            if (bone.AdditionType2 > 0 && bone.AdditionValue2 > 0)
            {
                AddNatureAddedValue((NatureType)bone.AdditionType2, bone.AdditionValue2 * -1);
            }
            if (bone.AdditionType3 > 0 && bone.AdditionValue3 > 0)
            {
                AddNatureAddedValue((NatureType)bone.AdditionType3, bone.AdditionValue3 * -1);
            }
        }

        //增加新魂骨属性变化
        public void AddBoneNatureEffect(SoulBone bone)
        {
            //主属性 + 附加属性
            AddNatureAddedValue((NatureType)bone.MainNatureType, bone.MainNatureValue);
            if (bone.AdditionType1 > 0 && bone.AdditionValue1 > 0)
            {
                AddNatureAddedValue((NatureType)bone.AdditionType1, bone.AdditionValue1);
            }
            if (bone.AdditionType2 > 0 && bone.AdditionValue2 > 0)
            {
                AddNatureAddedValue((NatureType)bone.AdditionType2, bone.AdditionValue2);
            }
            if (bone.AdditionType3 > 0 && bone.AdditionValue3 > 0)
            {
                AddNatureAddedValue((NatureType)bone.AdditionType3, bone.AdditionValue3);
            }
        }

        //减掉旧魂环属性变化
        public void ReduceRingNatureEffect(KeyValuePair<NatureType, long> kv)
        {
            AddNatureAddedValue(kv.Key, kv.Value * -1);
        }

        //增加新魂环属性变化
        public void AddRingNatureEffect(KeyValuePair<NatureType, long> kv)
        {
            AddNatureAddedValue(kv.Key, kv.Value);
        }

        ////减掉旧装备属性变化
        //public void ReduceEquipNatureEffect(Equipment equipment)
        //{
        //    if (equipment.PRO_MAX_HP > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_MAX_HP, -1 * equipment.PRO_MAX_HP);
        //    }
        //    if (equipment.PRO_ATK > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_ATK, -1 * equipment.PRO_ATK);
        //    }
        //    if (equipment.PRO_DEF > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_DEF, -1 * equipment.PRO_DEF);
        //    }
        //    if (equipment.PRO_HIT > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_HIT, -1 * equipment.PRO_HIT);
        //    }
        //    if (equipment.PRO_FLEE > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_FLEE, -1 * equipment.PRO_FLEE);
        //    }
        //    if (equipment.PRO_CRI > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_CRI, -1 * equipment.PRO_CRI);
        //    }
        //    if (equipment.PRO_RES > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_RES, -1 * equipment.PRO_RES);
        //    }
        //    if (equipment.PRO_IMP > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_IMP, -1 * equipment.PRO_IMP);
        //    }
        //    if (equipment.PRO_ARM > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_ARM, -1 * equipment.PRO_ARM);
        //    }
        //    if (equipment.PRO_POW > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_POW, -1 * equipment.PRO_POW);
        //    }
        //    if (equipment.PRO_CON > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_CON, -1 * equipment.PRO_CON);
        //    }
        //    if (equipment.PRO_EXP > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_EXP, -1 * equipment.PRO_EXP);
        //    }
        //    if (equipment.PRO_AGI > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_AGI, -1 * equipment.PRO_AGI);
        //    }
        //}

        ////增加新装备属性变化
        //public void AddEquipNatureEffect(EquipmentItem equipment)
        //{
        //    if (equipment.PRO_MAX_HP > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_MAX_HP, equipment.PRO_MAX_HP);
        //    }
        //    if (equipment.PRO_ATK > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_ATK, equipment.PRO_ATK);
        //    }
        //    if (equipment.PRO_DEF > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_DEF, equipment.PRO_DEF);
        //    }
        //    if (equipment.PRO_HIT > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_HIT, equipment.PRO_HIT);
        //    }
        //    if (equipment.PRO_FLEE > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_FLEE, equipment.PRO_FLEE);
        //    }
        //    if (equipment.PRO_CRI > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_CRI, equipment.PRO_CRI);
        //    }
        //    if (equipment.PRO_RES > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_RES, equipment.PRO_RES);
        //    }
        //    if (equipment.PRO_IMP > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_IMP, equipment.PRO_IMP);
        //    }
        //    if (equipment.PRO_ARM > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_ARM, equipment.PRO_ARM);
        //    }
        //    if (equipment.PRO_POW > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_POW, equipment.PRO_POW);
        //    }
        //    if (equipment.PRO_CON > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_CON, equipment.PRO_CON);
        //    }
        //    if (equipment.PRO_EXP > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_EXP, equipment.PRO_EXP);
        //    }
        //    if (equipment.PRO_AGI > 0)
        //    {
        //        AddNatureAddedValue(NatureType.PRO_AGI, equipment.PRO_AGI);
        //    }
        //}

        //减掉旧天赋属性变化
        //public void ReduceTalentsNatureEffect(KeyValuePair<NatureType, int> kv)
        //{
        //    AddNatureBaseValue(kv.Key, kv.Value * -1);
        //}

        ////增加新天赋属性变化
        //public void AddTalentsNatureEffect(KeyValuePair<NatureType, int> kv)
        //{
        //    AddNatureBaseValue(kv.Key, kv.Value);
        //}

        //减少阵营养成属性变化
        public void ReduceCampStarNatureEffect(KeyValuePair<int, int> kv)
        {
            AddNatureAddedValue((NatureType)kv.Key, kv.Value * -1);
        }

        //增加阵营养成属性变化
        public void AddCampStarNatureEffect(KeyValuePair<int, int> kv)
        {
            AddNatureAddedValue((NatureType)kv.Key, kv.Value);
        }

        public void SetSoulSkillLevel(int p)
        {
            SoulSkillLevel = p;
        }

        public void AddSoulSkillNature(Dictionary<NatureType,float> increasementNatures)
        {
            foreach (var item in increasementNatures)
            {
                AddNatureAddedValue(item.Key,(long)item.Value);
            }
        }
    }
}
