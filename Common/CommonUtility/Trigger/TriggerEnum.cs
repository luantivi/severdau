

namespace CommonUtility
{
    public enum TriggerState
    {
        Start,
        Stop,
    }

    public enum TriggerCounter
    {
        BeenCured = 1,//被治疗次数
        Critical = 2,//暴击次数
        NormalAttackHit = 3,// 普攻命中次数
        AnySkillDamage = 4,//受到攻击次数
        EnemyDead = 5,
        AllyDead = 6,
        Dodge = 7,
    }

    public class TriggerParamKey
    {
        public const string EffSkillId = "EffSkillId"; // 起效的技能id
        public const string StartedSkillId = "StartedSkillId"; // 开始的技能
        public const string EndedSkillId = "EndedSkillId"; // 开始的技能
        public const string PlayerMissedSkillid = "PMSkillId"; // 该skill没有抓到一个player

        public const string StartBuffId = "StartBuffId"; // 开始的buff id
        public const string StartBuffType = "StartBuffType"; // 开始的buff type
        public const string EndedBuffId = "EndedBuffId"; // 结束的buff id
        public const string CastBuffId = "CastBuffId"; // 释放了某个buff id
        public const string CastBuffType = "CastBuffType"; // 释放了某个类型buff type

        public const string CreatedBySkillLevel = "CreatedBySkillLevel"; // 如果这个trigger是通过释放某个技能后创建出来，则该字段记录该技能等级
        public const string CreatedBySkillLevelGrowth = "CreatedBySkillLevelGrowth"; // 如果这个trigger是通过释放某个技能后创建出来，则该字段记录该技能等级成长
        public const string Dead = "Dead"; // FieldObject 死亡
        public const string PlayerDeadCount = "PlyDCount"; // 玩家角色死亡次数
        public const string HeroDeadCount = "HDCount"; // 伙伴死亡次数
        public const string TotalDamage = "TotalDamage";    // 受到的累计伤害
        public const string OnceDamage = "OnceDamage";      // 最近一次收到的伤害
        public const string SkillTypeHit = "SkillTypeHit"; // 某种类型的技能命中 SkillTypeHitMsg
        public const string SkillTypeHitCount = "SkillTypeHitCount"; // 某种类型的技能命中次数
        public const string SkillTypeStart = "SkillTypeStart";   // 某个类型的skill开始
        public const string SkillTypeEnd = "SkillTypeEnd";   // 某个类型的skill结束
        public const string NormalSkillStart = "NormalSkillStart"; // 普通技能开始
        public const string KillEnemy = "KillEnemy"; // 某类型技能击杀 KillEnemyTriMsg
        public const string HeroId = "HeroId"; // 伙伴id
        public const string NormalSkillHit = "NormalSkillHit"; // 普通技能命中目标 SkillTypeHitMsg
        public const string NormalAtkHit = "NormalAtkHit"; // 普通攻击命中目标 SkillTypeHitMsg
        public const string CastControlledBuff = "CastCtlBuff"; // 释放控制类buff
        public const string OneSkillDamage = "OneSkillDamage"; // 某个技能造车伤害
        public const string MarkEnough = "MarkEnough"; // 某个标记满足
        public const string BodyDamage = "BodyDamage";//武魂真身造成的伤害
        public const string SkillDamage = "SkillDamage"; // 技能造车伤害
        public const string NormalAttackDamage = "NormalAttackDamage"; // 普通技能收到伤害 
        public const string AnySkillHit = "AnySkillHit"; // 任意技能命中
        public const string DodgeSkill = "DodgeSkill"; // 闪避技能
        public const string StartFight = "StartFight"; // hero开始战斗
        public const string Critical = "Critical";//打出暴击
        public const string MonsterTotalDamage = "MonsterTotalDamage";    // 怪受到的累计伤害
        public const string ImmuneDead = "ImmnueDead";//免疫死亡
        public const string AnySkillDamage = "AnySkillDamage"; // 受到任意技能伤害
        public const string AnySkillDoDamage = "AnySkillDoDamage"; // 任意技能造成伤害
        public const string AnySkillDoDamageBefore = "AnySkillDoDamageBefore"; // 任意技能造成伤害前
        public const string AddMark = "AddMark"; // 添加标记     
        public const string FieldObjectDead = "FieldObjectDead"; // 战斗单位死亡
        public const string TriggerTriggerd = "TriggerTriggerd";//某个trigger被触发
        public const string SkillDamageBefore = "SkillDamageBefore";//某个trigger被触发
        public const string WillDead = "WillDead";//某个trigger被触发     
        public const string SkillCastCount = "SkillCastCount";//技能释放次数
        public const string SkillTypeCastCount = "SkillTypeCastCount";//某类技能释放次数
        public const string SkillAddCureBuff = "SkillAddCureBuff";//释放加治疗buff的技能
        public const string EnemyCount = "EnemyCount";//敌方单位数量      
        public const string CastDeBuff = "CastDeBuff";//释放DeBuff
        public const string CastCureBuff = "CastCureBuff";//释放CureBuff
        public const string GetDeadlyHurt = "GetDeadlyHurt";//受到致命伤
        public const string CureSkill = "CureSkill";//释放加治疗技能(针对一次技能效果只处理一次情况)
        public const string TargetInSkillRange = "TargetInSkillRange";//技能范围内目
        public const string BeenAddedTypeBuffCount = "BeenAddedTypeBuffCount";//施加的某类型buff次数
        public const string NormalAttackStart = "NormalAttackStart";//普攻开始
        public const string BodyHit = "BodyHit";
        public const string AnySkillDoDamageTargetList = "AnySkillDoDamageTargetList";//任意技能造成伤害，多个目标命中只会触发一次
        public const string AllySkillTypeStart = "AllySkillTypeStart";   // 友方某个类型的skill开始
        public const string AllyCastTypeBuff = "AllyCastTypeBuff";   // 友方释放了某个类型的buff
        public const string EnergyChangeTarget = "EnergyChangeTarget";//能量变化对象

