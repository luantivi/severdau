using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class RobotGroups
    {
        public int Level { get; set; }

        public List<int> HardGrooupList = new List<int>();

        public List<int> SimpleGrooupList = new List<int>();

        public List<int> InfoList = new List<int>();

        public bool UseSimple { get; set; }

        public bool UseHard { get; set; }
    }

    public class RobotGroup
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int FaceIcon { get; set; }
        public int FaceFrame { get; set; }

        public List<RobotMember> Heros = new List<RobotMember>();

        public List<RobotMember> Skills = new List<RobotMember>();

        public List<RobotMember> BackHeros = new List<RobotMember>();

        public List<RobotConfigCallHero> ConfigCallHeros = new List<RobotConfigCallHero>();

        public string AIPolicy = string.Empty;

        public int Head { get; set; }
        public int Body { get; set; }

        private List<int> fashionIds = new List<int>();
        public List<int> FashionIds
        {
            get
            {
                return fashionIds;
            }

            set
            {
                fashionIds = value;
            }
        }
        //public int PieceId { get; set; }
    }

    public class RobotMember
    {
        public int Id { get; set; }
        public string Quality { get; set; }
    }

    public class RobotConfigCallHero
    {
        public int Id;
        public float PosX;
        public float PosY;
    }

    public class RobotGroupInfo
    {
        private Dictionary<int, RobotHeroInfo> heros = new Dictionary<int, RobotHeroInfo>();
    }

    public class RobotHeroInfo
    {
        public int Id;
        public int HeroId;
        public int Level;
        public int BattlePower;
        public int AwakenLevel;
        public int StepsLevel;
        public int SoulSkillLevel;
        public int EquipIndex;
        public int HeroPos;
        public Dictionary<NatureType, long> NatureList = new Dictionary<NatureType, long>();

        //public int PRO_MAX_HP;
        //public int PRO_ATK;
        //public int PRO_DEF;
        //public int PRO_HIT;
        //public int PRO_FLEE;
        //public int PRO_CRI;
        //public int PRO_RES;
        //public int PRO_IMP;
        //public int PRO_ARM;
        public Int64 PRO_HP;

        public string SoulRings = "";
        public string SoulBones = "";
        public string HiddenWeapon = "";
        public string Equipment { get; set; }
        ////主角使用的
        public bool IsMainHero = false;
        public string Name = "robot";
        public int Sex = 1;
        public int CurTitleId = 1;
        public int GodType = 0;

        public RobotHeroInfo() { }
        public RobotHeroInfo(Data data)
        {
            Id = data.ID;
            Level = data.GetInt("Level");
            AwakenLevel = data.GetInt("AwakenLevel");
            StepsLevel = data.GetInt("StepsLevel");
            HeroId = data.GetInt("HeroId");
            SoulSkillLevel = data.GetInt("SoulSkillLevel");
            BattlePower = data.GetInt("BattlePower");
            SoulRings = data.GetString("SoulRings");
            SoulBones = data.GetString("SoulBones");
            foreach (NatureType item in Enum.GetValues(typeof(NatureType)))
            {
                Property property = data.Get(item.ToString());
                if (property != null)
                {
                    NatureList[item] = property.GetInt();
                }
            }
        }
    }

    public class RobotPetInfo
    {
        public int Id;
        public int Level;
        public int Aptitude;
        public int BreakLevel;
        public float Shape;

        public Dictionary<NatureType, long> NatureList = new Dictionary<NatureType, long>();
        public Int64 PRO_HP;
    }
}
