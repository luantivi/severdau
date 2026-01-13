using CommonUtility;
using DataProperty;
using System.Collections.Generic;

namespace ServerModels
{
    public class XuanBoxItemModel
    {
        public int Period { get; }
        public int Pool { get; }
        public int Weight { get; }
        public List<int> Score { get; }

        public Data Data { get; }

        public int Id => Data.ID;
        public string Reward => Data.GetString("Reward");

        public XuanBoxItemModel(Data data)
        {
            Data = data;
            Period = data.GetInt("Period");
            Pool = data.GetInt("Pool");
            Weight = data.GetInt("Weight");
            Score = data.GetString("Score").ToList(':');
        }

        public int RandomScore()
        {
            if (Score.Count < 2) return 0;
            return RAND.Range(Score[0], Score[1]);
        }
    }
}
