using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class TipOffInfo
    {      
        public int Id { get; set; }
        public int ServerId { get; set; }
        public string Name { get; set; }
        public int DestUid { get; set; }
        public string DestName { get; set; }
        public int Type { get; set; }
              
        public string Content { get; set; }
        public string Description { get; set; }
        public string Time { get; set; }
    }

    public class TipOffStateInfo
    {
        public int Unvoice { get; set; }
        public int Freeze { get; set; }
        public int IgnoreState { get; set; }
    }
}
