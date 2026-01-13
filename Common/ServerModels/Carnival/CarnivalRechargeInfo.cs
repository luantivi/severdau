using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CarnivalRechargeInfo
    {
        public float AccumulatePrice { get; set; }
        public List<int> RechargeRewards = new List<int>();
    }   
}