        public static string SkillDamageBeforeKey(int skillId)
        {
            return $"{SkillDamageBefore}_{skillId}";
        }
        public static string BuildEffSkillKey(int skillId)
        {
            return $"{EffSkillId}_{skillId}";
        }

        public static string BuildStartedSkillKey(int skillId)
        {
            return $"{StartedSkillId}_{skillId}";
        }

        public static string BuildEndedSkillKey(int skillId)
        {
            return $"{EndedSkillId}_{skillId}";
        }

        public static string BuildMissedSkillKey(int skillId)
        {
            return $"{PlayerMissedSkillid}_{skillId}";
        }

        public static string BuildEndedBuffKey(int buffId)
        {
            return $"{EndedBuffId}_{buffId}";
        }

        public static string BuildStartBuffIdKey(int buffId)
        {
            return $"{StartBuffId}_{buffId}";
        }

        public static string BuildStartBuffTypeKey(int type)
        {
            return $"{StartBuffType}_{type}";
        }

        public static string BuildCastBuffKey(int buffId)
        {
            return $"{CastBuffId}_{buffId}";
        }

        public static string BuildCastBuffTypeKey(int buffType)
        {
            return $"{CastBuffType}_{buffType}";
        }

        // 注意 传入的是枚举值SkillType对应的int值 不是skill id
        public static string BuildSkillTypeHitKey(int skillType)
        {
            return $"{SkillTypeHit}_{skillType}";
        }

        // 注意 传入的是枚举值SkillType对应的int值 不是skill id
        public static string BuildSkillTypeHitCountKey(int skillType)
        {
            return $"{SkillTypeHitCount}_{skillType}";
        }

        // 注意 传入的是枚举值SkillType对应的int值 不是skill id
        public static string BuildSkillTypeStartKey(int skillType)
        {
            return $"{SkillTypeStart}_{skillType}";
        }

        // 注意 传入的是枚举值SkillType对应的int值 不是skill id
        public static string BuildSkillTypeEndKey(int skillType)
        {
            return $"{SkillTypeEnd}_{skillType}";
        }

        public static string BuildNormalSkillStartKey(int skillId)
        {
            return $"{NormalSkillStart}_{skillId}";
        }

        public static string BuildOneSkillDamageKey(int skillId)
        {
            return $"{OneSkillDamage}_{skillId}";
        }

        public static string BuildMarkEnoughKey(int markId)
        {
            return $"{MarkEnough}_{markId}";
        }

        public static string BuildAddMarkKey(int markId)
        {
            return $"{AddMark}_{markId}";
        }

        public static string BuildTriggerTriggerdKey(int triggerId)
        {
            return $"{TriggerTriggerd}_{triggerId}";
        }

        public static string BuildSkillCastCount(int skillId)
        {
            return $"{SkillCastCount}_{skillId}";
        }

        public static string BuildSkillTypeCastCount(int skillId)
        {
            return $"{SkillCastCount}_{skillId}";
        }

        public static string BuildBeenAddedTypeBuffCount(int skillId)
        {
            return $"{BeenAddedTypeBuffCount}_{skillId}";
        }

        // 注意 传入的是枚举值SkillType对应的int值 不是skill id
        public static string BuildAllySkillTypeStartKey(int skillType)
        {
            return $"{AllySkillTypeStart}_{skillType}";
        }

        public static string BuildAllyCastTypeBuffKey(int buffId)
        {
            return $"{AllyCastTypeBuff}_{buffId}";
        }
    }

    public enum TriggerMessageType
    {
        None = 0,
        AddHp = 1,      // 血量回复 血量值
        SkillEffect = 2,  // 技能起效 技能id
        //KillWithSpecSkill = 3, // 废弃 使用某个指定SkillType技能成功击杀（如Body） 技能Type
        KillEnemy = 4,     // 击杀信息  KillEnemyTriMsg
        CastTypebuff = 5,   // 向他人施加Debuff buff id
        EnemyDeadInWeak = 6, // 敌方在缴械，沉默或眩晕效果时死亡
        Dead = 7,         // 死亡 FieldObject
        SkillStart = 8,   // 技能开始，非技能起效 skill id
        SkillEnd = 9,     // 技能结束 skill id
        DamageTotal = 10,    // 受到累积伤害 damage数值
        SkillMissed = 11,   // 所有player均躲过技能
        BuffEnd = 12,     // Buff结束的消息 消息参数 BuffEndTriMsg
        DamageOnce = 13,  // 最近一次收到的伤害值 damage数值

