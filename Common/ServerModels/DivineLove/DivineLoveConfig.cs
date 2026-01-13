using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DivineLoveConfig
    {
        public int Type { get; private set; }
        public int CostItem { get; private set; }
        public int CostDiamond { get; private set; }
        public string FirstReward { get; private set; }
        public int FirstEmail { get; private set; }

        public string luckilyReward { get; private set; }
        public int luckilyEmail { get; private set; }
        public int MaxValue { get; private set; }
        public int BuyMaxCount { get; private set; }     
        public int AddValue { get; private set; }
              
        public List<int[]> Ratios = new List<int[]>();     

        public List<int> AnnounceList = new List<int>();
        public List<int> NotesList = new List<int>();
        public Dictionary<int, int> CostCountDic = new Dictionary<int, int>();      
        private Dictionary<int, int> cumulateRewards = new Dictionary<int, int>();

        public DivineLoveConfig(Data data)
        {
            BindData(data);
        }

        private void BindData(Data data)
        {
            Type = data.ID;
            MaxValue = data.GetInt("MaxValue");
            CostItem = data.GetInt("CostItem");
            CostDiamond = data.GetInt("CostDiamond");          
            FirstReward = data.GetString("FirstReward");
            luckilyReward = data.GetString("luckilyReward");
            FirstEmail = data.GetInt("FirstEmail");
            luckilyEmail = data.GetInt("luckilyEmail");
            AddValue = data.GetInt("AddValue");
            BuyMaxCount = data.GetInt("BuyMaxCount");
            AddRatio(Ratios, data.GetString("Reward"), "|", ":");

            AnnounceList = data.GetIntList("Announce", "|");
            NotesList = data.GetIntList("Notes", "|");

            List<string> CostCountList = data.GetStringList("CostItemCount", "|");
            foreach (var item in CostCountList)
            {
                string[] info = StringSplit.GetArray(":", item);
                CostCountDic.Add(int.Parse(info[0]), int.Parse(info[1]));
            }

            //List<string> CardIdList = data.GetStringList("CardIds", "|");
            //foreach (var item in CardIdList)
            //{
            //    string[] info = StringSplit.GetArray(":", item);
            //    CardIdDic.Add(int.Parse(info[0]), int.Parse(info[1]));
            //}

            List<string> cumulativeRewardStr = data.GetStringList("Cumulative", "|");
            foreach (var cumulativeReward in cumulativeRewardStr)
            {
                string[] item = StringSplit.GetArray(":", cumulativeReward);
                cumulateRewards.Add(int.Parse(item[0]), int.Parse(item[1]));
            }
        }

        private void AddRatio(List<int[]> ratio, string ratioString, string split1, string split2)
        {           
            ratio.Clear();
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = StringSplit.GetArray(split1, ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = StringSplit.GetArray(split2, ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    ratio.Add(new int[] { key, value });                
                }
            }         
        }

        public int GetCostCount(int num)
        {
            int costCount = 0;
            if (CostCountDic.Count > 0)
            {
                foreach (var kv in CostCountDic)
                {
                    if (num >= kv.Key)
                    {
                        costCount = kv.Value;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            return costCount;
        }

        public int GeRewardId(List<int> gotRewardList)
        {
            int quality = 0;
            int totalRatio = 0;
            Dictionary<int, int> leftRewards = new Dictionary<int, int>();
            foreach (var item in Ratios)
            {
                if (!gotRewardList.Contains(item[0]))
                {                   
                    totalRatio += item[1];
                    leftRewards.Add(totalRatio, item[0]);
                }
            }

            int rand = RAND.Range(1, totalRatio);

            leftRewards = leftRewards.OrderBy(x=>x.Key).ToDictionary(k=>k.Key, v=>v.Value);
            int lastRatio = 0;            
            foreach (var item in leftRewards)
            {
                if (rand > lastRatio && rand <= item.Key)
                {
                    quality = item.Value;
                }
                lastRatio = item.Key;
            }          
            return quality;
        }

        //public int GetRewardIdByCardId(int cardId)
        //{
        //    int rewardId = 0;
        //    foreach (var kv in CardIdDic)
        //    {
        //        if (cardId == kv.Value)
        //        {
        //            rewardId = kv.Key;
        //        }
        //        else
        //        {
        //            break;
        //        }
        //    }
        //    return rewardId;
        //}

        public int GetCumulateRewardId(int num)
        {
            int reward;
            cumulateRewards.TryGetValue(num, out reward);
            return reward;
        }
    }

    public class DivineLoveRewardModel
    {
        public int Id { get; private set; }
        public string Param { get; private set; }
        public int RewardId { get; private set; }
        public int CardId { get; private set; }

        public DivineLoveRewardModel(Data data)
        {
            BindData(data);
        }

        private void BindData(Data data)
        {
            Id = data.ID;
            Param = data.GetString("Parem");
            RewardId = data.GetInt("RewardId");
            CardId = data.GetInt("CardId");
        }       
    }

    public class DivineLoveFetterRewardModel
    {
        public int Id { get; private set; }
        public int FetterId { get; private set; }
        public string Reward { get; private set; }

        public DivineLoveFetterRewardModel(Data data)
        {
            BindData(data);
        }

        private void BindData(Data data)
        {
            Id = data.ID;
            FetterId = data.GetInt("FettersId");
            Reward = data.GetString("FettersReward");
        }
    }
}
