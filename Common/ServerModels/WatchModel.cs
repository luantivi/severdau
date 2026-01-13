using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class WatchModel
    {
        private Dictionary<int, DateTime> watchItems = new Dictionary<int, DateTime>();

        public Dictionary<int, DateTime> WatchItems
        {
            get { return watchItems; }
            set { watchItems = value; }
        }
    }
}
