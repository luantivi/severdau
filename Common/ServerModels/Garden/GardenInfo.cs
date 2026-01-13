using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonUtility;

namespace ServerModels
{
    public class SeedInfo
    { 
        public int Pit { get; set; }
        public int SeedId { get; set; }
        public int EndTime { get; set; }

        public override string ToString()
        {
            return $"{Pit}:{SeedId}:{EndTime}";
        }

        public static SeedInfo Parse(string info)
        {
            SeedInfo seed = new SeedInfo();
            List<int> list = info.ToList(':');
            if (list.Count == 3)
            {
                seed.Pit = list[0];
                seed.SeedId = list[1];
                seed.EndTime = list[2];
            }
            return seed;
        }
    }

    public class GardenInfo
    {
        private Dictionary<int, SeedInfo> seedEndTime = new Dictionary<int, SeedInfo>();
        private List<int> scoreRewardList = new List<int>();

        public int Score { get; set; }
        public string SeedInfos { get; set; }
        public string ScoreReward { get; set; }

        public Dictionary<int, SeedInfo> SeedEndTime => seedEndTime;
        public List<int> ScoreRewardList => scoreRewardList;

        public GardenInfo() { }

        public GardenInfo(int score, string seedInfo)
        {
            Score = score;
            SeedInfos = seedInfo;
            Parse();
        }

        public void Reset()
        {
            Score = 0;
            SeedInfos = string.Empty;
            ScoreReward = string.Empty;
            seedEndTime.Clear();
            scoreRewardList.Clear();
        }

        public void Parse()
        {
            if (!string.IsNullOrEmpty(SeedInfos))
            {
                SeedInfos.Split('|').ToList().ConvertAll(x => SeedInfo.Parse(x)).ForEach(x => seedEndTime.Add(x.Pit, x));
            }

            if (!string.IsNullOrEmpty(ScoreReward))
            {
                scoreRewardList = ScoreReward.ToList('|');
            }
        }

        public string GetSeedInfo()
        {
            if (seedEndTime.Count == 0) return string.Empty;

            string info = string.Join("|", seedEndTime.Values.ToList().ConvertAll(x => x.ToString()));

            return info;
        }

        public string GetScoreRewardInfo()
        {
            if (scoreRewardList.Count == 0) return string.Empty;

            string info = string.Join("|", scoreRewardList);

            return info;
        }
    }
}