        SkillTypeHit = 14,  // 某种类型的技能命中 参数 SkillTypeHitMsg
        SkillTypeStart = 15, // 某个类型的技能开始 参数 SkillType
        NormalSkillStart = 16, // 普通技能开始 参数 skill id
        ControlledBuffStart = 17,  // 控制类buff开始 如被上眩晕 缴械 定身 沉默buff开始 参数 BaseBuff
        ControlledBuffEnd = 18, //  控制类buff结束 如被上眩晕 缴械 定身 沉默buff开始 无需参数
        ShieldDamage = 19,      // 护盾被打 ShieldDamageTriMsg
        CastBuff = 20,  // 在buff start前，caster修正buff相关参数 参数 buff
        RefuseDebuff = 21,  // 成功拒绝某个debuff
        NormalSkillHit = 22, // 普通技能（1-4）命中target 参数 SkillTypeHitMsg
        NormalAtkHit = 23, // 普通攻击（1-3）命中target 参数 SkillTypeHitMsg
        CastControlledBuff = 24, // 释放了控制类buff
        SkillDamage = 25,  // DamageType==Skill下的伤害
        SkillTypeEnd = 26, // 某种类型的技能结束
        OneSkillDamage = 27,//某个id的技能造成伤害
        ShieldBreakUp = 28, // 护盾破碎
        MarkEnough = 29, // 标记到达MaxCount
        BodyDamage = 30, // 受到DamageType == Body下的伤害
        NormalAttackDamage = 31,//受到普通攻击伤害
        AnySkillHit = 32,//任意技能命中目标
        BodyHit = 33,//武魂真身
        PlayerDamage = 34,//主角受到伤害, 通知自己战场种的hero
        DodgeSkill = 35,//闪避技能
        HeroFightStart = 36,//战斗开始，用于处理进入战场后根据出战hero做各种初始行为
        Critical = 37,//打出暴击
        Cured = 38,//受到治療
        MonsterDamage = 39,//怪物收到伤害
        BuffStartId = 40,// 某个idBuff开始的消息 
        BuffStartType = 41, // 某个类型Buff开始的消息
        ImmuneDead = 42,//免疫死亡
        AnySkillDamage = 43,//收到任意技能伤害，普攻也算在内
        AnySkillDoDamage = 44,//任意技能造成伤害，普攻也算在内
        AddMark = 45, // 添加标记      
        FieldObjectDead = 46, //战场角色死亡
        TargetHpRateLessCheckFail = 47, // 目标血量低于指定比例条件不成立
        TargetHpRateGreaterCheckFail = 48, // 目标血量高于指定比例条件不成立
        TriggerTriggerd = 49,//人身上的trigger被触发的trigger
        AnySkillDoDamageBefore = 50,//任意技能造成伤害前
        WillDead = 51, //将死    
        BuffHappend = 52,// buffHappend
        SkillCastCount = 53,//技能释放次数
        SkillAddCureBuff = 54,//释放加治疗buff的技能
        CureSkill = 55,//释放治疗技能（针对一次技能效果只处理一次的情况）
       
        CastDebuff = 58,//释放了Debuff
        EnemyDead = 59,
        AllyDead = 60,
        CastCureBuff = 61,//释放了治疗buff
        CastSkill = 62,//释放技能
        GetDeadluHurt = 63,//受到致命伤
        CastBodySkillLastOne = 64, //施法最后一段真身攻击

        CheckAllyAliveCount = 65,//检测友方存活单位
        CheckEnemyAliveCount = 66,//检测敌方存活单位
        CheckTargetInSkillRange = 67,//检测技能范围内目标
        GetCriticalStrike = 68,//受到暴击伤害
        NormalAtkStart = 69,//普攻开始
        //与AnySkillDoDamage不同，该trigger对于多个作用对象只会触发一次，
        //而AnySkillDoDamage在每个target造成伤害时候触发一次
        //主要用来降低服务器压力
        AnySkillDoDamageTargetList = 70,//任意技能造成伤害，普攻也算在内。
        AllySkillTypeStart = 71,   // 友方某个类型技能开始
        AllyCastTypeBuff = 72,   // 友方释放了某个类型的buff
        BeenAttacked = 73, //受到攻击
        EnergyChange = 74,//能量变动
    }

