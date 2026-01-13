using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ArenaRobotInfo : BaseRobotInfo
    {
        public int LadderLevel { get; set; }
        public int DefensiveRobot1 { get; set; }
        public int DefensiveRobot2 { get; set; }
        public int DefensiveRobot3 { get; set; }
        public int DefensiveRobot4 { get; set; }

        public int DefPos0 { get; set; }

        public int DefPos1 { get; set; }
        public int DefPos2 { get; set; }
        public int DefPos3 { get; set; }
        public int DefPos4 { get; set; }

        public List<int> Defensives = new List<int>();
        public List<int> DefensivesPos = new List<int>();

        public void CheckDef()
        {
            DefensivesPos.Add(DefPos0);
            DefensivesPos.Add(DefPos1);
            DefensivesPos.Add(DefPos2);
            DefensivesPos.Add(DefPos3);
            DefensivesPos.Add(DefPos4);

            Defensives.Add(RobotId);
            Defensives.Add(DefensiveRobot1);
            Defensives.Add(DefensiveRobot2);
            Defensives.Add(DefensiveRobot3);
            Defensives.Add(DefensiveRobot4);

            if (Defensives.Distinct().Count() != Defensives.Count())
            {
                Logger.Log.Warn($"check arenaRobotInfo for Id {Id}");
            }

            if (DefensivesPos.Distinct().Count() != DefensivesPos.Count())
            {
                Logger.Log.Warn($"check arenaRobotInfo pos for Id {Id}");
            }
        }


    }
}
