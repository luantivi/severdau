using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ThemeFireworkConfig
    {
        public int Id { get; private set; }
        public int HighestFirework { get; private set; }
        private Dictionary<int, int> gainScoreDic;       
        private Dictionary<int, int> fireworkItemDic;

        public ThemeFireworkConfig(Data data)
        {
            Id = data.ID;
            HighestFirework = data.GetInt("HighestFirework");

            gainScoreDic = new Dictionary<int, int>();
            string[] gainScoreStr = StringSplit.GetArray("|", data.GetString("GainScore"));
            string[] unitGainScore;
            foreach (var item in gainScoreStr)
            {
                unitGainScore = StringSplit.GetArray(":", item);
                gainScoreDic.Add(int.Parse(unitGainScore[0]), int.Parse(unitGainScore[1]));
            }        

            fireworkItemDic = new Dictionary<int, int>();
            string[] fireworkItemStr = StringSplit.GetArray("|", data.GetString("FireworkItem"));
            string[] unitFireworkItem;
            foreach (var item in fireworkItemStr)
            {
                unitFireworkItem = StringSplit.GetArray(":", item);
                fireworkItemDic.Add(int.Parse(unitFireworkItem[0]), int.Parse(unitFireworkItem[1]));
            }
        }

        public int GetScore(int fireworkType)
        {
            int score;
            gainScoreDic.TryGetValue(fireworkType, out score);
            return score;
        }

        public int GetFireworkType(int fireworkId)
        {
            int fireworkType;
            fireworkItemDic.TryGetValue(fireworkId, out fireworkType);
            return fireworkType;
        }

        public bool HasThemeFirework(int fireworkId)
        {
            if (fireworkItemDic.ContainsKey(fireworkId))
            {
                return true;
            }
            return false;
        }
    }
}
