using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class StoneWallConfig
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
        public int CostCount { get; private set; }
        public Dictionary<int, int> BoxesTotalCount = new Dictionary<int, int>();     

        public StoneWallConfig(Data data)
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

            CostCount = data.GetInt("CostItemCount");
        }

        private void AddRatio(List<int[]> ratios, string ratioString, string split1, string split2)
        {
            ratios.Clear();
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = StringSplit.GetArray(split1, ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] ratioInfo = StringSplit.GetArray(split2, ratioItem);
                    int rewardId = int.Parse(ratioInfo[0]);
                    int ratio = int.Parse(ratioInfo[1]);
                    int totalCount = int.Parse(ratioInfo[2]);
                    ratios.Add(new int[] { rewardId, ratio, totalCount });
                    BoxesTotalCount.Add(rewardId, totalCount);
                }
            }
        }

        public int GeRewardId(Dictionary<int, int> boxesNumDic)
        {
            int quality = 0;
            int totalRatio = 0;
            int num;
            Dictionary<int, int> leftRewards = new Dictionary<int, int>();
            foreach (var item in Ratios)
            {
                boxesNumDic.TryGetValue(item[0], out num);
                if (num < item[2])
                {
                    totalRatio += item[1];
                    leftRewards.Add(totalRatio, item[0]);
                }
            }

            int rand = RAND.Range(1, totalRatio);

            leftRewards = leftRewards.OrderBy(x => x.Key).ToDictionary(k => k.Key, v => v.Value);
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
    }

    public class StoneWallRewardModel
    {
        public int Id { get; private set; }
        public string Param { get; private set; }
        public int RewardId { get; private set; }

        public StoneWallRewardModel(Data data)
        {
            BindData(data);
        }

        private void BindData(Data data)
        {
            Id = data.ID;
            Param = data.GetString("Parem");
            RewardId = data.GetInt("RewardId");          
        }
    }

    public class StoneWallUnlockRewardModel
    {
        public int Id { get; private set; }
        public int Type { get; private set; }
        public string Reward { get; private set; }
        public int Line { get; private set; }
        public int Column { get; private set; }
        public int RewardId { get; private set; }
        public int FinalReward { get; private set; }

        public StoneWallUnlockRewardModel(Data data)
        {
            BindData(data);
        }

        private void BindData(Data data)
        {
            Id = data.ID;
            Type = data.GetInt("Type");
            Reward = data.GetString("Reward");
            Line = data.GetInt("Line");
            Column = data.GetInt("Column");
            FinalReward = data.GetInt("FinalReward");
        }
    }
}
