using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class IslandHighGiftInfo
    {
        public int SubType { get; set; }
        public List<int> RechargeIdList = new List<int>();
    }
}