    public enum TriggerCondition
    {
        None = 0,
        HpRateLess = 1, // 血量小于百分比，param:百分比，例 5000
        HpRateGreater = 2, // 血量大于百分比，param:百分比，例 5000
        SkillEff = 3,         // 某个技能起效，param:技能id，例 2101
        Time = 4,       // 经过一定时间，param:时间，例 5
        MonsterAllDead = 5,       // monster.xml id 列 monster死亡个数 405:4|406:2|407:1
        MonsterAnyDead = 6,       // 指定ZoneMonster id列的monste任意一个死亡 101002|101003|101004
        PlayerAllDead = 7,  // 所有player死亡
        PlayerDeadCount = 8,  // player死亡次数限制，param:次数 5
        HeroDeadCount = 9,  // 所有伙伴死亡，param:次数 5
        SkillStart = 10,  // 某个技能开始，param:技能id，例 2101
        SkillEnd = 11,    // 某个技能结束，param:技能id，例 2101
        SkillMiss = 12,   // 某个技能没有找到任何一个target来结算，param:技能id ，例 2101
        BuffEnd_Time = 13, // Buff结束原因为 到时间，param：buffid 21021
        BuffEnd_Damage = 14, // Buff结束原因 受到足够多的攻击（如护盾被打破），param:buffid，例 21021
        DamageTotalGreaterThanHpRate = 15, // 收到的累计伤害到达血量的百分比，param:百分比，例 5000
        DamageOnceGreaterThanHpRate = 16, // 收到的单次伤害到达血量的百分比，param:百分比，例 5000
        SkillTypeStart = 17, // 某种类型的技能开始 填写SkillType对应的整数值 如释放普攻2，例 2
        SkillTypeHit = 18, // 某种类型技能命中 填写SkillType对应的整数值 如普攻2命中，例 2
        SkillTypeKillEnemy = 19, // 指定SkillType击杀，param:技能id，例 2技能 配102
        NormalAttKillEnemy = 20, // 普攻击杀，param:无
        CastBuff = 21,      // 作为caster 释放了某个buff ，param: buffid，例 21021
        KillEnemyWithCritical = 22, // 暴击击杀敌方，param:无
        HeroHpRateGreater = 23, // 指定的Hero血量高于百分比，param rate:heroId，例：4000:33
        SkillTypeEnd = 24,   // 某种类型技能结束，param：技能类型 如2技能 配置 102
        InRealBody = 25,     // 在武魂真身状态下，param：无
        OneSkillDamage = 26,//某个id的技能造成伤害，param：技能id 例：21021
        MarkEnough = 27, // 某个id的mark足够，param：markId 例：1
        InTypeBuffState = 28, //在某类buff状态，param：buff类型 例：1
        NotifyBattleEndTime = 30, //通知战斗还剩余多久结束，param：战斗开始后经过的时间 例：50
        NoRobotHeroInMap = 31,//当场上没有robot和其同伴的时候，param：无
        UseSkillAnyTime = 32,//使用技能达到一定次数，param：计数 例：5
        NoPlayerHeroInMap = 33,//场上没有player以及其同伴的时候，param：无
        HeroHpRateLess = 34, // 指定的Hero血量低于百分比，param rate:heroId 例： 4000:33
        PlayerHpRateLess = 35,//主角血量少于百分比，param：血量百分比，例：5000
        KillEnemyWithBuffDamage = 36, // buff的伤害击杀了目标，param：buffid，例：31011
        HeroInBattleGround = 37,//某个id的hero再场上，param：heroid，例：66
        DodgeSkillType = 38,//闪避某类型技能，param:技能类型，例：102
        MonsterDead = 39,//某个id的monster死亡，param：zonemonster.xml id，例：101002
        HaveBuff = 40,//有某个id的buff，param：buffid，例：21021
        MonsterHpLTHpRatio = 41,//某个怪物收到伤害超过血量百分比 param：zonemonster.xml id : hp百分比，例：501101:5000
        NormalAttackCritical = 42,//普攻暴击，param：不填
        NormalSkillCritical = 43,//普通技能暴击，param：不填
        HitTargetInTypeBuffState = 44, //攻击的目标在某类buff状态，param：skillType:buff类型 例：1:2
        HitTargetHaveBuff = 45,//攻击的目标有某个id的buff，param：skillType:buffid，例：1:21021
        BuffStartId = 46, //Buff开始，param：buffid 21021
        BuffStartType = 47,//Buff开始，param：bufftype 2
        HitTargetHaveMark = 48,//攻击的目标有某个id的mark，param：skillType:markid，例：1:2
        NormalAttHitTargetHaveIdBuff = 49,//普通攻击的目标有某个id的buff，param：buffid，例：31011
        NormalAttHitTargetHaveTypeBuff = 50,//普通攻击的目标有某类型的buff，param：BuffType，例：89
        CastTypeBuff = 51,//释放了某种类型buff
        AddMark = 52, // 添加标记,param；markId， 例：1
        DeadFieldObjectInBuffState = 53, // 死亡对象有某类型buff，param：bufftype，例：89
        EnemyFieldObjectDead = 54, //敌方战场角色死亡
        DoDamageTargetInTypeBuffState = 55,//造成伤害的对象目标在某类buff状态，param：buffType 例：2
        DoDamageTargetHaveIdBuff = 56,//造成伤害的对象目标在某类buff状态，param：buffId 例：2
        DoDamageTargetInControlledBuff = 57,// 造成伤害的对象目标在控制类buff状态 参数配0 表示在控制状态，配1表示不再控制状态 （配合TriggerMessageType.AnySkillDoDamage使用）
        TargetHpRateLess = 58, // 造成伤害的对象血量小于百分比，param:百分比，例 5000 （配合TriggerMessageType.AnySkillDoDamage和 TargetHpRateLessCheckFail使用）
        TargetHpRateGreater = 59, // 造成伤害的对象血量大于百分比，param:百分比，例 5000 （配合TriggerMessageType.AnySkillDoDamage TargetHpRateGreaterCheckFail使用）
        AllyFieldObjectDead = 60, //友方战场角色死亡
        CriticalTargetInTypeBuffState = 61, //造成伤害的对象目标是否在某类buff状态，参数：buffType：包含（1）/不包含（0） 例：9:1
        OwnerWillDead = 62, //死的是自己  param ： 0是自己  1是敌人  2是友军
        TriggerTriggered = 63, //某个trigger被触发
        DoDamageTargetInDebuff = 64,// 指定技能造成伤害前的对象目标在debuff状态 参数配 skillId （配合TriggerMessageType.AnySkillDoDamageBefore使用）
        HaveNotTypeOfBuff = 65,//没有某个类型的buff param：bufftype 例：9
        SkillDamageBefore = 66, // 指定技能造成伤害前 参数配 skillId （配合TriggerMessageType.AnySkillDoDamageBefore使用）
        DoDamageTargetBySkillId = 67,//造成伤害的技能ID，param：skillId  （配合TriggerMessageType.AnySkillDoDamage)
        TargetHpRateLessBeforeDam = 68,// 造成伤害前的对象血量小于百分比，param:百分比，例 5000 （配合TriggerMessageType.AnySkillDoDamageBefore）
        TargetHaveBuffId = 70,//目标对象有某个id的buff param: buffId
        TargetHpRateGreaterBeforeDam = 71,// 造成伤害前的对象血量大于百分比，param:百分比，例 5000 （配合TriggerMessageType.AnySkillDoDamageBefore）
        DoDamageTargetNotHaveMark = 72,//伤害的目标没有指定标记  （配合TriggerMessageType.AnySkillDoDamage)
        HpRateDeclineOnce = 73,//血量下降百分比 每下降一次，param:百分比，例 2000
        SkillCastCount = 74,//某技能释放次数 param: skillId : count 例：23506:5
        FullHp = 75,//满血
        HaveBuffList = 76,//有某些id的buff param: buffId|buffId|buffId 例：37021|37022|37023
        TargetHasDeBuff = 77,//目标对象身上有DBUff
        CasterHpRateGreaterThanTarget = 78,//施法者血量百分比高于攻击目标
        CureBuffTargetHpRateLess = 79,//治疗buff对象血量小于百分比  param:百分比，例 5000 
        CureTargetHpRateLess = 80, // 治疗对象血量小于百分比，param:百分比，例 5000     
        
