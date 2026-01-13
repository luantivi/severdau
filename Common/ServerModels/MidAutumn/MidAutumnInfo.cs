using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class MidAutumnInfo
    {
        public int Score { get; set; }
        public int CurDiscount { get; set; }
        public bool FreeUsed { get; set; }
        public int CurSpecialDiscountRatio { get; set; }
        public List<int> ScoreRewards { get; set; }
        public Dictionary<int, int> ItemExchangeCounts { get; set; }

        public MidAutumnInfo()
        {
            ScoreRewards = new List<int>();
            ItemExchangeCounts = new Dictionary<int, int>();
        }

        public void Clear()
        {
            Score = 0;
            CurDiscount = 0;
            FreeUsed = false;
            ScoreRewards.Clear();
            ItemExchangeCounts.Clear();
            CurSpecialDiscountRatio = 0;
        }
    }
}
