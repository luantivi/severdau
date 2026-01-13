using System;

namespace ServerModels
{
    public class TowerDBInfo
    {
        public int Period { get; set; }
        public int NodeId { get; set; }
        public int TaskId { get; set; }
        public int BattlePower { get; set; }
        public int HeroLevel { get; set; }
        public DateTime StartTime { get; set; }
        public string NodeTaskInfo { get; set; }
        public string RewardList { get; set; }
        public string BuffListList { get; set; }//buff
        public string DeadHeroList { get; set; }//死亡hero
        public string ShopList { get; set; }//商品购买列表
        public string HeroPos { get; set; }//hero布阵
        public string HeroHp { get; set; }//heroHp
        public string MonsterHP { get; set; }//monsterHp
        public int ReviveCount { get; set; }
        public string SkillEnergy { get; set; }//hero技能能量
        public string SoulBoneList { get; set; }//魂骨信息

    }
}
