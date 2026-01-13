using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class NineTestConfig
    {
        public int Id { get; private set; }
        public int GridCount { get; private set; }
        public int RestDiamond { get; private set; }
        public int OneScoreMappingDiamond { get; private set; }
        public bool ShowRank { get; private set; }
        private Dictionary<int, int> costDiamond;
        private Dictionary<int, int> rewardTypeWeight;
        public Dictionary<int, int> RewardTypeWeight { get { return rewardTypeWeight; } }
        private SortedDictionary<int, int[]> rewardTypeCount;

        public NineTestConfig(Data data)
        {
            Id = data.ID;
            GridCount = data.GetInt("GridCount");
            RestDiamond = data.GetInt("RestDiamond");
            OneScoreMappingDiamond = data.GetInt("OneScoreMappingDiamond");
            ShowRank = data.GetBoolean("IsShowRank");

            costDiamond = new Dictionary<int, int>();
            string[] costDiamondArr = StringSplit.GetArray("|", data.GetString("CostDiamond"));
            string[] unitCostDiamond;
            foreach (var item in costDiamondArr)
            {
                unitCostDiamond = StringSplit.GetArray(":", item);
                costDiamond.Add(int.Parse(unitCostDiamond[0]), int.Parse(unitCostDiamond[1]));
            }
          
            rewardTypeWeight = new Dictionary<int, int>();
            string[] rewardWeightArr = StringSplit.GetArray("|", data.GetString("RewardTypeWeight"));
            string[] unitRewardWeight;
            foreach (var item in rewardWeightArr)
            {
                unitRewardWeight = StringSplit.GetArray(":", item);
                rewardTypeWeight.Add(int.Parse(unitRewardWeight[0]), int.Parse(unitRewardWeight[1]));
            }

            rewardTypeCount = new SortedDictionary<int, int[]>();
            int[] tempArr;
            string[] rewardCountArr = StringSplit.GetArray("|", data.GetString("RewardTypeCount"));
            string[] unitRewardCount;
            foreach (var item in rewardCountArr)
            {
                tempArr = new int[2];
                unitRewardCount = StringSplit.GetArray(":", item);
                tempArr[0] = int.Parse(unitRewardCount[1]);
                tempArr[1] = int.Parse(unitRewardCount[2]);
                rewardTypeCount.Add(int.Parse(unitRewardCount[0]), tempArr);
            }
        }

        public int GetCostDiamond(int curCount)//count+1
        {
            int cost = 0;
            foreach (var kv in costDiamond)
            {
                if (curCount >= kv.Key)
                {
                    cost = kv.Value;
                }
            }
            return cost;
        }

        /// <summary>
        /// 随机奖励类型数量
        /// </summary>
        /// <returns>不同档位奖励数量</returns>
        public Dictionary<int, int> RandomRewardTypeCount()
        {
            Dictionary<int, int> rewardCount = new Dictionary<int, int>();
            int count = 0;
            int acumulate = 0;
            foreach (var item in rewardTypeCount)
            {
                if (item.Key == rewardTypeCount.Last().Key)
                {
                    count = GridCount - acumulate;
                }
                else
                {
                    count = NewRAND.Next(item.Value[0], item.Value[1]);
                    acumulate += count;
                }            
                rewardCount.Add(item.Key, count);
            }
            return rewardCount;
        }
    }
}
