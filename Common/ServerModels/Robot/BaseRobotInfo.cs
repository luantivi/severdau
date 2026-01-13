using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class BaseRobotInfo
    {
        public int RankMin { get; set; }
        public int RankMax { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public int Camp { get; set; }
        public int Level { get; set; }
        public int Icon { get; set; }
        public int IconFrame { get; set; }
        public int BattlePower { get; set; }
        public int HeroId { get; set; }
        public int RobotId { get; set; }
    }
}
