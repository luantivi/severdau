namespace ServerModels
{

    public class CrossBattleManagerInfo
    {
        private int rank = 0;

        private int historyMaxRank = 0;

        private int level = 1;

        private int star = 0;

        private int timeKey = 0;

        private int historyMaxStar = 0;

        private int fightTotal = 0;

        private int winTotal = 0;

        private int winStreak = 0;

        private int historyWinStreak = 0;

        //private List<int> defensiveHeros = new List<int>();
        private int serverReward = 0;

        private int activeReward = 0;

        private int preliminaryReward = 0;

        private int dailyFight = 0;

        private int seasonFight = 0;

        private int battleTeam = 0;

        /// <summary>
        /// 排名
        /// </summary>
        public int Rank
        {
            get
            {
                return rank;
            }

            set
            {
                rank = value;
            }
        }
        /// <summary>
        /// 历史最高排名
        /// </summary>
        public int HistoryMaxRank
        {
            get
            {
                return historyMaxRank;
            }

            set
            {
                historyMaxRank = value;
            }
        }
        /// <summary>
        /// 段位
        /// </summary>
        public int Level
        {
            get
            {
                return level;
            }

            set
            {
                level = value;
            }
        }
        /// <summary>
        /// 星星
        /// </summary>
        public int Star
        {
            get
            {
                return star;
            }

            set
            {
                star = value;
            }
        }
        /// <summary>
        /// 历史最高星星
        /// </summary>
        public int HistoryMaxStar
        {
            get
            {
                return historyMaxStar;
            }

            set
            {
                historyMaxStar = value;
            }
        }
        /// <summary>
        /// 总战斗数
        /// </summary>
        public int FightTotal
        {
            get
            {
                return fightTotal;
            }

            set
            {
                fightTotal = value;
            }
        }
        /// <summary>
        /// 总赢数
        /// </summary>
        public int WinTotal
        {
            get
            {
                return winTotal;
            }

            set
            {
                winTotal = value;
            }
        }
        /// <summary>
        /// 连胜数
        /// </summary>
        public int WinStreak
        {
            get
            {
                return winStreak;
            }

            set
            {
                winStreak = value;
            }
        }
        /// <summary>
        /// 最高连胜数
        /// </summary>
        public int HistoryWinStreak
        {
            get
            {
                return historyWinStreak;
            }

            set
            {
                historyWinStreak = value;
            }
        }
        ///// <summary>
        ///// 防守阵容
        ///// </summary>
        //public List<int> DefensiveHeros
        //{
        //    get
        //    {
        //        return defensiveHeros;
        //    }

        //    set
        //    {
        //        defensiveHeros = value;
        //    }
        //}

        //public SortedDictionary<int, int> HeroPos = new SortedDictionary<int, int>();
        /// <summary>
        /// 活跃奖励
        /// </summary>
        public int ServerReward
        {
            get
            {
                return serverReward;
            }

            set
            {
                serverReward = value;
            }
        }
        /// <summary>
        /// 活跃奖励
        /// </summary>
        public int ActiveReward
        {
            get
            {
                return activeReward;
            }

            set
            {
                activeReward = value;
            }
        }
        /// <summary>
        /// 海选奖励
        /// </summary>
        public int PreliminaryReward
        {
            get
            {
                return preliminaryReward;
            }

            set
            {
                preliminaryReward = value;
            }
        }
        /// <summary>
        /// 每日战斗次数
        /// </summary>
        public int DailyFight
        {
            get
            {
                return dailyFight;
            }

            set
            {
                dailyFight = value;
            }
        }
        /// <summary>
        /// 赛季战斗次数
        /// </summary>
        public int SeasonFight
        {
            get
            {
                return seasonFight;
            }

            set
            {
                seasonFight = value;
            }
        }
        /// <summary>
        /// 现在是总决赛排名
        /// </summary>
        public int LastFinalsRank
        {
            get
            {
                return timeKey;
            }

            set
            {
                timeKey = value;
            }
        }

        public int BattleTeam
        {
            get
            {
                return battleTeam;
            }

            set
            {
                battleTeam = value;
            }
        }
    }
}
