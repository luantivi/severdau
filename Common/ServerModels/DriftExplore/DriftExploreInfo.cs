using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DriftExploreInfo
    {
        public int CurNum { get; set; }
        public bool Rewarded { get; set; }
        public DateTime RefreshTime { get; set; }
        public int Period { get; set; }

        public DriftExploreInfo()
        {
        }
    }
}
