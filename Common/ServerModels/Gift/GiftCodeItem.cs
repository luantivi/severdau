using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class GiftCodeItem
    {
        public int Id { get; set; }
        public int CodeMode { get; set; }
        public string SubCode { get; set; }
        public GiftCodeInfo CodeData { get; set; }
        public CommonGiftCode CommonCodeData { get; set; }
    }
}
