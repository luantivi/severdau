using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class LimitData
    {
        public int Id { get; set; }
        public LimitType Type { get; set; }
        public int Level { get; set; }
        //public int LadderLevel { get; set; }
        //public int Story { get; set; }
        //public int TaskId { get; set; }
        public List<int> TaskIds = new List<int>();

        public List<int> BranchTaskIds = new List<int>();

        //public List<int> HeroIds = new List<int>();
    }
}