        AllyAliveCountGT = 81,//友方存活单位数量大于
        AllyAliveCountEQ = 82,//友方存活单位等于
        AllyAliveCountLE = 83,//友方存活单位小于
        EnemyAliveCountGT = 84,//敌方存活单位数量大于
        EnemyAliveCountEQ = 85,//敌方存活单位等于
        EnemyAliveCountLE = 86,//敌方存活单位小于 
        AfterEffectTime = 87,//上次效果触发后经过多长时间
        BeenCuredCount = 88, // 累计次数
        CriticalCount = 89,//暴击次数
        NormalAttackHitCount = 90,//普攻命中次数 param:次数
        SkillTypeHitCount = 91,//技能命中次数 param:type:次数
        SkillTypeCastCount = 92,//某类型技能释放次数 param: skilltype : count 例：101:5
        AnySkillDamageCount = 93,//受到攻击 param:次数
        EnemyDeadCount = 94,//敌方死亡人数 param:次数
        AllyDeadCount = 95,//友方死亡人数 param:次数
        DodgeCount = 96,//闪避次数 param:次数
        BeenAddedTypeBuff = 97,//施加了某类型的buf次数 param: bufftype : count 例：10:5
        OwnerHaveTypeBuff = 98,//owner身上有某类buff param: num 例：1（debuff） 2（CleanUp） 3（Dispel）
        TargetHaveTypeBuff = 99,//target身上有某类buff param: num 例：1（debuff） 2（CleanUp） 3（Dispel）
        DeadFieldObjectHaveIdMark= 100, // 死亡对象有某个Id的标记，param：markid
        DeadFieldObjectInIdBuff= 101, // 死亡对象有某id buff，param：buffid，例：89
        DeadEnemyHaveTypeBuff = 102,//死亡敌方有某类buff param: 7|89
        IdSkillCritical = 103,//某个技能暴击，param：skillId
        AnySkillDoDamageSkillId = 104,//任意技能造成伤害的技能id param：skillId
        AllySkillTypeStart = 105, // 友方(不包含自己)某种类型的技能开始 填写SkillType对应的整数值 如释放普攻2，例 2
        AllyCastTypeBuff = 106,   // 友方释放了某个类型的buff param:buff类型，例：1
        CheckTargetInSkillRange = 107,//在某个技能范围内 param:skillId，例：1201
        AllyTypeJobCountEqu = 108,//友方某个职业数量 param:  jobType:count，例如：1:3
        OwnerDead = 109, //自生死亡 param:无
        CureBuffTargetHpRateGT = 110,//治疗buff对象血量大于百分比  param:百分比，例 5000 
        OnCasterNatureGTOwner = 111,//释放者某项属性大于拥有者 param:属性类型
        OnCasterNatureLEOwner = 112,//释放者某项属性小于拥有者 param:属性类型
        TypeSkillDamageBeforeTriCon = 113,//某类型技能造成伤害前 param:技能类型
        MarkGT = 114, // 某个id的mark数量大于等于某个值，param：markId:count 例：1:3
        OwnerHpLessRatio = 115, //自身血量低于百分比， param: 血量百分比
        EnergyChangeTargetType = 116,//能量变动对象，param 0自身，1友方，2自身和友方（我方全体）
        AnySkillDoDamageTargetListBySkillType = 117,//某个技能对多个目标早场伤害 param: skillType
        SkillTypeEnergyChange = 118,//某个类型技能能量变动，param skillType 
        OwnerHpGTRatio = 119, //自身血量高于百分比， param: 血量百分比
    }

    public enum TriggerConditionCombine
    {
        Or = 1,             // condition列表中一个通过即可
        And = 2,            // condition列表中所有均通过才可
    }

    public enum TriggerHandleFrequence
    {
        Once = 1,           // 多次触发但只处理一次
        EveryTime = 2,      // 每次触发均做处理
    }


    public enum TriggerHandlerType
    {
        None = 0,
        OwnerAddBuff = 1,       // Trigger所有者加buff buffId，param：buffid ，例：21021
        SkillReady = 2,         // 技能准备完毕，可以加入Skill Engine，param：skillId ，例：2102

        DungeonSuccess = 3,     // 副本通关成功
        DungeonFailed = 4,      // 副本通关失败

        OwnerRemoveBuff = 5,    // Trigger所有者删除buff buffId，param：buffId ，例：21021
        DeadMsgToMonster = 6,   // 通知某个monster有死亡事件发生 被通知的monster id，param：zonemonser.xmlid ，例：110101
        MonsterGen = 7,         // ZoneMonster.xml指定id的MonsterGen开始召怪，param：ZoneMonster.xml id ，例：110101

        OwnerAddDelayBuff = 8,  // Trigger所有者 添加延迟buff，param：buffId:delayTime ，例：21021:5
        CleanAllDebuff = 9,     // 净化自己身上所有可以被净化的debuff，param：无

