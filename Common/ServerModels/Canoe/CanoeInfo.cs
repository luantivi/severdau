using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CanoeInfo
    {
        public int CurDistance { get; set; }
        public int Score { get; set; }
        public int TrainCount { get; set; }
        public List<int> MatchRewards = new List<int>();
        public int NpcDistance { get; set; }

        private bool hasCost = false;
        public bool HasCost
        {
            get { return hasCost; }
            set { hasCost = value; }
        }
    }
}
