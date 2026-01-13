using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ReviveModel
    {
        public int ID;
        public int Cost;
        public int Limit;
        public List<int> Time = new List<int>();
        public bool CanHome;
        public bool CanEntrance;
        public bool CanImmediately;
    }
    
}
