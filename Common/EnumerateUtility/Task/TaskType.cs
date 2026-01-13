namespace EnumerateUtility
{
    public enum TaskType
    {
        /// <summary>
        /// 领取任务
        /// </summary>
        GetTask = 0,
        /// <summary>
        /// 对话任务
        /// </summary>
        Talk = 1,
        /// <summary>
        /// 采集任务
        /// </summary>
        Collect = 2,
        /// <summary>
        /// 变身任务
        /// </summary>
        Change = 3,
        /// <summary>
        /// 选项任务
        /// </summary>
        Select = 4,
        /// <summary>
        /// 提交道具任务（扣除某个道具N个）
        /// </summary>
        Handin = 5,
        /// <summary>
        /// 击杀某个怪物N次
        /// </summary>
        KillMonster = 6,
        /// <summary>
        /// 主角达到某个等级
        /// </summary>
        PlayerLevel = 7,
        /// <summary>
        /// 加入阵营
        /// </summary>
        JoinCamp = 8,
        /// <summary>
        /// 购买金币N次
        /// </summary>
        BuyGold = 9,
        /// <summary>
        /// 通行证等级达到N级
        /// </summary>
        ActivityLevel = 10,
        /// <summary>
        /// 打开某个特定面板
        /// </summary>
        OpenPanel = 11,
        /// <summary>
        /// 原地制作
        /// </summary>
        Make = 12,
        /// <summary>
        /// 完成委派事件
        /// </summary>
        DelegationFinish = 13,
        /// <summary>
        /// 分解
        /// </summary>
        ItemResolve = 14,
        /// <summary>
        /// 使用消耗品
        /// </summary>
        UseConsumable = 15,
        /// <summary>
        /// 阵营膜拜
        /// </summary>
        CampWorshipRank = 16,
        /// <summary>
        /// 阵营养成
        /// </summary>
        CampStarLevel = 17,
        /// <summary>
        /// 合成
        /// </summary>
        ItemForge = 18,
        /// <summary>
        /// 伙伴升级
        /// </summary>
        HeroUpLevel = 19,
        /// <summary>
        /// N个伙伴达到某个魂师等级
        /// </summary>
        HeroLevelCount = 20,
        /// <summary>
        /// N个伙伴获得某个魂师称号
        /// </summary>
        HeroTitleLevelCount = 21,
        /// <summary>
        /// N个伙伴资质达到某个星级
        /// </summary>
        HeroAwakenLevelCount = 22,
        /// <summary>
        /// N个魂环养成达到某个等级
        /// </summary>
        SoulLinkLevelCount = 23,
        /// <summary>
        /// 穿戴N件某品质以上的魂骨
        /// </summary>
        EquipQualitySoulBoneCount = 24,
        /// <summary>
        /// 穿戴N件达到某等级的装备
        /// </summary>
        EquipEquipmentLevelCount = 25,
        /// <summary>
        /// 拥有某个职业的伙伴N个
        /// </summary>
        HeroJobCount = 26,
        /// <summary>
        /// 武魂觉醒
        /// </summary>
        HeroAwaken = 27,
        /// <summary>
        /// 出阵伙伴个数
        /// </summary>
        HeroEquipCount = 28,
        /// <summary>
        /// 天赋加点
        /// </summary>
        HeroTalent = 29,

        /// <summary>
        /// 客户端关卡
        /// </summary>
        ClientFighting = 30,
        /// <summary>
        /// 完成某个指定关卡                         num:数量||id:ID
        /// </summary>
        CompleteOneDungeon = 31,
        /// <summary>
        /// 完成某类型副本N次（一般指玩法副本，因为区分了副本等级段）  num:数量||type:typeid
        /// </summary>
        CompleteDungeons = 32,
        /// <summary>
        /// 完成指定关卡列表                num:数量||dungeon_list:id|id|id
        /// </summary>
        CompleteDungeonList = 33,
        /// <summary>
        /// 完成某类型副本N次多类型         num:数量||dungeon_types:typeid|typeid|typeid
        /// </summary>
        CompleteDungeonTypes = 34,
        /// <summary>
        /// 挖宝次数                    num:数量
        /// </summary>
        ShovelTreasureNum = 35,
        /// <summary>
        /// 领取藏宝图
        /// </summary>
        ReceiveTreasureMap = 36,


        /// <summary>
        /// 魂环吸收次数
        /// </summary>
        SoulRingAbsorb = 50,
        /// <summary>
        /// 魂环升级次数
        /// </summary>
        SoulSkillLevelUpgrade = 51,
        /// <summary>
        /// 拥有指定等级魂环
        /// </summary>
        OwnSoulRingForLevel = 52,
        /// <summary>
        /// 魂环突破次数
        /// </summary>
        SoulRingBreak = 53,
        /// <summary>
        /// 装备魂骨指定部位
        /// </summary>
        EquipSoulBoneBySlot = 54,
        /// <summary>
        /// 装备魂骨个数
        /// </summary>
        EquipSoulBone = 55,
        /// <summary>
        /// 魂骨熔炼
        /// </summary>
        SoulBoneSmelt = 56,
        /// <summary>
        /// 装备装备指定部位
        /// </summary>
        EquipEquipmentBySlot = 57,
        /// <summary>
        /// 装备装备
        /// </summary>
        EquipEquipment = 58,
        /// <summary>
        /// 装备强化次数
        /// </summary>
        EquipmentUpgrade = 59,
        /// <summary>
        /// 装备强化指定等级
        /// </summary>
        EquipmentUpgradeForLevel = 60,
        /// <summary>
        /// 装备镶嵌
        /// </summary>
        EquipmentJewel = 61,
        /// <summary>
        /// 装备镶嵌指定等级
        /// </summary>
        EquipmentJewelForLevel = 62,
        /// <summary>
        /// 装备注能达到指定数
        /// </summary>
        EquipmentInjectForNum = 63,
        /// <summary>
        /// 装备指定等级魂环
        /// </summary>
        EquipSoulRingForLevel = 64,
        /// <summary>
        /// 装备魂环个数
        /// </summary>
        EquipSoulRing = 65,
        /// <summary>
        /// 魂师称号认证N次
        /// </summary>
        HeroTitleLevelUpNum = 66,
        /// <summary>
        /// 抽卡单抽
        /// </summary>
        DrawHeroCardSingle = 67,
        /// <summary>
        /// 抽卡连抽
        /// </summary>
        DrawHeroCardContinuous = 68,
        /// <summary>
        /// 抽卡卡次
        /// </summary>
        DrawHeroCardNum = 69,
        /// <summary>
        /// 猎取魂骨
        /// </summary>
        SoulBoneShopReward = 70,
        /// <summary>
        /// 拥有指定年份魂环
        /// </summary>
        OwnSoulRingForYear = 71,
        /// <summary>
        /// 装备注能
        /// </summary>
        EquipmentInject = 72,
        /// <summary>
        /// 装备指定年份魂环
        /// </summary>
        EquipSoulRingForYear = 73,
        /// <summary>
        /// 调查指数指定值
        /// </summary>
        HuntingResearchForValue = 74,

        /// <summary>
        /// 跟随伙伴个数
        /// </summary>
        FollowHeroCount = 75,
        /// <summary>
        /// 完成日常任务次数
        /// </summary>
        DailyTaskCount = 76,
        /// <summary>
        /// 商店购买
        /// </summary>
        ShopBuyItem = 77,
        /// <summary>
        /// 爬塔
        /// </summary>
        TowerStage = 78,
        /// <summary>
        /// 秘境层数
        /// </summary>
        SecretAreaStage = 79,
        /// <summary>
        /// 装备指定位置魂环    num||slot
        /// </summary>
        EquipSoulRingBySlot = 80,
        /// <summary>
        /// 阵营建设    num
        /// </summary>
        CampBuild = 81,
        /// <summary>
        /// 伙伴重生    num
        /// </summary>
        HeroRevert = 82,
        /// <summary>
        /// 加一次好友    num
        /// </summary>
        FriendAdd = 83,
        /// <summary>
        /// 好友护持    num
        /// </summary>
        SoulRingHelpAbsorb = 84,
        /// <summary>
        /// 出战伙伴装备魂环    num
        /// </summary>
        EquipHeroSoulRing = 85,
        /// <summary>
        /// 爬塔次数    num
        /// </summary>
        TowerCount = 86,
        /// <summary>
        /// 送心    num
        /// </summary>
        FriendHeart = 87,
        /// <summary>
        /// 拟态快速战斗    num
        /// </summary>
        OnhookQuick = 88,

        /// <summary>
        /// 改名任务
        /// </summary>
        ChangeName = 89,
        /// <summary>
        /// 指定对图ID    num|id
        /// </summary>
        PushFigureComplete = 90,
        /// <summary>
        /// 拥有指定等级魂技     num||level
        /// </summary>
        SoulSkillLevelCountForLevel = 91,
        /// <summary>
        /// 完成一次爬塔
        /// </summary>
        TowerFinish = 92,
        /// <summary>
        /// 金兰好友      num
        /// </summar y>
        BrotherNum = 93,
        /// <summary>
        /// 学院答题   num
        /// </summary>
        AnswerQuestion = 94,
        /// <summary>
        /// 投入灵物  num
        /// </summary>
        PoolUseItem = 95,
        /// <summary>
        /// 投入某品质灵物 num | quality
        /// </summary>
        PoolUseQualityItem = 96,


        /// <summary>
        /// 孵化宠物
        /// </summary>
        IncubationPet = 97,
        /// <summary>
        /// 拥有指定等级魂环
        /// </summary>
        OwnEquipForLevel = 98,
        /// <summary>
        /// 魂兽技能洗练
        /// </summary>
        PetSkillBaptize = 99,
        /// <summary>
        /// 完成任务
        /// </summary>
        FinishTask = 100,
        /// <summary>
        /// 跨服海选
        /// </summary>
        CrossBattle = 101,
        /// <summary>
        /// ？只魂兽等级提升至？级        num||level
        /// </summary>
        PetCountForLevel = 102,
        /// <summary>
        /// 合成？次高级藏宝图       id
        /// </summary>
        ItemForgeForId = 103,
        /// <summary>
        /// 魂兽技能洗练
        /// </summary>
        EquipCountForQuality = 104,
        /// <summary>
        /// 魂兽技能洗练
        /// </summary>
        PetSkillBaptizeForQuality = 105,
        /// <summary>
        /// 参加百兽时空   num
        /// </summary>
        PlaySpaceTimeTower = 106,
        /// <summary>
        /// 加入学院 num
        /// </summary>
        JoinSchool = 107,
        /// <summary>
        /// 宠物突破 num
        /// </summary>
        PetBreak = 108,
        /// <summary>
        /// 贝壳奖励任务（直接领取）
        /// </summary>
        Pearl = 109,
        /// <summary>
        /// 累计充值
        /// </summary>
        TotalRecharge = 110,
        /// <summary>
        /// 抽卡卡次（所有类型）
        /// </summary>
        DrawHeroCardNumForAllType = 111,
    }

    public enum PassTaskType
    {

    }

    public enum PassTaskLoopType
    {
        Daily  = 1,
        WeekLy = 2,
    }

    public enum CheckTaskErrorType
    {
        /// <summary>
        /// 成功计数
        /// </summary>
        Success = 0,
        /// <summary>
        /// 不需要增加计数
        /// </summary>
        NoChange = 1,
        /// <summary>
        /// 采集物不符
        /// </summary>
        CollectError = 3,
        /// <summary>
        /// 提交道具不全
        /// </summary>
        ItemError = 5,

    }
}
