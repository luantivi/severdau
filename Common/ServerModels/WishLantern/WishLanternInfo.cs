using System.Collections.Generic;

namespace ServerModels
{
    public class WishLanternInfo
    {
        public int Uid { get; set; }
        public int BoxIndex { get; set; }
        public int ResetCount { get; set; }
        public List<int> LanternIndex { get; set; }
        public List<int> RewardBoxIndex { get; set; }
    }
}
