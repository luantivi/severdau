using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class SpaceTimeHeroInfo
    {
        public int Id { get; private set; }
        public int StepLevel { get; private set; }
        public int GodType { get; private set; }
        public int PositionNum { get; private set; }

        private EnhancedNatures nature = new EnhancedNatures();
        public Natures Nature
        { get { return nature; } }

        public Natures NatureClone
        { get { return nature.Clone(); } }

        private Data data = null;

        private void BindData()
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

        public SpaceTimeHeroInfo(int id, int stepLevel, int godType, int positionNum)
        {
            Id = id;
            StepLevel = stepLevel;
            GodType = godType;
            PositionNum = positionNum;
            BindData();
        } 


        public SpaceTimeHeroInfo(int id, int stepLevel)
        {
            Id = id;
            StepLevel = stepLevel;
            PositionNum = -1;
            BindData();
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

        public void StepLevelUp()
        {
            StepLevel++;
        }

        public void SetUplevelUp(int iUplevelStar, int iMaxStar)
        {
            StepLevel += iUplevelStar;
            if (StepLevel > iMaxStar)
            {
                StepLevel = iMaxStar;
            }
        }
        
        public void SetPostionNum(int positionNum)
        {
            PositionNum = positionNum;
        }

        public HeroInfo ConvertToHeroInfo(int level, int soulRingLevel)
        {
            HeroInfo info = new HeroInfo();
            info.Id = Id;
            info.StepsLevel = StepLevel;
            info.GodType = GodType;
            info.Level = level;
            info.SoulSkillLevel = soulRingLevel;
            Dictionary<NatureType, NatureItem> natureList = Nature.GetNatureList();
            foreach (var nature in natureList)
            {
                info.AddNatureBaseValue(nature.Key, nature.Value.BaseValue);
                info.AddNatureAddedValue(nature.Key, nature.Value.AddedValue);
                info.AddNatureRatio(nature.Key, nature.Value.Ratio);
            }
            info.BindData();
            info.InitTalentManager(0, 0, 0, 0, 0);
            return info;
        }

        /// <summary>
        /// 设置神袛类型
        /// </summary>
        /// <param name="iGodType">神袛类型</param>
        public void SetGodType(int iGodType)
        {
            GodType = iGodType;
        }

        /// <summary>
        /// 设置星级
        /// </summary>
        /// <param name="iLv"></param>
        public void SetStarLv(int iLv)
        {
            StepLevel = iLv;
        }
    }
}