        SkillTypeHitTargetAddBuff = 10, // 某个类型技能的结算对象添加某个buff，param：skillType:buffId ，例：102:21021
        AddRandomSkillEnergy = 11,  // 给某个普通技能加能量 回复2个能量 参数配2，param：回复数值 ，例：2
        AddSkillEnergy = 12,    // 为某类技能回复指定能量 skillType:能量 为2技能回复3能量，param：skillType：回复数值 ，例：102:3
        AddHpRate = 13,         // 回复自身血量上限的百分比 回复10% 配 1000，param：血量回复百分比 ，例：1000

        SkillTypeHitCasterAddBuff = 14, // 某个类型技能集中目标后，给自己加某个buff，param：buffid ，例：21021
        CasterOwnerAddBuff = 15, // 对有Owner的FieldObject（如Hero），对自己的Owner加Buff，param：buffid ，例：21021

        HeroAddHpRate = 16,     // 指定自己的某个Hero回复血量上限的百分比 回复10% 配 1000，param：血量回复百分比 ，例：1000
        HeroAddRandomSkillEnergy = 17,     // 指定自己的某个Hero 随机加某个技能能量 加3点能量 配3，param：回复数值 ，例：2

        SkillTypeHitTargetDamage = 18, // 对某个类型技能的结算对象额外伤害，param：skillType:growth:damage，例：102:20:800
        EnoughSkillTypeEnergy = 19, // 补满某个类型技能的能量，param：skillType，例：102
        RangeEnemyAddBuff = 20,     // 自身为圆心 半径为r范围内敌方加buff，param：r:buffId，例：3.5:2021

        EnhanceCastedBuffTime = 21,    // buff caster延长buff的时长 配延长的时间，param：buffId:time，例：2021:3.5
        EnhanceCastedBuffDamage = 22,    // buff caster增加buff的m值 配增加的m，param：buffId:damage，例：2021:500

        NormalAtkHitTargetAddBuff = 23,  // 普攻命中对象加buff，param：buffid ，例：21021
        AddSkillEffect = 24,        // 将某个skill effect加到指定id skill的effect列表中，param：skillId:skillEffId，例：501:5012
        SkillTypeHitTargetRemoveDebuff = 25, // 某类型技能命中的目标 随机去除一个debuff，param：skillType，例：102
        AddHp = 26,                 // 回复自身血量 配回复的血量数值 500，param：回复数值，例：500

        EnhanceCastedBuffCure = 27,  // buff caster增加buff的回复量n值比例 配增增长的比例，param:buffId:ratio 例：2021:10000
        ChangeModelRadius = 28,     // 某些武魂在真身状态下，模型半径修改 配改变的半径 r ,param:半径，例：5.8

