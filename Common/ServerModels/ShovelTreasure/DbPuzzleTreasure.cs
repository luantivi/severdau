using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DbPuzzleTreasure
    {
        public int Type { get; set; }
        public bool NeedRefresh { get; set; }
        public string PuzzeInfo { get; set; }
    }
}
