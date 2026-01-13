using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    // buff叠加类型
    public enum BuffOverlayType
    {
        NoEffect = 1, // 有相同类型buff 则不起效
        ReplaceByType = 2, // 有相同类型buff，则先移除同类型buff，再起效
        Add = 3,        // 直接起效，与已有buff无关
        ReplaceById = 4, // 有同id的buff，则先移除同idbuff，再起效
        NotAddById = 5,//当有相同id，则不在添加
        PileById = 6,//相同id直接堆叠，结束之间按照最新buff的结束之间，当前可以叠加的buff类型 44，45，46，93，119，122
        ResetTimeById = 7,//有相同Id的buff充值该buff的事件
    }

    // 拒绝因相关buff叠加而导致自身被移除的强硬态度
    public enum BuffRefuseReplace
    {
        None = 0,
        RefuseByType = 1,
        RefuseById = 2,
        RefuseAll = 999,
    }

    //加buff时检测特殊条件，满足才加,不满足时自动移除
    public enum BuffSpecConType
    {
        None = 0,
        LessHpRate = 1,
        GreaterHpRate = 2,
    }

    // buff结束原因
    public enum BuffEndReason
    {
        Time = 1,   // 时间到
        Damage = 2, // 受到伤害 如护盾类型buff被打破
        Effect = 3,//生效后移除
    }

    // buff类型
    public enum BuffType
    {
        //用来占位，只是作为前端效果展示使用
        None = 0,

        //中毒	"敌方单位每隔一段时间，便掉血，持续一定时间至效果消失
        //伤害：m
        //时间：持续s秒"
        Poison = 1,

        //燃烧	"敌方单位每隔一段时间，便掉血，持续一定时间至效果消失
        //伤害：m
        //时间：持续s秒"
        Burn = 2,

        //流血	"敌方单位每隔一段时间，便掉血，持续一定时间至效果消失
        //伤害：m
        //时间：持续s秒"
        Bleed = 3,

        //增加流血伤害	"增加敌方在受到流血状态时每隔一段时间所受的伤害，持续一段时间后消失
        //伤害：m
        //时间：持续s秒"
        BleedMore = 4,

        //持续治疗	"持续回复血量一段时间
        //范围：以自身为圆心，半径为r的圆形范围内治疗队友
        //回复量：n（每次回复量）
        Cure = 5,

        //持续时间：s"
        //一次性治疗	"立即回复一定血量
        //范围：以自身为圆心，半径为r的圆形范围内治疗队友
        //回复量：n"
        CureOnce = 6,

        //攻击敌人时回复自身血量，回复量为造成伤害百分比
        //伤害百分比：c
        Vampire = 7,

        //有概率使自身免疫debuff
        //概率：x
        RefuseDebuff = 8,
        
        //眩晕	"单位无法行动和操作，持续一段时间
        //时间：持续s秒"
        Dizzy = 9,

        //沉默	"单位不能释放技能,普攻可以，持续一段时间
        //时间：持续s秒"
        Silent = 10,

        //定身	"单位无法移动，可攻击和放技能，持续一段时间
        //时间：持续s秒"
        Fixed = 11,

        //缴械	"单位无法普通攻击，可以放技能 持续一段时间
        //时间：持续s秒"
        Disarm = 12,

        //防护盾	"给目标套盾，可以吸收一定数值的伤害，持续一段时间
        //伤害：m
        //时间：持续s秒"
        Shield = 13,

        //减伤百分比 "降低自身受到的所有伤害，持续一段时间
        //伤害百分比：m
        //时间：持续s秒"
        ReduceDamageRatio = 14,

        //溅射	"攻击拥有溅射debuff的敌方目标时
        //范围：以敌方目标为圆心，半径为r的圆形范围敌人也会受到伤害
        //伤害：m
        //时间：持续s秒"
        Splash = 15,

        //薄葬	"s秒内角色不会死亡
        //时间：持续s秒"
        Alive = 16,

        //无敌	"自身不会受到来自全部目标的所有伤害，持续s秒
        //时间：持续s秒"
        Invincible = 19,

        //增攻	"增加攻击力，持续一段时间
        //攻击：c
        //时间：持续s秒"
        AddAttack = 20,

        //减攻	"降低攻击力，持续一段时间
        //攻击：c
        //时间：持续s秒"
        ReduceAttack = 21,

        //增防	"增加防御力，持续一段时间
        //防御：c
        //时间：持续s秒"
        AddDefence = 22,

        //减防	"降低防御力，持续一段时间
        //防御：c
        //时间：持续s秒"
        ReduceDefence = 23,

        //增加穿刺，持续一段时间
        //穿刺：c
        //时间：持续s秒"
        AddImp = 24,

        //降低穿刺，持续一段时间
        //穿刺：c
        //时间：持续s秒"
        ReduceImp = 25,

        //增加护甲	"增加自身的护甲
        //护甲：c"
        AddArmour = 26,

        //降低护甲	"降低敌人的护甲
        //护甲：c"
        ReduceArmour = 27,

        //增加命中	"增加自身的命中属性，持续一段时间
        //命中：c
        //时间：持续s秒"
        AddHit = 28,

        //降低命中	"降低自身的命中属性，持续一段时间
        //命中：c
        //时间：持续s秒"
        ReduceHit = 29,

        //增加闪避	"增加自身的闪避属性，持续一段时间
        //命中：c
        //时间：持续s秒"
        AddFlee = 30,

        //降低闪避	"增加自身的闪避属性，持续一段时间
        //命中：c
        //时间：持续s秒"
        ReduceFlee = 31,

        //增加暴击	"增加自身的暴击属性，持续一段时间
        //暴击：c
        //时间：持续s秒"
        AddCritical = 32,

        //降低暴击	"降低自身的暴击属性，持续一段时间
        //暴击：c
        //时间：持续s秒"
        ReduceCritical = 33,

        //增加暴抗	"增加自身的暴抗，持续一段时间
        //暴抗：c
        //时间：持续s秒"
        AddResistance = 34,

        //降低暴抗	"降低敌方的暴抗，持续一段时间
        //暴抗：c
        //时间：持续s秒"
        ReduceResistance = 35,

        //被DamageType=Skill的技能伤害值越高，PRO_DAM越高
        OnSkillDamageAngry = 36,

        // 持续掉血buff
        // 每个delta秒 掉血m 持续s秒
        // 伤害:m
        // 事件 持续s秒
        ReduceHP = 37,

        //持续治疗自己 持续回复血量一段时间
        //回复量：n（每次回复量）
        CureSelf = 38,

        //人面魔蛛的护盾 与通用护盾配置规则一致
        //只是用于客户端区分展示
        Shield_Spider = 39,

        // 有一定概率抵抗ControlledBuff(眩晕 定身 缴械 沉默)
        // 概率x
        DeControlledBuff = 40,

        // 缩短ControlledBuff(眩晕 定身 缴械 投降)的时间
        // 
        DeControlledTime = 41,

        // ControlledBuff(眩晕 定身 缴械 投降)下，增加减伤PRO_RDC_DMG
        // 减伤 c
        DeControlledReduceDmg = 42,

        //增加穿刺百分比	"增加自身的穿刺，持续一段时间
        //穿刺百分比：c
        //时间：持续s秒"
        AddImpRatio = 43,

        //增攻百分比	"增加攻击力，持续一段时间
        //攻击百分比：c
        //时间：持续s秒"
        AddAttackRatio = 44,

        //增加暴击百分比	"增加自身的暴击属性，持续一段时间
        //暴击百分比：c
        //时间：持续s秒"
        AddCriticalRatio = 45,

        //增防百分比	"增加防御力，持续一段时间
        //防御百分比：c
        //时间：持续s秒"
        AddDefenceRatio = 46,

        // 血量高于百分比c时 将概率 x 赋值给 技能闪避属性 PRO_FLEE_SKL
        // 概率 x（已废弃）
        AddFleeSkillOnHpGreat = 47,

        // 最终闪避概率 (可叠加)
        // 概率 c
        AddFinalFleeRatio = 48,

        // 一定概率致命一击伤害免疫
        // 概率 x
        EscapeFromDeath = 49,

        //戴沐白 白虎护身障 加自己
        // 血量 m
        Shield_WhiteTiger_Self = 50,

        //戴沐白 白虎护友障 加到友方
        // 血量 m
        Shield_WhiteTiger_Ally = 51,

        // 护盾下反伤
        // 反伤比例 c
        ShieldDamageRebound = 52,

        // 每个deltaTime 对半径r内的敌人 造成m点伤害
        HitNearby = 53,

        // 造成燃烧伤害加成属性 PRO_BURN_MORE
        // c 百分比
        AddBurnMoreDamage = 54,

        // 增强BurnBuff的伤害m和时长s
        // m增加的的百分比为c s增加的百分比为c2
        // 废弃 通过enhance buff trigger实现
        //EnhanceBurnBuff = 55,

        //增加闪避	"增加自身的闪避百分比，持续一段时间
        //百分比：c
        //时间：持续s秒"
        AddFleeRatio = 56,

        //增加命中	"增加自身的命中属性百分比，持续一段时间
        //百分比：c
        //时间：持续s秒"
        AddHitRatio = 57,

        // 增加被控伤害加成属性 PRO_DAM_TO_CTR
        // 增加值 c
        DamageMoreToControlled = 58,

        // 反伤buff
        // 百分比 c
        DamageRebound = 59,

        // debuff免疫 
        IgnoreDebuff = 60,

        //一次性持续治疗自己 
        //回复量：n
        CureSelfOnce = 61,

        // s秒后 退出武魂真身状态
        // 延迟时间: s
        DisableRealBody = 62,

        // 降低百分比被治疗buff效果 PRO_CURE 
        ReduceCure = 63,

        // 增加技能伤害类型的防御
        AddDefSDam = 64,

        // 增加普攻伤害类型的防御
        AddDefADam = 65, 

        // 冻结某种SkillType的技能  c配置SkillType s秒
        FrozenSkill = 66,

        // 减少攻击百分比
        ReduceAttackRatio = 67,

        // 减少命中百分比
        ReduceHitRatio = 68,

        // 减少护甲百分比
        ReduceArmourRatio = 69,

        // 减少防御百分比
        ReduceDefenceRatio = 70,

        //结冰
        Freeze = 71,

        //大地王蝎，石头护盾
        StoneShield = 72,

        //只是受普攻伤害
        NormalAttackDamage = 73,

        // 被控后，增加对应被控抵抗属性
        RefuseControlBuffNature = 74,

        //增加最大血量百分比
        AddMaxHPRatio = 75,

        //一次扣除血量
        ReduceHpOnce = 76,

        //只是受技能伤害
        SkillAttackDamage = 77,

        //免疫致命攻击，锁定血量1
        IgnoreAttackLockHP = 78,

        //根据自生防御加盾
        //ShieldByOwnerDefence = 79,

        //增加自身受到的伤害
        //百分比：c
        AddDamageRatio = 80,

        //免疫并反伤技能伤害，生效一次
        IgnoreSkillDamageAndReboundOnce = 81,

        //免疫***点一下伤害
        IgnoreLessDamage = 82,

        //吸引仇恨
        DrowHate = 83,

        // 造成中毒伤害加成属性
        // c 百分比
        AddPoisonMoreDamage = 84,

        //减攻	"降低普攻攻击力，持续一段时间
        //攻击：c
        //时间：持续s秒"
        ReduceNormalAttack = 85,

        //增加抗暴	"增加抗暴，持续一段时间
        //半分比：c
        //时间：持续s秒"
        AddResRatio = 87,

        // 增加普攻伤害类型的伤害
        //攻击：c
        //时间：持续s秒"
        AddADam = 88,

        //中毒	"敌方单位每隔一段时间，便掉血，持续一定时间至效果消失
        //伤害：m
        //时间：持续s秒"
        //独孤博专属中毒buff
        PoisonDGB = 89,
        // 增加伤害
        //攻击：c
        //时间：持续s秒"
        AddDam = 90,
        // 拒绝恢复武魂真身能量
        //时间：持续s秒"
        RefuseRealBodyEnemy = 91,

        //增加暴击倍数
        //暴击倍数：c
        //时间：持续s秒"
        AddMulCritical = 93,

        //随着buff存在的加攻击buff
        // 攻击 c
        //buffId n
        AddAttackWithBuff = 95,

        //每秒增加武魂真身能量
        // 能量 c
        AddBodyEnergyPerTime = 96,

        //造成已损失血量百分比的伤害
        //伤害量百分比：m
        DamageByRatioOfLossHp = 97,

        //随着buff存在的加hp
        // m 每次回复百分比
        // c：血量回复上限百分比 ，例：1000
        //每次的时间间隔 deltaTime
        //buffId n
        AddHpRateWithBuff = 98,

        //持续治疗自己 持续回复血量一段时间
        //回复量：C（每次回复百分比）
        CureRateSelf = 99,

        //被治疗效果提升值
        //时间：持续s秒"
        BeCuredEnhance = 100,

        //免疫控制
        //时间：持续s秒"
        IgnoreControl = 101,

        //免疫伤害
        //时间：持续s秒"
        //概率 x
        IgnoreDamage = 102,

        //降低被治疗效果百分比
        //百分比：c
        //时间：持续s秒"
        RedeuceCureRatio = 103,

        //增加最大生命值
        AddMaxHp = 104,

        //减伤固定数值 "降低自身受到的所有伤害，持续一段时间
        //固定值伤害：m
        //时间：持续s秒"
        ReduceDamage = 105,

        //增加自身受到的伤害
        //固定值伤害：c
        AddDamageFixed = 106,

        //控制状态下受伤提升
        //c:百分比
        DamageMoreInControlBuff = 108,

        //血量低于百分比时受到伤害减伤
        //n:减伤百分比
        //c:血量百分比
        ReduceDamageOnHpLess = 109,

        //队友没死亡时受伤减少
        //c:减伤百分比
        ReduceDamageOnAllyAllAlive = 110,

        //敌人没死亡时伤害提升
        //c:伤害百分比
        EnhanceDamageOnEnemyAllAlive = 111,

        //满血时暴击概率额外提升百分比
        //c:暴击概率百分比
        EnhanceCriticalRatioOnHpGreater = 112,

        //血量低于百分比每d秒额外回复最大血量的n%
        CureRateSelfOnHpLess = 113,

        //目标血量低于百分比治疗效果提升buff
        //c:血量百分比
        //n:效果提升百分比
        EnhanceCureEffectOnTargetHpLess = 114,

        //满血时提高伤害百分比
        //c:伤害百分比
        EnhanceDamageRatioOnFullHp = 115,

        //暴击概率提升百分比
        //c:百分比
        AddCriticalRate = 119,

        // 回复受到伤害百分比的血量
        //c:百分比
        CureByDamageRatio = 120,

        // 造成流血伤害加成属性
        // c 百分比
        AddBleedMoreDamage = 121,

        // 增加百分比被治疗加成属性
        // 增加值 c
        EnchangeCure = 122,

        // 嘲讽
        // 时间 s
        Sneer = 123,

        //主动技能量无法增长
        //时间：持续s秒"     
        NormalSkill1RefuseAddEnergy = 124,

        //增加主动技能量
        AddNormalSkill1Energy = 125,

        // 增加治疗固定值加成属性
        // 增加值 c
        EnhanceFixedCure = 126,

        //血量大于百分比时提升攻击
        // 攻击 c
        // 血量百分比 n
        EnhanceAtkOnHpRatioGT = 127,

        //血量低于百分比受治疗效果提升buff
        //c:血量百分比
        //n:效果提升百分比
        EnhanceBeenCureOnHpLess = 128,

        //根据场上敌人数量提升攻击力,数量多时攻击高
        //c:死亡一个敌方减少的攻击力        
        EnhanceAtkByEnemyCount = 129,

        //如果没有debuff添加属性百分比
        //该buff Debuff必须为false
        AddNatureRatioWhileHaveNotDebuff = 130,

        //增加caster属性百分比的额外伤害
        AddCasterNatureRatioExtraDamage = 140,

        //增加caster伤害值
        //c:伤害加成值
        AddDamageValue = 141,

        //某属性项目增加百分比
        //m:naturetype
        //c 百分比
        AddNatureRatioByNatureOnFullHp = 142,

        //随着buff存在的加caster最大血量百分比hp
        // m：每次回复百分比
        // n：biffId
        // c：血量回复上限百分比 ，例：1000
        //每次的时间间隔 deltaTime
        AddHpRateWithCasterMaxHpRatioOnInBuff = 143,

        // 自身受到的燃烧伤害增加
        // c：百分比
        SelfBurnMore= 144,

        // 自身受到的流血伤害增加
        // c：百分比
        SelfBleedMore = 145,

        // 自身受到的中毒伤害增加
        // c：百分比
        SelfPositionMore = 146,

        //场上存活的己方角色越多，自身防御值百分比提升越高
        //c:单个人增加的防御百分比
        EnhanceDefenceRatioByAllyCount = 147,

        //减少控制类buff时间
        //c:减少时间
        RedeuceControlBuffTime = 148,

        //场上存活的己方角色越多，自身攻击力提升越高
        //m：基础之
        //n：单个人增加的百分比
        EnhanceAtkByAllyCount = 149,

        //回复受到累计上海至的百分比的血量
        // c：血量回复百分比 ，例：1000
        AddHpByRatioOfTotalDamage =150,

        //根据自身某类buff数量，增加自身攻击力百分比
        //c:单个buff增加的百分比
        //m:buff类型
        //n:NatureType属性类型
        AddNatureRatioByTypeBuffCount = 151,

        //造成一次伤害
        //m:伤害
        DamageOnce = 152,

        // 减少自身受到的中毒伤害
        // c：百分比
        SelfPositionReduce = 153,

        //拒绝释放带有领域的技能
        RefuseCastSkillWithDomain = 154,
        
        //每隔n秒下次攻击必定暴击
        NextAttackCriticalPerNSec = 155,
        
        //当自身血量低于百分比攻击敌人时回复自身血量，回复量为造成伤害百分比
        //伤害百分比：c
        //血量百分比:   n
        VampireOnHpLess = 156,
        
        //血量低于百分比被治疗效果提升buff
        //c:血量百分比
        //n:效果提升百分比
        BeCuredEnhanceOnTargetHpLess = 157,
        
        //免疫致命攻击，锁定血量1，一段时间
        //c:一次免死时间
        IgnoreAttackLockHPSomeTime = 158,

        //血量没减少备份比增加减伤值
        //n:减伤值
        //c:血量百分比
        AddReduceDamageNatureOnHpLessPerRatio = 160,

        //血量大于百分比时提升攻击百分比
        // 攻击 c
        // 血量百分比 n
        EnhanceAtkRatioOnHpRatioGT = 161,

        //提升治疗效果
        //比例c
        EnhanceCureEffect = 162,

        //提升护盾血量
        //比例c
        EnhanceShieldHp = 163,

        //技能闪避时增加自身命中
        //增加值c
        AddHitOnSkillMiss = 164,

        //每秒减少武魂真身能量
        // 能量 c
        ReduceBodyEnergyPerTime = 165,

        //流血	"敌方单位每隔一段时间，便掉血，持续一定时间至效果消失
        // 减少攻击本粉笔
        //伤害：m
        //攻击百分比：c 最大值 50%
        //时间：持续s秒"
        BleedAndReduceAttack = 166,
    }
}