        SwitchHpRate = 29, // 和指定英雄交换多处来的百分比血量，param：heroId 例：33 
        NormalSkillAddEnergy = 30, // 所有普通技能加能量，param：回复数值 例：3 
        EndKillFSM = 31, // 结束技能状态机(某个技能的DuringTime过长，使得一直在skilFSM)，param：skillId 例：20206
        BodyDamageAddMark = 32, // 添加指定id的标记 配对应的mark id ，param：mark.xml 表id 例：1
        RemoveMark = 33, // 重置指定id的标记 配对应的mark id，param：mark.xml 表id 例：1
        OwnerDamage = 34,//Trigger所有者造成伤害，param：natureType:百分比 例：1:5000
        RemoveSkill = 35,//移除skillengine中已经添加的技能，param：skillid 例：102
        NotifyBattleEndTime = 36, //通知战斗结束时间，param：无
        MonsterGenCountEqualPlayerCount = 37,// ZoneMonster.xml指定id的MonsterGen开始召怪，数量等于当前玩家数量，param：ZoneMonster.xml表id，例：101001
        TriggerOwnerDie = 38, //让某个trigger的拥有者死亡，param：无
        MonsterGenWithOtherPosition = 39, // 在owner的位置上召唤怪物，param：ZoneMonster.xml表id，例：101001
        BattleStage = 40,//战斗阶段变动通知前端，param：无
        SkilDamageCureSelf = 41,//受到技能伤害治疗自己，param：成长治疗数值:基础治疗数值 例：2:500
        NormalAttackThorns = 42,//普攻反伤百分比，param：百分比 例：500
        KillSkillHitTargetOnHpLessRate = 43,//技能命中目标，如果血量少于百分比直接击杀，param：百分比 例：500
        RemoveRandomDebuff = 44,//随机清除一个debuff，param：无
        RemoveRandomBuff = 45,//随机清除一个增益buff，param：无
        DamageCasterAddBuff = 46,//给对自己造成伤害的caster添加buff，param：buffid:添加buff的概率基础值 例：21021:500
        AddMark = 47, //添加指定id的标记 配对应的mark id ，param：mark.xml 表id : count 例：1:5
        CureBySkillDamage = 48,//回复技能造成伤害百分比回血，param：技能id:回血的百分比 例：1201:2000
        EnhanceDebuffBuffTime = 49,    //延长debuff的时长 配延长的时间，param：time，例：3.5
        ReduceHpRateRange = 50,         // 减少血量上限的百分比 10% 配 1000，param：上限:下限:最大值 例：1000:2000:9999
        AddHpWithHPRatio = 51,         // 更具当前减少血量百分比回血，param：系数 例：2000  恢复值为：损失血量 * 0.2
        OwnerDoRandomDamage = 52, //对trigger造成随机伤害 param：伤害下限:伤害上限 例如：500：80000;
        ReduceCurrHpRate = 53,         // 减少当前血量的百分比 10% 配 1000，param：血量百分比 例：1000
        EnhanceBuffBuffTime = 54,    //延长某个id buff的时长，param：buffid:time，例：21021:3.5
        AddBodyEnergy = 55,       //添加武魂真身能量 param: 1
        ReduceMarkCount = 56, // 指定id的标记 减一配对应的mark id，param：mark.xml 表id 例：1
        ReplaceMonster = 57,//替换怪物
        CriticalTargetAddBuff = 58,//暴击对象添加buff param：buffId
        CastTypeBuffOwnerAddBuff = 59,//释放某个类型的buff owner对象，额外再加buff
        AnySkilDamageCureSelf = 60,//受到任意技能伤害，伤害百分比治疗自己，param：成长治疗数值:基础治疗数值 例：2:500
        AnySkilDoDamageCureSelf = 61,//任意技能造成伤害，伤害的百分比治疗自己，param：成长治疗数值:基础治疗数值 例：2:500
        EnhanceTypeBuffTime = 62,    //延长某类 buff的时长，param：bufftype:time，例：89:3.5
        DeadFieldObjectRangeEnemyDoDamage = 63,     // 对击杀对象周围圆心 半径为r范围内敌方造成伤害，param：半径:成长:基础值 r:growth:damage，例：3:1.5:5000
        MoveKilleEnemyTypeBuffToRangeEnemy = 64,     //将击杀对象某类型的buf转移到， 击杀对象自身为圆心 半径为r范围内敌方，param：r:bufftype，例：3:89
        DeadFieldObjectRangeEnemyAddBuff = 65,     //  死亡对象周围为圆心 半径为r范围内敌方加buff，param：r:buffId，例：3.5:2021
        CriticalTargetReduceBodyEnergy = 66,//暴击对象减少真身能量 param：能量成长:基础能量 例：1000:200
        CriticalTargetEnhanceTypeBuffTime = 67,//暴击对象延长某类 buff的时长，param：bufftype:time，例：89:3.5
        RangeEnemyDamage = 68,// 自身为圆心 半径为r范围内敌方受到伤害 param: 半径:成长:基础伤害 r:growth:damage 
        NextHitCritical = 69,  // 下次攻击暴击一次
        SkillTypeHitTargetLessHpAddBuff = 70,   //技能作用对象血量低于ratio时，某个类型技能的结算对象添加某个buff，param:ratio:buffId:ratio 例：5000:2021:10000
        SkillTypeHitTargetDamageByOwnerMarkCount = 71,//根据自生的标记数量，对技能命中对象造成伤害 param skilltype:markid:growth:basevalue
        CureByOwnerMarkCount = 72,//根据自生的标记数量，治疗自生 param markid:growth:basevalue
        TriggerTriggeredMsg = 73, //某个trigger被触发的消息传递
        AnySkilDoDamageBeforeAddDamageOnec = 74,//任意技能造成伤害的目标增伤一次，伤害的百分比，param：成长值:百分比 例：2:500
        FleeSkilOwnerDoDamage = 75,//对闪避技能的对象造成额外伤害
        CriticalTargetAddBuffOverlay = 76,//暴击对象添加buff 叠层 param：buffId1:buffId2:buffId3
        OtherAllyRemoveRandomDebuff = 77,// 其他队友随机移除debuff
        DamageCasterDoDamage = 78,//给对自己造成伤害的caster造成伤害，param：伤害成长:伤害基础值 例：200:500
        AddSkillEnergy4LowerEnergy = 79,//给技能能量最低的队友加能量
        AllyInRangeAddBuff = 80, //半径范围内队友加buff param 半径:buffId 例如2.5:21021
        SkillTypeHitTargetAddTrigger = 81, // 某个类型技能的结算对象添加某个trigger，param：skillType:triggerId ，例：102:21021
        AddTrigger = 82, //添加某个trigger  param：triggerId
        AddTrigger4Ally = 83, //添加某个trigger给所有队友  param：triggerId
        AnySkilDamageTargetAddBuff = 84, //技能目标加BUFF  param：buffid ，例：21021 （配合TriggerMessageType.AnySkillDoDamage) 
        //CastSkillThenDead = 85, //释放技能然后死亡  
        FleeNextDamage = 86,  // 闪避下次攻击
        EnhanceTargetDebuffBuffTime = 87,  // 任意技能造成伤害的目标 延长debuff的时长 配延长的时间，param：time，例：3.5
        AnySkilDamageTargetAddMark = 88, //技能目标加Mark  param：markid ，例：7 （配合TriggerMessageType.AnySkillDoDamage) 
        HeroAddBuff = 89, //指定自己的某个Hero 加buff 格式： param：heroId:buffID 
        MonsterGenWithKillPosition = 90,//在击杀位置召怪    
        AnySkillDoDamageAddExtraDamage = 91,//任意技能造成伤害的目标追加额外伤害，param：成长值:百分比 例：0.5:500
        CureTargetDoExtraCure = 92,//治疗目标额外回复生命值 param：成长值:百分比 例：0.5:500
        AllAllyAddBuff = 93,//所有友方上buff param:buffId 例：6060111
        CriticalTargetDoExtraDamage = 94,//对暴击对象造成额外伤害 param: growth:damage 例: 0.2:500

