using System.Collections.Generic;

namespace ServerModels
{
    public class TridentDbInfo
    {
        public int Tier { get; set; }
        public int PullTotalNum { get; set; }
        public List<int> GotRewardList { get; set; }
        public bool IsTierReward { get; set; }
        public List<int> TotalGotRewardList { get; set; }
        public int ShovelNum { get; set; }

        public void Reset()
        {
            Tier = 1;
            PullTotalNum = 0;
            GotRewardList.Clear();
            TotalGotRewardList.Clear();
            IsTierReward = false;
            ShovelNum = 0;
        }

    }
}
