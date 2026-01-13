using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DaysRechargeInfo
    {
        public int Uid { get; set; }
        public List<int> RechargeId { get; set; }

        public void Reset()
        {
            RechargeId?.Clear();
        }
    }
}
