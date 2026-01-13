using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DivineLoveInfo
    {
        public int Type { get; set; }
        public int HeartNum { get; set; }

        public List<int> GotIndexList = new List<int>();

        public List<int> GotRewardList = new List<int>();

        public List<int> CumulateRewardList = new List<int>();

        public int RoundState { get; set; }

        public void ResetInfo()
        {
            HeartNum = 0;
            GotIndexList.Clear();
            GotRewardList.Clear();
            CumulateRewardList.Clear();
            RoundState = 0;
        }

        public void CloseRound()
        {
            RoundState = 0;
            GotIndexList.Clear();
            GotRewardList.Clear();
        }
    }
}
