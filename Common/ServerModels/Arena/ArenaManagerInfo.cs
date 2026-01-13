using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels.Arena
{

    public class ArenaManagerInfo
    {
        public int Rank { get; set; }
        public int HistoryMaxRank { get; set; }
        public int Level { get; set; }

        public int Score { get; set; }
        public int HistoryMaxScore { get; set; }

        public int FightTotal { get; set; }

        public int WinTotal { get; set; }

        public int WinStreak { get; set; }
        public int HistoryWinStreak { get; set; }

        public string FightTime { get; set; }

        public string DefensiveHeros { get; set; }

        public string LevelReward { get; set; }

        public string DailyRankReward { get; set; }

    }
}
