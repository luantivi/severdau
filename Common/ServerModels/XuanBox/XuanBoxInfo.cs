using System.Collections.Generic;

namespace ServerModels
{
    public class  XuanBoxInfo
    {
        public int Lucky { get; set; }
        public int LuckySum { get; set; }
        public List<int> RewardList { get; set; }

        public void Reset()
        {
            Lucky = 0;
            LuckySum = 0;
            RewardList?.Clear();
        }
    }
}