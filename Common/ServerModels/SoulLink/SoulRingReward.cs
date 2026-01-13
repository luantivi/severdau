using CommonUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class SoulRingReward
    {
        private string reward;

        public int MaxYear { get; private set; }
        private int totalWeight;

        private Dictionary<int, int> yearSection = new Dictionary<int, int>();

        private Dictionary<int, int> ringRandPool = new Dictionary<int, int>();
           
        public Dictionary<int, int> numSection = new Dictionary<int, int>();


        public SoulRingReward(string reward)
        {
            this.reward = reward;
        }

        public bool GenerateRewardInfo()
        {
            string[] rewardArr = StringSplit.GetArray("|", reward);
            if (rewardArr.Length < 3)
            {
                return false;
            }          
            string[] yearArr = StringSplit.GetArray(":", rewardArr[0]);
            if (yearArr.Length == 2)
            {
                int minYear = int.Parse(yearArr[0]);
                int maxYear = int.Parse(yearArr[1]);
                yearSection.Add(minYear, maxYear);
            }
            else
            {
                int year = int.Parse(yearArr[0]);
                yearSection.Add(year, year);
            }

            MaxYear = int.Parse(rewardArr[1]);

            string[] ringRandArr = StringSplit.GetArray("_", rewardArr[2]);
            string[] unitRing;
            int ringId = 0;
            if (ringRandArr.Length > 1)
            {
                foreach (var item in ringRandArr)
                {
                    unitRing = StringSplit.GetArray(":", item);
                    ringId = int.Parse(unitRing[0]);
                    totalWeight += int.Parse(unitRing[1]);
                    ringRandPool.Add(totalWeight, ringId);
                }
            }
            else
            {
                unitRing = StringSplit.GetArray(":", ringRandArr[0]);
                ringId = int.Parse(unitRing[0]);
                totalWeight = 10000;
                ringRandPool.Add(totalWeight, ringId);           
            }
            if (rewardArr.Length  == 4)
            {
                string[] numArr = StringSplit.GetArray(":", rewardArr[3]);
                if (numArr.Length == 2)
                {
                    int minNum = int.Parse(numArr[0]);
                    int maxNum = int.Parse(numArr[1]);
                    numSection.Add(minNum, maxNum);
                }
                else
                {
                    int num = int.Parse(numArr[0]);
                    numSection.Add(num, num);
                }
            }
            else
            {
                numSection.Add(1, 1);
            }

            return true;
        }

        public int RandNum()
        {
            var num = numSection.First();
            return NewRAND.Next(num.Key, num.Value);
        }

        public int RandAddYear()
        {
            var year = yearSection.First();
            return NewRAND.Next(year.Key, year.Value);
        }

        public int RandSoulRingId()
        {         
            int rand = NewRAND.Next(1, totalWeight);
            int temp = 0;
            int cur = 0;
            foreach (var item in ringRandPool)
            {
                if (rand > temp && rand <= item.Key)
                {
                    cur = item.Value;
                    break;
                }
                temp = item.Key;
            }
            if (cur == 0)
            {
                cur = ringRandPool.Values.First();
            }
            return cur;
        }
    }
}
