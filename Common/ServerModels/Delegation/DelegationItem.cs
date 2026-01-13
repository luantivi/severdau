using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DelegationItem
    {
        public int Id { get; set; }
        public int Name { get; set; }
        public int State { get; set; }
        public List<int> HeroList { get; set; }
        public DateTime EndTime { get; set; }
    }
}
