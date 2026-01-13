using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class TreasureFlipCardInfo
    {
        public int Period { get; set; }
        public List<int> RechargeIdList = new List<int>();
        public List<int> RandRewardList = new List<int>();
        public List<int> CumulateRewardList = new List<int>();
        public int Round { get; set; }
        public int FlipCardNum { get; set; }
    }
    public class TreasureFlipCardRewardModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int SubType { get; private set; }
        private string reward1 { get; set; }
        private string reward2 { get; set; }
        private string reward3 { get; set; }
        public Dictionary<int, string> RewardDic = new Dictionary<int, string>();
        public Dictionary<int, int> RatioDic = new Dictionary<int, int>();
        public int TotalRatio { get; private set; }

        public TreasureFlipCardRewardModel(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            SubType = data.GetInt("SubType");
            reward1 = data.GetString("Reward1");
            reward2 = data.GetString("Reward2");
            reward3 = data.GetString("Reward3");
            RewardDic.Add(1, reward1);
            RewardDic.Add(2, reward2);
            RewardDic.Add(3, reward3);

            string ratio = data.GetString("Ratio");
            string[] ratioArr = StringSplit.GetArray("|", ratio);
            AddRatio(ratioArr);
        }

        private void AddRatio(string[] ratioArr)
        {
            foreach (string item in ratioArr)
            {
                string[] tempArr = StringSplit.GetArray(":", item);
                TotalRatio += int.Parse(tempArr[1]);
                RatioDic.Add(int.Parse(tempArr[0]), TotalRatio);
            }
        }

        public int GetCardByRatio(int ratio)
        {
            int cardId = 0;
            int lastRatio = 0;
            foreach (var item in RatioDic)
            {
                if (ratio > lastRatio && ratio <= item.Value)
                {
                    cardId = item.Key;
                }
                lastRatio = item.Value;
            }
            return cardId;
        }
    }

    public class TreasureFlipCardCumulateRewardModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int CumulateCount { get; private set; }
        public string Rewards { get; private set; }

        public TreasureFlipCardCumulateRewardModel(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            CumulateCount = data.GetInt("CumulateCount");
            Rewards = data.GetString("Reward");
        }
    }
    public class TreasureFlipCardFlipCardRatioModel
    {
        public int Id { get; private set; }

        public int Subtype { get; private set; }
        public int Round { get; private set; }

        public int First { get; private set; }
        public int Probability { get; private set; }


        public TreasureFlipCardFlipCardRatioModel(Data data)
        {
            Id = data.ID;
            Subtype = data.GetInt("Subtype");
            Round = data.GetInt("Round");
            First = data.GetInt("First");
            Probability = data.GetInt("Probability");
        }
    }
}
