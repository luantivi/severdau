
namespace CommonUtility
{
    #region 技能相关枚举值
    // 技能类型
    public enum SkillType
    {
        Normal_Attack_1 = 1,   // 普攻1
        Normal_Attack_2 = 2,   // 普攻2
        Normal_Attack_3 = 3,   // 普攻3

        Normal_Skill_1  = 101,       // 1技能
        Normal_Skill_2 = 102,       // 2技能
        Normal_Skill_3 = 103,       // 3技能
        Normal_Skill_4 = 104,       // 4技能

        Common_Normal_Skill = 199,       // 通用Skill类型技能

        Common_Passive_Skill = 299, // 通用被动技能

        Body = 301,       // 必杀，武魂真身

        Body_Attack_1 = 401,    // 武魂真身下 攻击1
        Body_Attack_2 = 402,    // 武魂真身下 攻击2
        Body_Attack_3 = 403,    // 武魂真身下 攻击3
        Body_Attack_4 = 404,    // 武魂真身下 攻击4

        Captain = 501,    // 队长技

        UnContralableSkill = 601, // 不受控技能，在沉默，缴械状态下依旧可以释放
    }

    // 技能释放坐标点类型
    public enum SkillPositionType
    {
        Self_NoDirection = 1, // 技能放在自己坐标点 且朝向不发生变化, 用于客户端区分Self表现 用于圆形，整个地图
        Any = 2,  // 技能可以拖放在CastRange内的任一一点
        Target = 3, // 技能放在指定Target的坐标点
        Self_Direction = 4, // 技能放在自己坐标点 且朝向目标 用于扇形 矩形
        Self_NeedEnemy = 5, //技能放在自己坐标点，需要场上有敌人才能释放
    }

    // 如果技能的SKillPositionType 为 Tartet
    // 则通过SkillTargetPositionFilter选择Target
    public enum SkillPositionFilterType
    { 
        None = 0,      // 对于Self和Any类型的SkillPositionType， 填写0 
        HateEnemy = 1, // 使用仇恨系统返回的enemy作为目标
        NeareastEnemy = 2, // 选择举例最近的enemy作为目标
        AllyMainHero = 3, //选择当前伙伴的主角
        FarthestEnemy = 4,//选择最远的enemy作为目标
    }

    #endregion

    #region 技能结算相关枚举
    public enum SplashType
    {
        Target = 1,   // 只对target单个对象起效，不涉及技能作用范围
        Circle = 2,
        Square = 3,
        Pan = 4,
        Cross = 5,
        Map = 6,
    }

    public enum TargetType
    {
        Enemy = 1, //only enemy
        Ally = 2, //only Ally
    }

    public enum TargetFilterType
    { 
        Default = 0, // 什么都不做
        MinHp = 1, // 选取血量最少的一个
        RandomOne = 2, // 从target列表中随机一个
        NeareastEnemy = 3,// 选取最近的目标

        MaxHateRatioEnemy = 4,//选取最大仇恨系数的敌方
        MinHpRatio = 5, // 血量百分比最小的

        MaxDefEnemy = 6,//最大防御敌方
        MaxDefAlly = 7,//最大防御非敌方
        MaxAtkEnemy = 8,//最大攻击敌方
        MaxAtkAlly = 9,//最大攻击非敌方
        MinMaxHp = 10, // 血量上限最小
        MaxHateRatioNeareastEnemy = 11,//依次按ratio和neareast排序
        FarthestEnemy = 12,// 选取最远的目标
        InDebuff = 13,//目标有debuff
    }

    public enum StartType
    {
        Target = 1, // 技能的结算坐标为Target的坐标
        This = 2, // 结算坐标为释放技能者自身的坐标
        Position = 3, // 指定坐标
    }

    // 技能释放后，后续执行的逻辑
    public enum SkillAfterEventType
    { 
        None = 0,          // 什么都不做
        TargetAddBuff = 1, // Target加buff
        TargetAddTrigger = 2, // Target添加触发器
        CasterAddBuff = 3, // Caster加buff
        CasterAddTrigger = 4, // Caster加触发器
        EnhanceSkillEffect = 5,  // 强化某个技能的某个结算效果
        HeroOwnerAddBuff = 6, // 释放技能的Caster为Hero情况下 向主角加buff
        HeroOwnerAddTrigger = 7, // 释放技能的Caster为Hero情况下 向主角加trigger
        TargetInBuffAddtionalDamage = 8, // Target在某种buff状态下 则进行二次伤害
        CasterCleanAllDebuff = 9, // 清除所有debuff
        CasterSetModelRadius = 10, // Caster的半径变化
        FullUpHp = 11, // 回满血
        ReplaceSkill = 12, // param为skill id，将skill manager里与该skill相同类型的技能替换为该skill
        TargetCleanAllBuff = 13, // target清空所有增益buff
        TargetCleanAllDeBuff = 14, // target清空所有debuff
        TargetInMarkAddtionalDamage = 15, // Target由某个标记 则进行二次伤害
        Hola = 16,//光环
    }

    public enum SkillEffectEnhanceCondition
    {
		None = 0,
        HpRateGreater = 1, // 血量大于百分
        HpRateLess = 2,//血量少于百分百比
    }

    #endregion

}
