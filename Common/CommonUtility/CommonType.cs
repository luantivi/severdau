using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    public enum JobType
    {
        None = 0,
        SingleAttack = 1,
        Tank = 2,
        /// <summary>
        /// 辅助系
        /// </summary>
        Support = 3,
        /// <summary>
        /// 控制系
        /// </summary>
        Control = 4,
        GroupAttack = 5,
    }

    public enum DamageType
    {
        Normal,     // 普通攻击
        Skill,      // 技能伤害
        Splash,     // 溅射伤害
        Bleed,      // 流血伤害
        Poison,     // 中毒伤害
        Burn,       // 燃烧伤害
        Cure,       // 治疗 特殊处理 对应的伤害值为负 表示加血
        Body,       // 武魂真身下的攻击
        MixSKill,   // 融合技伤害
        Time, //一段时间后死亡
        Thorns, //反伤
        Extra   //额外追加伤害
    }

    public enum wNumAndQQShowType
    {
        All = 0,
        OnlyFriend =1,
    }


    public enum BattleResult
    {
        Win = 1,
        Fail = 2,
        Tie = 3
    }

    public enum FashionType
    {
        Other =0,
        Weapon = 1,
        Head = 2,
        Face = 3,
        Clothes = 4,
        Back = 5
    }

    public static class SkillCastRangeType
    {
        public const string None = "";
        public const string BigSquare = "big_square";
        public const string SmallSquareUpstairs = "small_square_upstairs";
        public const string SmallSquare = "small_square";
    }
}
