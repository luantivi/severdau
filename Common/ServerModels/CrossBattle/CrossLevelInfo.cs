using System;
using System.Collections.Generic;
using DataProperty;

namespace ServerModels
{
    public class CrossLevelInfo
    {
        public int Level { get; set; }
        public int LimitStar { get; set; }
        public int AddStar { get; set; }
        public int ResetStar { get; set; }
        public int MinNum { get; private set; }
        public string ActiveReward { get; set; }
        public string PreliminaryReward { get; set; }
        public string WinReward { get; }
        public int WinRewardDrop { get; private set; }

        public Dictionary<int, int> CheckRange = new Dictionary<int, int>();
        public CrossLevelInfo(Data data)
        {
            Level = data.ID;
            LimitStar = data.GetInt("LimitStar");
            AddStar = data.GetInt("AddStar");
            ResetStar = data.GetInt("ResetStar");
            MinNum = data.GetInt("MinNum");
            ActiveReward = data.GetString("ActiveReward");
            PreliminaryReward = data.GetString("PreliminaryReward");
            WinReward = data.GetString("WinReward");
            WinRewardDrop = data.GetInt("WinRewardDrop");

            LoadCheckRange(data.GetString("CheckRange"));
        }

        public void LoadCheckRange(string paramString)
        {
            string[] param = paramString.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in param)
            {
                string[] split = item.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                if (split.Length > 1)
                {
                    CheckRange[int.Parse(split[0])] = int.Parse(split[1]);
                }
            }
        }
    }
}
