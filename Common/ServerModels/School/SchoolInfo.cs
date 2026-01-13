using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels.School
{
    public class SchoolInfo
    {
        public int Uid { get; set; }
        public int SchoolId { get; set; }
        public int PoolLevel { get; set; }
        public int PoolItemId { get; set; }
        public DateTime BuffStartTime { get; set; }
        public bool RandomSchoolReward { get; set; }
    }
}
