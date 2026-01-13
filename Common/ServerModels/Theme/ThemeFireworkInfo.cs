using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ThemeFireworkInfo
    {
        public int Score { get; set; }
        public int HighestUseCount { get; set; }
        public List<int> ScoreRewards { get; set; }
        public List<int> HighestUseCountRewards { get; set; }

        public ThemeFireworkInfo()
        {
            ScoreRewards = new List<int>();
            HighestUseCountRewards = new List<int>();
        }

        public void Clear()
        {
            Score = 0;
            HighestUseCount = 0;
            ScoreRewards.Clear();
            HighestUseCountRewards.Clear();
        }
    }
}
