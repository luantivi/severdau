using CommonUtility;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class PlayerRankBaseInfo
    {
        public int Uid { get; set; }
        public int Rank { get; set; }
        //public int HistoryRank { get; set; }
        public bool IsRobot { get; set; }

        public string Name = string.Empty;
        public int Level { get; set; }
        public int Sex { get; set; }
        public int HeroId { get; set; }
        public long BattlePower { get; set; }                         // 战力
        public int DefensivePower { get; set; }                         // 战力
        public int LadderLevel { get; set; }                            // 段位
        public int Index { get; set; }                                   //挑战者位置

        public List<int> Defensive = new List<int>();						// 防守阵容
        public List<int> DefPoses = new List<int>();
        public List<int> HeroGod = new List<int>();
        public List<RobotHeroInfo> HeroInfos = new List<RobotHeroInfo>();
        public DateTime UpdateTime { get; set; }
        public int Icon { get; set; } //头像
        public int IconFrame { get; set; } //头像框
        public bool ShowDIYIcon { get; set; } //显示自定义头像

        public int ShowValue { get; set; } //对战结果
        public int GodType { get; set; } //成神后的形象

        public Dictionary<int, int> NatureValues = new Dictionary<int, int>();
        public Dictionary<int, int> NatureRatios = new Dictionary<int, int>();

        public RobotPetInfo PetInfo = null;
        //public int DefensivePetId { get;set; }

        public PlayerRankBaseInfo() { }

        public void SetDefensive(string defensiveStr)
        {
            if (!string.IsNullOrEmpty(defensiveStr))
            {
                string[] defensive = StringSplit.GetArray("|", defensiveStr);
                foreach (var hero in defensive)
                {
                    Defensive.Add(int.Parse(hero.Split(':')[0]));
                    DefPoses.Add(int.Parse(hero.Split(':')[1]));
                }
            }
        }
        
        public virtual long GetBattlePower()
        {
            long battlePower = HeroInfos.Sum(x => (long)x.BattlePower);
            return battlePower;
        }
    }
    public class PlayerCrossFightInfo: PlayerRankBaseInfo
    {
        public ChallengeIntoType Type { get; set; }
        public int CrossLevel { get; set; }
        public int CrossStar { get; set; }
        public int MainId { get; set; }
        public int FinalsResult { get; set; } //对战结果


        public int TimingId { get; set; }
        public int GroupId { get; set; }
        public int TeamId { get; set; }
        public int FightId { get; set; }

        public int DungeonId { get; set; }
        public bool AddBuff { get; set; }
        public ulong Hp { get; set; }
        public ulong MaxHp { get; set; }

        public Dictionary<int, int> HeroIndex = new Dictionary<int, int>();

        public Dictionary<int, Dictionary<int, RobotHeroInfo>> HeroQueue = new Dictionary<int, Dictionary<int, RobotHeroInfo>>();

        public void AddHero(RobotHeroInfo hero, int posId, int queue)
        {
            Dictionary<int, RobotHeroInfo> dic;
            if (HeroQueue.TryGetValue(queue, out dic))
            {
                dic[posId] = hero;
            }
            else
            {
                dic = new Dictionary<int, RobotHeroInfo>();
                dic[posId] = hero;
                HeroQueue[queue] = dic;
            }
        }

        public override long GetBattlePower()
        {
            long battlePower = HeroQueue.Select(x => x.Value.Values.Sum(info => (long)info.BattlePower)).ToList().Sum();
            return battlePower;
        }
    }

    public class PlayerCampFightInfo : PlayerRankBaseInfo
    {
        public int Camp { get; set; }
        public int FortId { get; set; }
        public int DungeonIndex { get; set; }
        public int DungeonId { get; set; } //对战结果


        public int InspireCamp { get; set; }
        public int InspireDValue { get; set; }
        public int FortCamp { get; set; }
        public int DefenderUid { get; set; }

        public Dictionary<int, long> AddNature = new Dictionary<int, long>();

        public void AddHero(RobotHeroInfo hero)
        {
            HeroInfos.Add(hero);
        }
    }
    //public class ArenaChallengerInfo
    //{
    //    public int EquipIndex { get; set; }
    //    public HeroInfo Info { get; set; }

    //    //用于初始化所使用的魂环相关内容
    //    public SortedDictionary<int, int> soulRingPosLevel = new SortedDictionary<int, int>();
    //    public SortedDictionary<int, int> soulRingPosSpec = new SortedDictionary<int, int>();
    //}
}
