using System;

namespace ServerModels
{
    public class IslandChallengeDBInfo
    {
        public int Period { get; set; }
        public int NodeId { get; set; }
        public int TaskId { get; set; }
        public int BattlePower { get; set; }
        public int HeroLevel { get; set; }
        public DateTime StartTime { get; set; }
        public string NodeTaskInfo { get; set; }
        public string RewardList { get; set; }
        public string DeadHeroList { get; set; }//死亡hero
        public string ShopList { get; set; }//商品购买列表
        public string HeroPos { get; set; }//hero布阵
        public string HeroHp { get; set; }//heroHp
        public int ReviveCount { get; set; }
        public string SkillEnergy { get; set; }//hero技能能量
        public string SoulBoneList { get; set; }//魂骨信息
        public string WinInfo { get; set; }//胜场信息
        public bool NodeRewarded { get; set; }//获胜节点是否领奖

    }
}
