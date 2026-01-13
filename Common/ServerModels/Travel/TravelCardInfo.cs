using CommonUtility;
using DataProperty;
using System.Collections.Generic;

namespace ServerModels.Travel
{
    public class TravelCardInfo
    {
        public int Id { get; set; }
        public Dictionary<int, int> NatureValues = new Dictionary<int, int>();
        public Dictionary<int, int> NatureRatios = new Dictionary<int, int>();
        public int BattlePower { get; set; }
        public int AddExp { get; set; }
        public int LevelPower { get; set; }
        public int LevelValues { get; set; }
        public int LevelRatios { get; set; }
        public TravelCardInfo(Data data)
        {
            Id = data.ID;
            AddDic(NatureValues, data.GetString("natureValues"));
            AddDic(NatureRatios, data.GetString("natureRatios"));
            BattlePower = data.GetInt("battlePower");

            AddExp = data.GetInt("addExp");
            LevelPower = data.GetInt("levelPower");
            LevelValues = data.GetInt("levelValues");
            LevelRatios = data.GetInt("levelRatios");
        }

        private void AddDic(Dictionary<int, int> dic, string ratioString)
        {
            dic.Clear();
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = StringSplit.GetArray("|", ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = StringSplit.GetArray(":", ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    dic[key] = value;
                }
            }
        }
    }
}
