using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class MidAutumnConfig
    {
        public int Id { get; private set; }
        public int DrawOnceDiamond { get; private set; }
        public int DrawFiveTimesDiamond { get; private set; }
        public int ConsecutiveCount { get; private set; }
        public int DrawOnceScore { get; private set; }
        public int DefaultDiscount { get; private set; }
        public int WordsPoolType { get; private set; }

        private SortedDictionary<int, int> discountWeight;
        public SortedDictionary<int, int> DiscountWeight { get { return discountWeight; } }

        private SortedDictionary<int, int> rewardPoolWeight;
        public SortedDictionary<int, int> RewardPoolWeight { get { return rewardPoolWeight; } }

        public bool ShowRank { get; private set; }
        public int SpecialDiscount { get; private set; }
        private List<int> specialDiscountRatios;
        public List<int> SpecialDiscountRatios { get { return specialDiscountRatios; } }

        public MidAutumnConfig(Data data)
        {
            Id = data.ID;
            DrawOnceDiamond = data.GetInt("DrawOnceDiamond");
            DrawFiveTimesDiamond = data.GetInt("DrawFiveTimesDiamond");
            ConsecutiveCount = data.GetInt("ConsecutiveCount");
            DrawOnceScore = data.GetInt("DrawOnceScore");
            DefaultDiscount = data.GetInt("DefaultDiscount");
            WordsPoolType = data.GetInt("WordsPoolType");

            int totalWeight = 0;

            discountWeight = new SortedDictionary<int, int>();
            string[] discountWeightStr = StringSplit.GetArray("|", data.GetString("DiscountWeight"));           
            string[] unitDiscountWeight;
            foreach (var item in discountWeightStr)
            {
                unitDiscountWeight = StringSplit.GetArray(":", item);
                int weight = int.Parse(unitDiscountWeight[1]);
                totalWeight += weight;
                discountWeight.Add(totalWeight, int.Parse(unitDiscountWeight[0]));
            }
            
            totalWeight = 0;
            rewardPoolWeight = new SortedDictionary<int, int>();
            string[] rewardPoolWeightStr = StringSplit.GetArray("|", data.GetString("RewardPoolWeight"));
            string[] unitRewardPoolWeight;
            foreach (var item in rewardPoolWeightStr)
            {
                unitRewardPoolWeight = StringSplit.GetArray(":", item);
                int weight = int.Parse(unitRewardPoolWeight[1]);
                totalWeight += weight;
                rewardPoolWeight.Add(totalWeight, int.Parse(unitRewardPoolWeight[0]));
            }

            ShowRank = data.GetBoolean("IsShowRank");
           
            string[] specialDiscountStr = StringSplit.GetArray("|", data.GetString("SpecialDiscountRatio"));
            SpecialDiscount = int.Parse(specialDiscountStr[0]);

            specialDiscountRatios = new List<int>();
            string[] specialDiscountRatioStr = StringSplit.GetArray(":", specialDiscountStr[1]);
            foreach (string item in specialDiscountRatioStr)
            {
                specialDiscountRatios.Add(int.Parse(item));
            }
        }

        public int RandDiscount(int curSpecialRatio, out int nextSpecialRatio)
        {
            //先随机特殊折扣
            int discount = 0;
            nextSpecialRatio = 0;
            int index = specialDiscountRatios.FindIndex(x => x == curSpecialRatio);
            if (index >= 0 && index < specialDiscountRatios.Count - 1)
            {
                nextSpecialRatio = specialDiscountRatios[index + 1];
            }
            else
            {
                nextSpecialRatio = specialDiscountRatios.First();
            }
            int specialRand = NewRAND.Next(1, specialDiscountRatios.Last());
            if (specialRand <= curSpecialRatio && SpecialDiscount > 0)
            {
                nextSpecialRatio = specialDiscountRatios.First();
                discount = SpecialDiscount;
                return discount;
            }

            int cur = 0;
            int totalWeight = discountWeight.Last().Key;
            int rand = NewRAND.Next(1, totalWeight);         
            foreach (var kv in discountWeight)
            {
                if (rand > cur && rand <= kv.Key)
                {
                    discount = kv.Value;
                    break;
                }
                cur = kv.Key;
            }
            if (discount == 0)
            {
                int minDiscount = discountWeight.First().Value;
                int maxDiscount = discountWeight.Last().Value;
                discount = NewRAND.Next(minDiscount, maxDiscount);
            }
            return discount;
        }

        public int RandRewardPool()
        {
            int cur = 0;
            int rewardPool = 0;
            int totalWeight = rewardPoolWeight.Last().Key;
            int rand = NewRAND.Next(1, totalWeight);
            foreach (var kv in rewardPoolWeight)
            {
                if (rand > cur && rand <= kv.Key)
                {
                    rewardPool = kv.Value;
                    break;
                }
                cur = kv.Key;
            }
            if (rewardPool == 0)
            {
                int minPool = rewardPoolWeight.First().Value;
                int maxPool = rewardPoolWeight.Last().Value;
                rewardPool = NewRAND.Next(minPool, maxPool);
            }
            return rewardPool;
        }
    }
}
