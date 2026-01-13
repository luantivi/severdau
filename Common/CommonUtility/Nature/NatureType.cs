using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    /// <summary>
    /// 属性类型
    /// </summary>
    public enum NatureType
    {   
        /// <summary>
        /// 成长值
        /// </summary>
        PRO_GRO_VAL = 0,
        /// <summary>
        /// 力量
        /// </summary>
        PRO_POW = 1,
        /// <summary>
        /// 体质
        /// </summary>
        PRO_CON = 4,
        /// <summary>
        /// 爆发
        /// </summary>
        PRO_EXP = 7,
        /// <summary>
        /// 敏捷
        /// </summary>
        PRO_AGI = 10,
        /// <summary>
        /// 最大生命
        /// </summary>
        PRO_MAX_HP = 13,
        /// <summary>
        /// 攻击
        /// </summary>
        PRO_ATK = 16,
        /// <summary>
        /// 防御
        /// </summary>
        PRO_DEF = 19,
        /// <summary>
        /// 命中
        /// </summary>
        PRO_HIT = 22,
        /// <summary>
        /// 闪避
        /// </summary>
        PRO_FLEE = 25,
        /// <summary>
        /// 暴击
        /// </summary>
        PRO_CRI = 28,
        /// <summary>
        /// 暴抗
        /// </summary>
        PRO_RES = 31,
        /// <summary>
        /// 穿刺
        /// </summary>
        PRO_IMP = 34,
        /// <summary>
        /// 护甲
        /// </summary>
        PRO_ARM = 37,
        /// <summary>
        /// 移动速度
        /// </summary>
        PRO_SPD = 43,
        /// <summary>
        /// 攻击速度
        /// </summary>
        PRO_ASPD = 44,
        /// <summary>
        /// 当前生命
        /// </summary>
        PRO_HP = 45,
        /// <summary>
        /// 普攻伤害加成
        /// </summary>
        PRO_ADAM = 48,
        /// <summary>
        /// 技能伤害加成
        /// </summary>
        PRO_SDAM = 51,
        /// <summary>
        /// 最终伤害加成
        /// </summary>
        PRO_DAM = 54,
        /// <summary>
        /// 反伤比
        /// </summary>
        PRO_RFLCTDAM = 58,
        /// <summary>
        /// 暴击倍率
        /// </summary>
        PRO_MUL_CRI = 61,      
        /// <summary>
        /// 护盾最大血量
        /// </summary>
        PRO_SHIELD_MAX_HP = 62,
        /// <summary>
        /// 护盾血量
        /// </summary>
        PRO_SHIELD_HP = 63,

        /// <summary>
        /// 减伤百分比属性 减伤后的 damage = damage * (10000 - value) * 0.0001
        /// </summary>
        PRO_RDC_DMG_RATIO = 64,

        /// <summary>
        /// 技能伤害闪避概率 
        /// </summary>
        PRO_FLEE_SKL = 65, 

        /// <summary>
        /// 对在燃烧状态下的对象 InBuffState(BuffType.Burn) 伤害加成
        /// damage = damage * (1 + value * 0.0001);
        /// </summary>
        PRO_BURN_MORE = 66, 

        /// <summary>
        /// 技能目标被控情况下，伤害加成
        /// damage = damage * (1 + value * 0.0001)
        /// </summary>
        PRO_DAM_TO_CTR = 67,

        // 在战斗状态下的跑动速度
        PRO_RUN_IN_BATTLE = 68,

        // 在非战斗状态下的跑动速度
        PRO_RUN_OUT_BATTLE = 69,

        // 武魂真身下攻击伤害加成
        PRO_BDAM = 70,

        // 治疗加成 
        // cure = cure * (1 + value * 0.0001)
        PRO_CURE = 71, 

        // 收到技能伤害衰减
        PRO_DEF_SDAM = 72,

        // 收到普攻伤害衰减
        PRO_DEF_ADAM = 73,

        // 抵抗眩晕
        PRO_REFUSE_DIZZY = 74,

        // 抵抗沉默
        PRO_REFUSE_SILENT = 75,

        // 抵抗定身
        PRO_REFUSE_FIXED = 76,

        // 抵抗缴械
        PRO_REFUSE_DISARM = 77,

        /// <summary>
        /// 易伤百分比属性 增伤后的 damage = damage * (10000 + value) * 0.0001
        /// </summary>
        PRO_ADD_DMG_RATIO = 78,

        /// <summary>
        /// 对在中毒状态下的对象伤害加成
        /// </summary>
        PRO_POISON_MORE = 79,

        /// <summary>
        /// 普攻伤害
        /// </summary>
        PRO_NORMAL_ATK = 80,

        /// <summary>
        /// 单次最终伤害加成
        /// </summary>
        PRO_ADD_DMG_ONCE = 81,

        /// <summary>
        /// 最终闪避概率
        /// </summary>
        PRO_FLEE_FIN_RATIO = 82,

        /// <summary>
        /// 被治疗效果提升状态下的对象 InBuffState(BuffType.BeCuredEnhance) 治疗加成
        /// cure = cure * (1 + value * 0.0001);
        /// </summary>
        PRO_BECURED_ENHANCE = 83,

        /// <summary>
        /// 减伤固定值属性 减伤后的 damage = damage - value
        /// </summary>
        PRO_RDC_DMG = 84,

        /// <summary>
        /// 易伤固定值属性 增伤后的 damage = damage + value
        /// </summary>
        PRO_ADD_DMG = 85,

        /// <summary>
        /// 暴击概率
        /// </summary>
        PRO_CRI_RATE = 86,

        /// <summary>
        /// 单次治疗效果加成(caster)
        /// </summary>
        PRO_CURE_ENHANCE_ONCE = 87,

        /// <summary>
        /// 被控情况下，伤害加成
        /// damage = damage * (1 + value * 0.0001)
        /// </summary>
        PRO_DAM_IN_CTR = 88,

        /// <summary>
        /// 对在流血状态下的对象伤害加成
        /// </summary>
        PRO_BLEED_MORE = 89,

        /// <summary>
        /// 额外一次伤害
        /// </summary>
        PRO_EXTRA_DAMAGE_ONCE = 90,

        /// <summary>
        /// 单次固定值易伤
        /// </summary>
        PRO_FIXED_DAM_ONCE = 91,

        /// <summary>
        /// 治疗加成固定值
        /// </summary>
        PRP_CURE_ENHANCE_FIXED = 92,
        /// <summary>
        /// 治疗效果加成(caster)
        /// </summary>
        PRO_CURE_ENHANCE = 93,

        /// <summary>
        /// 受到额外伤害
        /// </summary>
        PRO_EXTRA_DAMAGE = 94,

        /// <summary>
        /// caster造成伤害增伤值 damage = damage + value
        /// </summary>
        PRO_ADD_DAMAGE_VALUE = 95,
        /// <summary>
        /// 对单攻职业造成额外伤害
        /// </summary>
        PRO_DO_JOB_DAMAGE_SINGLEATTACK = 96,
        /// <summary>
        /// 对坦克职业造成额外伤害
        /// </summary>
        PRO_DO_JOB_DAMAGE_TANK = 97,
        /// <summary>
        /// 对辅助职业造成额外伤害
        /// </summary>
        PRO_DO_JOB_DAMAGE_SUPPORT = 98,
        /// <summary>
        /// 对控制职业造成额外伤害
        /// </summary>
        PRO_DO_JOB_DAMAGE_CONTROL = 99,
        /// <summary>
        /// 对群攻职业造成额外伤害
        /// </summary>
        PRO_DO_JOB_DAMAGE_GROUPATTACK = 100,

        /// <summary>
        /// 自身燃烧伤害增加
        /// </summary>
        PRO_BURN_ADD_MORE = 101,
        /// <summary>
        /// 自身流血伤害增加
        /// </summary>
        PRO_BLEED_ADD_MORE = 102,
        /// <summary>
        /// 自身中毒伤害增加
        /// </summary>
        PRO_POISON_ADD_MORE = 103,
        /// <summary>
        /// 自身累计受到的伤害值
        /// </summary>
        PRO_TOTAL_DAMAGE = 104,
        /// <summary>
        /// 减少自身中毒伤害
        /// </summary>
        PRO_POISON_REDUCE = 105,
        
        /// <summary>
        /// caster造成伤害单词增伤，增伤值 damage = damage + value
        /// </summary>
        PRO_ADD_DAMAGE_VALUE_ONCE = 106,
        
        /// <summary>
        /// caster造成伤害单次增伤百分比，增伤值 damage = damage *(1+0.0001*value)
        /// </summary>
        PRO_ADD_DAMAGE_RATIO_ONCE = 107,

        /// <summary>
        /// 最终伤害单次加成
        /// </summary>
        PRO_DAM_ENHANCE_RATIO_ONCE = 108,
    }
}



