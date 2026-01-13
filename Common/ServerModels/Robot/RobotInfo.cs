using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    //public class RobotInfo
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }

    //    public int Uid { get; set; }

    //    public int Level { get; set; }

    //    public int FaceIcon { get; set; }

    //    public bool ShowFaceJpg { get; set; }

    //    public int Head { get; set; }
    //    public int Body { get; set; }
    //    public List<int> FashionIds
    //    {
    //        get
    //        {
    //            return fashionIds;
    //        }

    //        set
    //        {
    //            fashionIds = value;
    //        }
    //    }

    //    private List<int> fashionIds = new List<int>();

    //}

    public class TeamBattleRobotInfo
    {
        public int LevelMin { get; set; }
        public int LevelMax { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public int Camp { get; set; }
        public int Level { get; set; }
        public int Icon { get; set; }
        public int IconFrame { get; set; }
        public float NatureRatio { get; set; }
        public int CrossLevel { get; set; }
        public int CrossStar { get; set; }
        public int BattlePower { get; set; }
        public int HeroId { get; set; }
        public int RobotId { get; set; }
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

        public void CheckDef()
        {
            Defensives.Add(DefPos0);
            Defensives.Add(DefPos1);
            Defensives.Add(DefPos2);
            Defensives.Add(DefPos3);
            Defensives.Add(DefPos4);

            if (Defensives.Distinct().Count() != Defensives.Count())
            {
                Logger.Log.Warn($"check arenaRobotInfo for Id {Id}");
            }
        }
    }
}