        ExtraRatioCureOnce = 96,//治疗的目标额外治疗一次，治疗的百分比，param：成长值:百分比 例：2:500
        CureTargetAddBuff = 97,//治疗对象加buff param：buffId
        ControlTargetAddBuff = 98,//释放控制技能时目标加buff    
        ExtendDebuffTime = 99,//延长Debuff时间
        GetDeadlyHurtAddBuff = 100,//受致命伤加buff
        KillSAnySkillDoDamageTargetOnHpLessRate = 101,//任意技能命中对象血量低于百分比直接击杀
        Flash2EnemyBack = 102, // 闪现到现在的目标的背后
        AddTrigger4Enemy = 103,// 每个敌方添加trigger
        EnhanceCastedBuffParamC = 104,  // 增强caster增加buff的数值，需要增强的数值c param：buffid：Num
        CriticalDamageCureRatio = 105,//暴击伤害百分比治疗
        AddBodyEnergyOnlyForNormalSKill1 = 106,       //添加武魂真身能量 只能用于主动技能加武魂真身能量，主要是为了区分能量通知广播 param: 1
        ChangeSkillPositionFilterType = 107,//改变技能寻敌方式 param：skillid:PositionFilterType eg:101:4
        DomainEffect = 108,       // 领域生效，param：domainid ，例：2101
        RandomGetBuff = 109,//随机获得一种buff param: count:buffId|count:buffId 权重：buffId
        TargetInSkillRangeMoreDamageGreater = 110,//技能范围内目标越多，伤害越高 param: growth:multi:damage:range 成长系数:倍率:伤害：技能范围
        NormalAtkWithNatureTypeRatioDam = 111,//普攻附带某属性值一定比例的伤害 param: growth:natrueType:ratio
        SelfNaureEnhance = 112,//自身属性提升 param: natureType:value
        CureMaxHpRatioByDebuffCount = 113,//根据可净化的debuf数量恢复最大血量百分比血量 param: ratio
        EnhanceSkillEffectModelT = 114,//增强技能效果T值
        EnhanceIdSkillDamageRatio= 115,//增强某个id技能伤害百分比 param: skillId:ratio 例：101:500(5%)
        RangeEnemyDoExtraDamageByPoisonBuffCount = 116,//以自身为中心圆形范围内敌方，根据目标的中毒buff数量造成额外伤害 param: growth:damage:range 例: 0.2:500:5
        DoExtraDamageRatio2JobTypes = 117,//对某些职业照成额外伤害 param job1:增伤百分比|job2:增伤百分比 例如 1:500|2:500|3:1000|4:1000
        ClearCriticalTargetDispelBuff = 118,//清除暴击对象身上可驱散的buff
        ClearCureTargetDebuff = 119,//清除治疗对象身上所有的debuff
        AnySkillDoDamageAddTypeSkillEnergyTargetCount = 120,//技能造成伤害恢复某类型技能能量 param:技能类型单次回复能量 101:5
        AnySkilDamageCasterAddBuff = 121,//收到任意技能伤害，对给自己造成该伤害的对象加buff param:buffId
        AddBuffWithCasterIsKilledEmemy = 122,//增加一个buffcaster是击杀对象的buff（用于获得击杀对象的属性）
        SkillDoExtraDamageByNatureRatio = 123,//某ID技能附带属性值百分比的伤害，param：技能Id:属性类型:百分比 例：:2101:1:500
        AddBuffPileCount = 124,//增加buff叠加次数，param：buffId:叠加次数 例：2101:5
        TargetInSkillRangeAddBuff = 125,//技能范围内目标加buff param：buffId
        AtkHightestAllyAddBodyEnergy = 126,//给攻击力最高的友方增加能量 param:能量值
        DoExtraDamageByPoisonBuffCountTriHdl =127,//对造成伤害对象，根据目标的中毒buff数量造成额外伤害 param: growth:damage 例: 0.2:500
        EnhanceCastedControlBuffTime = 128,    // buff caster延长buff的时长 配延长的时间，param：time，例：3.5
        RangeEnemyDamageByNature = 129, //对范围内的敌人造成自身属性百分比的伤害，param：范围：属性类型：成长：基础 eg:3.5:2:1.2:500
        OwnerReplaceTriggerCreateBySoulRing = 130,//替换某个trigger  param:triggerId1:triggerId2 eg:1001:1002
        MonsterGenInRange = 131,//在范围r内召唤怪物 param 半径:怪物出生配置表id eg:6:100001
        RandomCountEnemyAddBuff= 132,//随机数量敌人加buff param 数量:buffId eg 4:23101
        EnhanceIdTypeSkillDamageRatio = 133, //永久增强某个类型技能伤害百分比 param: skillType:growth:baseValue 例：401:100:500
        SkillReadyOnDefHighestAllyFlee = 134, //防御力最高的有方闪避，自身执行技能 param skillId:cd
        UpBuffPileLimit = 135,//提升buff叠加上限制 param buffId:叠加值 eg：2101:4
        UpMarkLimit = 136,//提升buff叠加上限制 param buffId：叠加值 eg：2101:4
        SkillEffectMustHit = 137,//某个技能效果必中 param skillEffectId eg:21011
        AllyHeroAddBuff = 138,       // 友方(自己除外)者加buff buffId，param：buffid ，例：21021
        ChangeBuffNatureRatioOnCastBuff = 139,//释放buff前修改buff参数的trigger handler param：buffid：nature：Num
        OwnerRemoveTypeBuff = 140,    // Trigger所有者删除某个类型的buff buffType，param：buffId ，例：1
        AnySkillDoDamageBeforeEnhanceDamageOnce = 141,//任意技能造成伤害时增伤一次，伤害的百分比，param：成长值:百分比 例：2:500
        AddBuffOnDefHighestAllyFlee = 142,//防御力最高的有方闪避，自身增加buff param buffId:id
    }
}
