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

    public class CampActivityInfo
    {
        public int PhaseNum = -1;
        //public int BuildingValue { get; set; }
        //public DateTime BuildBeginTime { get; set; }
        //public DateTime BuildEndTime { get; set; }
        //public DateTime BuildRewardTime { get; set; }

        //public DateTime BattleBeginTime { get; set; }
        //public DateTime BattleEndTime { get; set; }
        //public DateTime BattleFinalBeginTime { get; set; }
    }

    public class CampBuildReward
    {
       public int RewardItemId;
       public int RewardItemType;
       public int Weight;
    }

    public class CampBuildPhaseInfo
    {
        public CampBuildPhaseInfo(CampType camp)
        {
            this.CampId = camp;
        }

        public CampType CampId { get; set; }
        public int PhaseNum { get; set; }
        public int BuildingValue { get; set; }
        public DateTime BeginTime { get; set; }
        public DateTime EndTime { get; set; }

        public DateTime NextBeginTime { get; set; }

        public void Init(int phase, string begin, string end,string nextBeginTime)
        {
            PhaseNum = phase;
            BeginTime = DateTime.Parse(begin);
            EndTime = DateTime.Parse(end);
            NextBeginTime = DateTime.Parse(nextBeginTime);
        }


        //public void Init(int phase, DateTime begin, DateTime end)
        //{
        //    PhaseNum = phase;
        //    BeginTime = begin;
        //    EndTime = end;
        //}
    }


    public class CampBattleDifficultyModel
    {
        public int Min { get; set; }
        public int Max { get; set; }
        public float GrowthRatio { get; set; }


        public CampBattleDifficultyModel(Data data)
        {
            Max = data.GetInt("Min");
            Min = data.GetInt("Max");
            GrowthRatio = data.GetFloat("GrowthRatio");
        }
    }

    public class CampBattleNatureItemModel
    {
        public int ItemId { get; set; }
        public float NatureAddRatio { get; set; }

        public CampBattleNatureItemModel(Data data)
        {
            ItemId = data.ID;
            NatureAddRatio = data.GetFloat("NatureAddRatio");
        }
    }


    public class CampBattleAttributeIntensifyModel
    {
        public int Id;
        public Dictionary<NatureType, float> natures = new Dictionary<NatureType, float>();

        public CampBattleAttributeIntensifyModel(Data data)
        {
            Id = data.ID;
            natures.Add(NatureType.PRO_MAX_HP,data.GetFloat("hp")*0.01f);
            natures.Add(NatureType.PRO_ATK, data.GetFloat("atk") * 0.01f);
            natures.Add(NatureType.PRO_DEF, data.GetFloat("def") * 0.01f);
        }
    }


}
