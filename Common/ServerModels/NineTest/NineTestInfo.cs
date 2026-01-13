using CommonUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class NineTestInfo
    {
        public int Score { get; set; }
        public List<int> CurRewards { get; set; }
        //key:inedx, value:rewardId
        public Dictionary<int, int> IndexRewards { get; set; }    
        public List<int> ScoreRewards { get; set; }
        //key:weight
        public SortedDictionary<int, RandomRewardModel> CurRewardsWeight { get; set; }

        public NineTestInfo()
        {
            CurRewards = new List<int>();
            IndexRewards = new Dictionary<int, int>();
            ScoreRewards = new List<int>();
            CurRewardsWeight = new SortedDictionary<int, RandomRewardModel>();
        }

        public RandomRewardModel GetRandomReward(Dictionary<int, int> rewardTypeWeight)
        {
            RandomRewardModel reward = RandomRewardByWeight();
            RemoveGetReward(reward.Id);
            RefreshCurRewardsWeight(rewardTypeWeight);
            return reward;
        }

        private RandomRewardModel RandomRewardByWeight()
        {
            int cur = 0;
            RandomRewardModel reward = null;
            int max = CurRewardsWeight.Last().Key;
            int rand = NewRAND.Next(1, max);
            foreach (var kv in CurRewardsWeight)
            {
                if (rand > cur && rand <= kv.Key)
                {
                    reward = kv.Value;
                    break;
                }
                cur = kv.Key;
            }
            return reward;
        }

        private void RemoveGetReward(int rewardId)
        {
            int removeKey = 0;
            foreach (var kv in CurRewardsWeight)
            {
                if (kv.Value.Id == rewardId)
                {
                    removeKey = kv.Key;
                }
            }
            CurRewardsWeight.Remove(removeKey);
        }

        private void RefreshCurRewardsWeight(Dictionary<int, int> rewardTypeWeight)
        {
            int totalWeight = 0;
            SortedDictionary<int, RandomRewardModel> tempDic = new SortedDictionary<int, RandomRewardModel>();
            foreach (var kv in CurRewardsWeight)
            {
                int weight;
                rewardTypeWeight.TryGetValue(kv.Value.RewardType, out weight);
                totalWeight += weight;
                tempDic.Add(totalWeight, kv.Value);
            }
            CurRewardsWeight = tempDic;
        }

        public void Clear()
        {
            Score = 0;
            CurRewards.Clear();
            IndexRewards.Clear();
            ScoreRewards.Clear();
            CurRewardsWeight.Clear();
        }
    }
}
