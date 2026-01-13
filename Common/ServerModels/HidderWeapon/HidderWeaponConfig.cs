using CommonUtility;
using DataProperty;
using System.Collections.Generic;

namespace ServerModels.HidderWeapon
{
    public class HidderWeaponConfig
    {
        public int Type { get; private set; }
        public int CostItem { get; private set; }
        public int CostDiamond { get; private set; }
        public string FirstReward { get; private set; }
        public int FirstEmail { get; private set; }

        public string luckilyReward { get; private set; }
        public int luckilyEmail { get; private set; }
        public int ConsecutiveCount { get; private set; }
        public int MaxValue { get; private set; }
        public int BuyMaxCount { get; private set; }
        private Dictionary<int, HidderWeaponRingRewardModel> ringRewards = new Dictionary<int, HidderWeaponRingRewardModel>();
        private Dictionary<int, int> numRewards = new Dictionary<int, int>();
        public List<int> AnnounceList = new List<int>();
        public List<int> NotesList = new List<int>();
        public HidderWeaponConfig(Data data)
        {
            BindData(data);
        }

        private void BindData(Data data)
        {
            Type = data.ID;
            CostItem = data.GetInt("CostItem");
            CostDiamond = data.GetInt("CostDiamond");

            FirstReward = data.GetString("FirstReward");
            luckilyReward = data.GetString("luckilyReward");
            FirstEmail = data.GetInt("FirstEmail");
            luckilyEmail = data.GetInt("luckilyEmail");
            ConsecutiveCount = data.GetInt("ConsecutiveCount");
            MaxValue = data.GetInt("MaxValue");
            BuyMaxCount = data.GetInt("BuyMaxCount");
            for (int i = 2; i <= 10; i += 2)
            {
                HidderWeaponRingRewardModel reardModel = new HidderWeaponRingRewardModel();
                reardModel.InitRatios(data.GetString("RingReward" + i));
                if (i == 10)
                {
                    reardModel.InitAddRatios(data.GetString("AddRatio"));
                }
                ringRewards.Add(i, reardModel);
            }

            List<string> numRewardString = data.GetStringList("NumReward", "|");
            foreach (var numReward in numRewardString)
            {
                string[] item = StringSplit.GetArray(":", numReward);
                numRewards.Add(int.Parse(item[0]), int.Parse(item[1]));
            }

            AnnounceList = data.GetIntList("Announce", "|");
            NotesList = data.GetIntList("Notes", "|");
        }

        public HidderWeaponRingRewardModel GetRingReward(int num)
        {
            HidderWeaponRingRewardModel reward;
            ringRewards.TryGetValue(num, out reward);
            return reward;
        }

        public int GetNumRewardId(int num)
        {
            int reward;
            numRewards.TryGetValue(num, out reward);
            return reward;
        }

    }

    public class HidderWeaponRingRewardModel
    {
        public Dictionary<int, int> Ratios = new Dictionary<int, int>();
        public int TotalRatio { get; set; }

        public Dictionary<int, int> AddRatios = new Dictionary<int, int>();

        public void InitAddRatios(string ratioString)
        {
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = StringSplit.GetArray("|", ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = StringSplit.GetArray(":", ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    AddRatios.Add(key, value);
                }
            }
        }

        public void InitRatios(string ratioString)
        {
            TotalRatio = AddRatio(Ratios, ratioString, "|", ":");
        }
        private int AddRatio(Dictionary<int, int> ratio, string ratioString, string split1, string split2)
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
                    ratio.Add(key, total);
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
                    if (rand > item.Value)
                    {
                        quelity = item.Key;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            return quelity;
        }

        public int GeRewardId(int num)
        {
            if (num > 0 && AddRatios.Count > 0)
            {
                int total = 0;
                int tempAdd = 0;
                Dictionary<int, int> newRatios = new Dictionary<int, int>();
                foreach (var kv in Ratios)
                {
                    newRatios.Add(kv.Key, kv.Value + tempAdd);
                    int addValue;
                    if (AddRatios.TryGetValue(kv.Key, out addValue))
                    {
                        tempAdd += num * addValue;
                    }
                }
                total = TotalRatio + tempAdd;

                int quelity = 0;
                if (total > 0)
                {
                    int rand = RAND.Range(1, total);
                    foreach (var item in newRatios)
                    {
                        if (rand > item.Value)
                        {
                            quelity = item.Key;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                return quelity;
            }
            else
            {
                return GeRewardId();
            }
        }
    }

    public class HiddenWeaponRewardModel
    {
        public int Id { get; private set; }
        //public int Type { get; private set; }
        //public int Index { get; private set; }
        public string Param { get; private set; }

        //public List<int[]> Ratios = new List<int[]>();
        //public int TotalRatio { get; set; }
        public HiddenWeaponRewardModel(Data data)
        {
            BindData(data);
        }

        private void BindData(Data data)
        {
            Id = data.ID;
            //Type = data.GetInt("Type");
            //Index = data.GetInt("Index");
            Param = data.GetString("Parem");
            //SubReward = data.GetString("SubReward");
            //TotalRatio = AddRatio(Ratios, data.GetString("SubReward"), "|", ":");
        }

        //private int AddRatio(List<int[]> ratio, string ratioString, string split1, string split2)
        //{
        //    int total = 0;
        //    ratio.Clear();
        //    if (!string.IsNullOrEmpty(ratioString))
        //    {
        //        string[] ratioArray = StringSplit.GetArray(split1, ratioString);
        //        foreach (var ratioItem in ratioArray)
        //        {
        //            string[] score = StringSplit.GetArray(split2, ratioItem);
        //            int key = int.Parse(score[0]);
        //            int value = int.Parse(score[1]);
        //            ratio.Add(new int[] { key, total });
        //            total += value;
        //        }
        //    }
        //    return total;
        //}

        //public int GeSubRewardId()
        //{
        //    int quelity = 0;
        //    if (TotalRatio > 0)
        //    {
        //        int rand = RAND.Range(1, TotalRatio);
        //        foreach (var item in Ratios)
        //        {
        //            if (rand > item[1])
        //            {
        //                quelity = item[0];
        //            }
        //            else
        //            {
        //                break;
        //            }
        //        }
        //    }

        //    return quelity;
        //}
    }

}
