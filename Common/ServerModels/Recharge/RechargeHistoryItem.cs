using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels.Recharge
{
    public class RechargeHistoryItem
    {
        public long OrderId { get; set; }
        public int ProductId { get; set; }
        public float Money { get; set; }
        public string PayCurrency = string.Empty;
        public int State { get; set; }

        public string Time = string.Empty;
        public int Way { get; set; }
        public string OrderInfo = string.Empty;
        public int Num { get; set; }

        public int PayMode { get; set; }
    }
}
