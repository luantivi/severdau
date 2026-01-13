using System;
using System.Collections.Generic;
using System.Linq;
using CommonUtility;
using DataProperty;
using Logger;
using ServerModels;

namespace ServerModels
{
    public class TridentRechargeModel
    {
        public int Id { get; set; }
        public int Period { get; set; }
        public int GiftId { get; set; }
        public bool Loop { get; set; }

        public TridentRechargeModel(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            GiftId = data.GetInt("GiftId");
            Loop = data.GetBoolean("Loop");
        }
    }


    public class TridentTierRewardRandomModel
    {
        public int Index { get; set; }
        public ItemBasicInfo RewardInfo { get; set; }
        public int Weight { get; set; }
    }

    public class TridentTierRewardModel
    {
        public int Id { get; set; }
        public int Tier { get; set; }
        public int Period { get; set; }
        public bool Loop { get; set; }

        public List<TridentTierRewardRandomModel> RewardList { get; }

        public string UnlockReward => Data.GetString("UnlockReward");
        public Data Data { get; set; }

        public int Weight { get; }

        public TridentTierRewardModel(Data data)
        {
            Data = data;

            Id = data.ID;
            Period = data.GetInt("Period");
            Tier = data.GetInt("Tier");
            Loop = data.GetBoolean("Loop");

            List<ItemBasicInfo> rewardList = new List<ItemBasicInfo>();
            string[] rewardStrings = data.GetString("Reward").Split(new char[]{'|'}, StringSplitOptions.RemoveEmptyEntries);
            if (rewardStrings.Length > 0)
            {
                foreach (var rewardString in rewardStrings)
                {
                    rewardList.Add(ItemBasicInfo.Parse(rewardString));
                }
            }
            List<int> weightList = data.GetString("Weight").ToList('|');

            if (rewardList.Count != weightList.Count)
            {
                Log.Error("reward and weight count not equal");
                return;
            }

            RewardList = new List<TridentTierRewardRandomModel>(rewardList.Count);
            for (int i = 0; i < rewardList.Count; i++)
            {
                RewardList.Add(new TridentTierRewardRandomModel(){ Index = i, RewardInfo = rewardList[i],Weight = weightList[i]});
            }

            Weight = weightList.Sum();
        }
    }


    public class TridentTotalRewardModel
    {
        public int Id { get; set; }
        public int Period { get; set; }
        public int PullCount { get; set; }
        public Data Data { get; set; }
        public string Reward => Data.GetString("Reward");

        public TridentTotalRewardModel(Data data)
        {
            Data = data;
            Id = data.ID;
            Period = data.GetInt("Period");
            PullCount = data.GetInt("PullCount");
        }
    }
    public class TridentShovelModel
    {
        public int Id { get; set; }
        public int ServerProbability { get; set; }

        public TridentShovelModel(Data data)
        {
            Id = data.ID;
            ServerProbability = data.GetInt("ServerProbability");
        }
    }
}
