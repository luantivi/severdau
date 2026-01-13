using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DrawStarModel
    {
        public int Id { get; set; }
        public int Type { get; set; }
        public int Ratio { get; set; }
        public int BaseRatio { get; set; }
        public int StarMaxCount { get; set; }
        public int SpecialStarCount { get; set; }
        public List<int> SpecialStar = new List<int>();
        public List<int> NormalStar = new List<int>();

        public Dictionary<int, int> SpecialSingleRatio = new Dictionary<int, int>();

        public Dictionary<int, int> SpecialContinuousRatio = new Dictionary<int, int>();

        public Dictionary<int, int> SpecialHeroRatio = new Dictionary<int, int>();
        public int SpecialHeroTotalRatio { get; set; }

        public DrawStarModel(Data data)
        {
            Id = data.ID;
            Type = data.GetInt("Type");
            BaseRatio = data.GetInt("Ratio");

            string coordinateString = data.GetString("Coordinate");
            if (!string.IsNullOrEmpty(coordinateString))
            {
                string[] ratioArray = CommonUtility.StringSplit.GetArray("|", coordinateString);
                StarMaxCount = ratioArray.Length;
            }

            SpecialStarCount = data.GetInt("SpecialStarNum");
            AddStar(SpecialStar, 1, SpecialStarCount);

            int normalStarNum = StarMaxCount - SpecialStarCount;
            AddStar(NormalStar, SpecialStarCount + 1, normalStarNum);

            string specialSingleRatioString = data.GetString("SpecialSingleRatio");
            AddSpecialRatio(SpecialSingleRatio, specialSingleRatioString);

            string specialContinuousRatioString = data.GetString("SpecialContinuousRatio");
            AddSpecialRatio(SpecialContinuousRatio, specialContinuousRatioString);

            string specialHeroString = data.GetString("SpecialHeroRatio");
            SpecialHeroTotalRatio = AddRatio(SpecialHeroRatio, specialHeroString);
        }

        private void AddStar(List<int> star, int start, int end)
        {
            star.Clear();
            if (end > 0)
            {
                for (int i = start; i <= end; i++)
                {
                    star.Add(i);
                }
            }
        }

        private void AddSpecialRatio(Dictionary<int, int> ratio, string ratioString)
        {
            ratio.Clear();
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = CommonUtility.StringSplit.GetArray("|", ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = CommonUtility.StringSplit.GetArray(":", ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    ratio[key] = value;
                }
            }
        }

        private int AddRatio(Dictionary<int, int> ratio, string ratioString)
        {
            int total = 0;
            ratio.Clear();
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = CommonUtility.StringSplit.GetArray("|", ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = CommonUtility.StringSplit.GetArray(":", ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    ratio[key] = total;
                    total += value;
                }
            }
            return total;
        }
    }
}
