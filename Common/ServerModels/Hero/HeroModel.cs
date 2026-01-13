using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System.Collections.Generic;
using System.Linq;

namespace ServerModels
{

    public class HeroDataModel
    {
        MonsterHeroModel monsterHero;

        public HeroModel hero { get; private set; } 

        public bool IsHeroModleNull()
        {
            return hero == null;
        }

        public int HeroId { get { return hero.Id; } }
        public int MonsterHeroId { get { return monsterHero.Id; } }

        public float TransmitDistance { get { return hero.TransmitDistance; } }
        public float WalkRange { get { return hero.WalkRange; } }
        public float FollowDistance { get { return hero.FollowDistance; } }
        public float Radius { get { return hero.Radius; } }
        public float HateRatio { get { return hero.HateRatio; } }

        public long PRO_RUN_IN_BATTLE { get { return hero.PRO_RUN_IN_BATTLE; } }

        public List<int> Skills { get { return hero.Skills; } }

        public int JobType { get { return  hero.Job; } }

        public float HateRange { get { return hero.HateRange; } }
        public float HateRefreshTime { get { return hero.HateRefreshTime; } }

        public float DeadDelay { get { return hero.DeadDelay; } }

        public List<int> Triggers { get { return hero.Triggers; } }

        public void InitHeroModel(HeroModel hero)
        {
            this.hero = hero;
        }

        public void InitMonsterHeroModel(MonsterHeroModel monsterHero)
        {
            this.monsterHero = monsterHero;
        }
    }

    public class HeroModel
    {
        public int Id
        { get; private set; }
        public int Job
        { get; private set; }
        public int Quality
        { get; private set; }

        public float Radius
        { get; private set; }

        public float WalkRange
        { get; private set; }

        public float TransmitDistance
        { get; private set; }

        public float FollowDistance
        { get; private set; }

        public float HateRange
        { get; private set; }

        public float HateRatio
        { get; private set; }

        public float HateRefreshTime
        { get; private set; }

        public List<int> Skills
        { get; private set; }

        public List<int> Triggers
        { get; private set; }

        public int PRO_RUN_IN_BATTLE
        { get; private set; }
        public int PRO_RUN_OUT_BATTLE
        { get; private set; }

        public int CollisionPriority
        { get; private set; }

        public Dictionary<int, int> DefaultSoulRings
        { get; private set; }

        public WuhunState DefaultSoulRingState
        { get; private set; }

        public float DeadDelay
        { get; private set; }
        public int HeroFragment
        { get; private set; }
        public int ResolveNum { get; private set; }

        public int InitLevel { get; set; }
        public int AwakenLevel { get; set; }
        public int HeroGodFragment { get; private set; }
        public List<int> UpSteps { get; private set; }

        public List<int> StepSpecial { get;set;}
        public List<float> StepBattlePowerFactor { get;set;}

        public HeroModel(Data data)
        {
            Id = data.ID;
            Job =data.GetInt("Job");
            Quality = data.GetInt("Quality");
            Radius = data.GetFloat("Radius");
            WalkRange = data.GetFloat("WalkRange");
            TransmitDistance = data.GetFloat("TransmitDistance");
            FollowDistance = data.GetFloat("FollowDistance");

            HateRange = data.GetFloat("HateRange");
            HateRatio = data.GetFloat("HateRatio");
            HateRefreshTime = data.GetFloat("HateRefreshTime");
            PRO_RUN_IN_BATTLE = data.GetInt("PRO_RUN_IN_BATTLE");
            PRO_RUN_OUT_BATTLE = data.GetInt("PRO_RUN_OUT_BATTLE");
            CollisionPriority = data.GetInt("CollisionPriority");
            DeadDelay = data.GetFloat("DeadDelay");
            HeroFragment = data.GetInt("HeroFragment");
            ResolveNum = data.GetInt("ResolveNum");

            InitLevel = data.GetInt("InitLevel");
            AwakenLevel = data.GetInt("InitAwakenLevel");
            StepSpecial = data.GetString("StepSpecial").Split('|').ToList().ConvertAll(x=>int.Parse(x));
            StepBattlePowerFactor = data.GetString("StepBattlePowerFactor").Split('|').ToList().ConvertAll(x=>float.Parse(x));
            HeroGodFragment = data.GetInt("HeroGodFragment");

            UpSteps = new List<int>();
            string[] upSteps = data.GetString("UpSteps").Split('|');
            foreach (var str in upSteps)
            {
                int num;
                if (int.TryParse(str, out num))
                {
                    UpSteps.Add(num);
                }
            }


            Skills = new List<int>();
            string[] skillStrs = data.GetString("Skills").Split('|');
            foreach (var str in skillStrs)
            {
                int skillId;
                if (int.TryParse(str, out skillId))
                {
                    Skills.Add(skillId);
                }
            }

            Triggers = new List<int>();
            string[] triggerStrs = data.GetString("Triggers").Split('|');
            foreach (var str in triggerStrs)
            {
                int triggerId;
                if (int.TryParse(str, out triggerId))
                {
                    Triggers.Add(triggerId);
                }
            }

            DefaultSoulRings = new Dictionary<int, int>();
            if (!string.IsNullOrEmpty(data.GetString("DefaultSoulRing")))
            {
                string[] temp = data.GetString("DefaultSoulRing").Split('-');
                string[] soulRingStrs = temp[0].Split('|');// data.GetString("DefaultSoulRing").Split('|');
                foreach (var str in soulRingStrs)
                {
                    string[] paramStr = str.Split(':');
                    int soulRingId;
                    int year;
                    if (int.TryParse(paramStr[0], out soulRingId) && int.TryParse(paramStr[1], out year))
                    {
                        DefaultSoulRings.Add(soulRingId, year);
                    }
                }
                string[] stateStr = temp[1].Split(':');
                switch (stateStr[1])
                {
                    case "Normal":
                        DefaultSoulRingState = WuhunState.Normal;
                        break;
                    //case "WaitAbsorb":
                    //    DefaultSoulRingState = WuhunState.WaitAbsorb;
                    //    break;
                    case "WaitAwaken":
                        DefaultSoulRingState = WuhunState.WaitAwaken;
                        break;
                    default:
                        DefaultSoulRingState = WuhunState.Normal;
                        break;
                }
            }
        }
    }
}
