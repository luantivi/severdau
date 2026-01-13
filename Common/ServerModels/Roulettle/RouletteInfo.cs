using System.Collections.Generic;

namespace ServerModels
{
    public class RouletteInfo
    {
        public int Score { get; set; }
        public List<int> IdList { get; set; }
        public List<int> RewardList { get; set; }

        public void Reset()
        {
            Score = 0;
            IdList?.Clear();
            RewardList?.Clear();
        }
    }
}
