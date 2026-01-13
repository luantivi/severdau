using CommonUtility;
using DataProperty;
using System.Collections.Generic;

namespace ServerModels.HidderWeapon
{
    public class SeaTreasureConfig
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
        public int ConsecutiveCount { get; private set; }
        public int AddValue { get; private set; }
        public int SubRewardCount { get; private set; }
        public List<int[]> Ratios = new List<int[]>();
        public int TotalRatio { get; set; }

        public List<int> AnnounceList = new List<int>();
        public List<int> NotesList = new List<int>();
        public Dictionary<int, int> CostCount = new Dictionary<int, int>();
        private Dictionary<int, int> numRewards = new Dictionary<int, int>();
        public SeaTreasureConfig(Data data)
        {
            BindData(data);
        }

        private void BindData(Data data)
        {
            Type = data.ID;
            MaxValue = data.GetInt("MaxValue");
            CostItem = data.GetInt("CostItem");
            CostDiamond = data.GetInt("CostDiamond");
            SubRewardCount = data.GetInt("SubRewardCount");
            FirstReward = data.GetString("FirstReward");
            luckilyReward = data.GetString("luckilyReward");
            FirstEmail = data.GetInt("FirstEmail");
            luckilyEmail = data.GetInt("luckilyEmail");
            AddValue = data.GetInt("AddValue");
            BuyMaxCount = data.GetInt("BuyMaxCount");
            ConsecutiveCount = data.GetInt("ConsecutiveCount");
            TotalRatio = AddRatio(Ratios, data.GetString("RingReward"), "|", ":");

            AnnounceList = data.GetIntList("Announce", "|");
            NotesList = data.GetIntList("Notes", "|");

            List<string> CostCountList = data.GetStringList("CostCount", "|");
            foreach (var item in CostCountList)
            {
                string[] info = StringSplit.GetArray(":", item);
                CostCount.Add(int.Parse(info[0]), int.Parse(info[1]));
            }

            List<string> numRewardString = data.GetStringList("NumReward", "|");
            foreach (var numReward in numRewardString)
            {
                string[] item = StringSplit.GetArray(":", numReward);
                numRewards.Add(int.Parse(item[0]), int.Parse(item[1]));
            }
        }

        private int AddRatio(List<int[]> ratio, string ratioString, string split1, string split2)
        {
            int total = 0;
            ratio.Clear();
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = StringSplit.GetArray(split1, ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = StringSplit.GetArray(split2, ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    ratio.Add(new int[] { key, total });
                    total += value;
                }
            }
            return total;
        }

        public int GeRewardId()
        {
            int quelity = 0;
            if (TotalRatio > 0)
            {
                int rand = RAND.Range(1, TotalRatio);
                foreach (var item in Ratios)
                {
                    if (rand > item[1])
                    {
                        quelity = item[0];
                    }
                    else
                    {
                        break;
                    }
                }
            }

            return quelity;
        }

        public int GetCostCount(int num)
        {
            int costCount = 1;
            if (CostCount.Count > 0)
            {
                foreach (var kv in CostCount)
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

        public int GetNumRewardId(int num)
        {
            int reward;
            numRewards.TryGetValue(num, out reward);
            return reward;
        }
    }

    public class SeaTreasureRewardModel
    {
        public int Id { get; private set; }
        public int Type { get; private set; }
        public int Index { get; private set; }
        public string Param { get; private set; }

        public List<int[]> Ratios = new List<int[]>();
        public int TotalRatio { get; set; }
        public SeaTreasureRewardModel(Data data)
        {
            BindData(data);
        }

        private void BindData(Data data)
        {
            Id = data.ID;
            Type = data.GetInt("Type");
            Index = data.GetInt("Index");
            Param = data.GetString("Parem");
            //SubReward = data.GetString("SubReward");
            TotalRatio = AddRatio(Ratios, data.GetString("SubReward"), "|", ":");
        }

        private int AddRatio(List<int[]> ratio, string ratioString, string split1, string split2)
        {
            int total = 0;
            ratio.Clear();
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = StringSplit.GetArray(split1, ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = StringSplit.GetArray(split2, ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    ratio.Add(new int[] { key, total });
                    total += value;
                }
            }
            return total;
        }

        public int GeSubRewardId()
        {
            int quelity = 0;
            if (TotalRatio > 0)
            {
                int rand = RAND.Range(1, TotalRatio);
                foreach (var item in Ratios)
                {
                    if (rand > item[1])
                    {
                        quelity = item[0];
                    }
                    else
                    {
                        break;
                    }
                }
            }

            return quelity;
        }
    }
}
