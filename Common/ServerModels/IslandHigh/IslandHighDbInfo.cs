using System.Collections.Generic;
using CommonUtility;

namespace ServerModels
{
    public class IslandHighDbInfo
    {
        /// <summary>
        /// 登高当前所在格子
        /// </summary>
        public int GridIndex { get; set; }

        public List<int> StageRewardList { get; set; }
        public List<int> TotalRewardList { get; set; }

        public IslandHighDbInfo()
        {
        }

        public IslandHighDbInfo(int index, string stageReward, string totalReward)
        {
            GridIndex = index;
            StageRewardList = stageReward.ToList('|');
            TotalRewardList = totalReward.ToList('|');
        }

        public void Reset()
        {
            GridIndex = 1;
            StageRewardList.Clear();
            TotalRewardList.Clear();
        }
    }
}
