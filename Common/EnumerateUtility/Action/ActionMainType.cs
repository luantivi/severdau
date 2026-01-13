namespace EnumerateUtility
{
    /// <summary>
    /// 玩家行为类型
    /// </summary>
    public enum ActionMainType
    {
        None = 0,

        /// <summary>
        /// 获得角色
        /// </summary>
        GainHero = 1,
        /// <summary>
        /// 养成
        /// </summary>
        TrainHero = 2,
        /// <summary>
        /// 主线任务
        /// </summary>
        MainTask = 3,
        /// <summary>
        /// 秘境进度
        /// </summary>
        SecretArea = 4,
        /// <summary>
        /// 付费行为
        /// </summary>
        Pay = 5,
        /// <summary>
        /// 活动
        /// </summary>
        Activity = 6,
        /// <summary>
        /// 回归
        /// </summary>
        Back = 7
    }

    public enum ActionType
    {
        None = 0,

        // 1-50 ActionMainType = GainHero 获得角色
        GainQualityHeroNum = 1,//获取某个品质的card，param1:品质  param2: 数量  ssr:2，ur:1 举例：
        GainIdLimitHero = 2,//获取某个固定id的hero

        // 51-100 ActionMainType = TrainHero
        ResonancePosCount = 51,//共鸣角色数量
        Resonance = 52,//共鸣
        PerHeroAdvance = 53,//每个hero进阶
        HeroSoulRingYear = 54,//某个英雄装备魂环达到年限
        HerosSoulRingLevel = 55,//某几个英雄魂环强化等级
        GotQualitySoulBone = 56,//获得某品质魂骨
        GotQualityEquipment = 57,//获得某品质装备
        EquipmentTrain = 58,//某件装备强化达到某阶段
        HeroEquipmentTrain = 59,//某个Hero所有装备强化达到某阶段
        HeroEquipmentInject = 60,// Hero装备镶嵌一套某品质玄玉
        OneQualityHeroAdvanceAction = 61,//某个品质的hero首次达到某星级

        // 101-150 ActionMainType = MainTask
        MainTask = 101,//主线任务

        // 151-200 ActionMainType = SecretArea
        SecretArea = 151,//秘境进度

        // 201-250 ActionMainType = Pay
        BuyAllDailyGiftBag = 201,//日礼包
        BuyAllWeeklyGiftBag = 202,//周礼包
        BuyAllMonthlyGiftBag = 203,//月礼包
        BuyAllFirstPayDiamond = 204,//买光所有首充钻石
        PayActive = 205,//活动付费，购买某个id的充值项目

        // 251-300 ActionMainType = Activity
        OpenNewServer = 251,//开新服
        OnlineHighest = 252,//在线人数达到最高

        // 301-350 ActionMainType = Back
        BackMoreThanDayes = 301,//回归as

        DailyTaskFinishCount = 401,//每日任务完成次数
        DailyDiamondCostCount = 402,//每日钻石消耗
        BuyTheLastTimingLimitGift = 403,//购买最后一个限时礼包
    }

    public enum ActionFrequence
    {
        /// <summary>
        /// 仅仅出现一次
        /// </summary>
        Once = 1,
        /// <summary>
        /// 每个角色一次
        /// </summary>
        HeroOnce = 2,
        /// <summary>
        /// 每天一次
        /// </summary>
        Daily =3,
        /// <summary>
        /// 每周一次
        /// </summary>
        Weekly = 4,
        /// <summary>
        /// 每月一次
        /// </summary>
        Monthly = 5,
        /// <summary>
        /// 每个阶段触发一次（每n次触发一次）
        /// </summary>
        Stage = 6,
        /// <summary>
        /// 按照时间重置
        /// </summary>
        Time = 7
    }

    public enum TimingGiftType
    {
        None = 0,
        /// <summary>
        /// 角色获取
        /// </summary>
        GainCharacter = 1,
        /// <summary>
        /// 角色升级
        /// </summary>
        LevelUp = 2,
        /// <summary>
        /// 角色突破
        /// </summary>
        Break = 3,
        /// <summary>
        /// 魂环
        /// </summary>
        SoulRing = 4,
        /// <summary>
        /// 魂环升级
        /// </summary>
        SoulRingLevelUp = 5,
        /// <summary>
        /// 魂环突破
        /// </summary>
        SoulRingBreak = 6,
        /// <summary>
        /// 银币
        /// </summary>
        Gold = 7,
        /// <summary>
        /// 钻石
        /// </summary>
        Diamond = 8,
        /// <summary>
        /// 魂骨
        /// </summary>
        SoulBone = 9,
        /// <summary>
        /// 装备强化
        /// </summary>
        EquipmentUpgrade = 10,
        /// <summary>
        /// 装备充能
        /// </summary>
        EquipmentInject = 11,
    }

    public enum PlayType
    {
        /// <summary>
        /// 招募
        /// </summary>
        Draw = 1,
        /// <summary>
        /// 挂机，拟态训练
        /// </summary>
        OnHook = 2,
        /// <summary>
        /// 猎杀魂兽
        /// </summary>
        Hunting = 3,
        /// <summary>
        /// 兽袭，整点boss
        /// </summary>
        IntegralBoss = 4,
        /// <summary>
        /// 高原之乡
        /// </summary>
        BenefitSoulPower = 5,
        /// <summary>
        /// 冰火两仪 
        /// </summary>
        BenefitSoulBreath = 6,
        /// <summary>
        /// 秘境
        /// </summary>
        SecretArea = 7,
        /// <summary>
        /// 阵营建设
        /// </summary>
        CampBuild = 8,
        /// <summary>
        /// 阵营战
        /// </summary>
        CampBattle = 9,
    }
}
