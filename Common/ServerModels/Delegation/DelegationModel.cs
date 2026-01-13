using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DelegationModelList
    {
        public List<DelegationModel> List = new List<DelegationModel>();

        /// <summary>
        /// 总权重
        /// </summary>
        public int TotalWeight { get; private set; }

        public void AddModel(DelegationModel info)
        {
            int temp = info.Weight;
            info.SetWeight(TotalWeight);
            List.Add(info);
            TotalWeight += temp;
        }

        public DelegationModel RandomDelegationModel()
        {
            DelegationModel info = null;
            int rand = NewRAND.Next(1, TotalWeight);
            foreach (var item in List)
            {
                if (rand >= item.Weight)
                {
                    info = item;
                }
                else
                {
                    break;
                }
            }
            return info;
        }

        public List<DelegationModel> SelectBetterQualityDelegation(int oldMaxQuality)
        {
            List<DelegationModel> betterDelegations = new List<DelegationModel>();
            foreach (var item in List)
            {
                if (item.Quality >= oldMaxQuality)
                {
                    betterDelegations.Add(item);
                }
            }
            betterDelegations = betterDelegations.OrderBy(x=>x.Quality).ToList();
            return betterDelegations;
        }

        public DelegationModel GetDelegationByQuality(int quality)
        {
            DelegationModel delegation = null;
            foreach (var item in List)
            {
                if (item.Quality == quality)
                {
                    delegation = item;
                }
            }
            return delegation;
        }
    }
    public class DelegationModel
    {
        public int Id { get; private set; }
        //等级区间
        public int TaskId { get; private set; }
        //任务星级
        public int Quality { get; private set; }
        //任务颜色
        public int Color { get; private set; }
        //任务时长
        public int MissionDuration { get; private set; }
        //可委派伙伴数量
        public int DispatchNum { get; private set; }
        //委派基础成功率
        public int BasicRatio { get; private set; }
        //特定伙伴ID
        public string HeroID { get; private set; }
        //特定魂师等级
        public string HeroLevel { get; private set; }
        //特定职业
        public string HeroJob { get; private set; }
        //基础奖励
        public string BasicReward { get; private set; }
        //完成奖励
        public string SpecialReward { get; private set; }
        //随机权重值
        public int Weight { get; private set; }
        //跳级概率
        private Dictionary<int, int> skipProbList;
        public Dictionary<int, int> SkipProbList { get { return skipProbList; } }

        public DelegationModel(Data data)
        {
            Id = data.ID;
            TaskId = data.GetInt("TaskId");
            Quality = data.GetInt("Quality");
            Color = data.GetInt("Color");
            MissionDuration = data.GetInt("MissionDuration");
            DispatchNum = data.GetInt("DispatchNum");
            BasicRatio = data.GetInt("BasicRatio");
            HeroID = data.GetString("HeroID");
            HeroLevel = data.GetString("HeroLevel");
            HeroJob = data.GetString("HeroJob");
            BasicReward = data.GetString("BasicReward");
            SpecialReward = data.GetString("SpecialReward");
            Weight = data.GetInt("Weight");
            string skipProb = data.GetString("SkipProb");
            skipProbList = new Dictionary<int, int>();
            if (!string.IsNullOrEmpty(skipProb))
            {
                string[] skipProbListArr = StringSplit.GetArray("|", skipProb);
                foreach (var item in skipProbListArr)
                {
                    string[] skipProbArr = item.Split(':');
                    int skipLevel = skipProbArr[0].ToInt();
                    int probability= skipProbArr[1].ToInt();
                    skipProbList.Add(probability, skipLevel);
                }
                skipProbList = skipProbList.OrderBy(kv =>kv.Key).ToDictionary(kv => kv.Key, kv => kv.Value);
            }
        }

        public void SetWeight(int weight)
        {
            Weight = weight;
        }
    }
}
