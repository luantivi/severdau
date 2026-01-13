using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CarnivalBossInfo
    {
        public int Level { get; set; }
        public double Degree { get; set; }
        public int GotRankReward { get; set; }

        public List<int> RewardedDegreeList = new List<int>();
    }
}
