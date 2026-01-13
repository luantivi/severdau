namespace EnumerateUtility
{
    public enum TYPE
    {
        NONE = -1,
        PC = 0,
        MONSTER = 1,
        NPC = 2,
        ROBOT = 3,
        PET = 4,
        HERO = 5,
        //VPC = 6,
        //JPC = 7,
        //JPCDERIVE = 8,
        GOODS = 9,
        ALL = 10,
        FLAG = 11,
        TREASURE = 12,
        PROPBOOK = 13,
    };

    public enum FsmStateType
    {
        BASE, // 基类状态，逻辑业务不应进入此状态
        IDLE,
        RUN,
        SKILL,
        CHASE,
        DEAD,
        WAIT,

        MONSTER_BORN,   // MONSTER出生 用于播放出生动画
        MONSTER_ATTACK, // MONSTER主动攻击（包含追逐）
        MONSTER_SEARCH, // MONSTER巡逻
        MONSTER_RETURN, // MONSTER返回出生点
        MONSTER_FOLLOW, // MONSTER跟随仇恨值最高的目标（当前无可释放技能 单纯吓唬人）
        MONSTER_SURROUND,// 

        PET_WALK,       // 在主人周围散步
        PET_TRANSMIT,   // 闪现到主人身边
        PET_FOLLOW,    // 主人移动后，如果与主人距离过远则跟随
        PET_ATTACK,    //主动攻击，追击到技能范围
        PET_IDLE,      //宠物原地不动
        PET_SURROUND, // 站位包围
        PET_WALK_STRAIGHT,//走直线一段距离

        HERO_WALK,       // 在主人周围散步
        HERO_TRANSMIT,   // 闪现到主人身边
        HERO_FOLLOW,    // 主人移动后，如果与主人距离过远则跟随
        HERO_IDLE,   //伙伴原地不动
        
        //战斗中的hero多出的状态
        HERO_ATTACK, //主动攻击，追击到技能范围
        HERO_SURROUND, // 站位包围
        HERO_WALK_STRAIGHT,//走直线一段距离

        ROBOT_WALK, // 机器人散步
        ROBOT_ATTACK, // 机器人攻击
        ROBOT_SURROUND,// 机器人找站位
        ROBOT_IDLE,//机器人闲置
    };

    /// <summary>
    /// 货币类型
    /// </summary>
    public enum CurrenciesType
    {
        /// <summary>
        /// 经验
        /// </summary>
        exp = 501,
        /// <summary>
        /// 金币
        /// </summary>
        gold = 502,
        /// <summary>
        /// 钻石
        /// </summary>
        diamond = 503,

        /// <summary>
        /// 魂力
        /// </summary>
        soulPower = 504,
        /// <summary>
        /// 魂晶
        /// </summary>
        soulCrystal = 505,
        /// <summary>
        /// 魂尘
        /// </summary>
        soulDust = 506,
        /// <summary>
        /// 魂息
        /// </summary>
        soulBreath = 507,
        /// <summary>
        /// 爱心
        /// </summary>
        friendlyHeart =508,
        /// <summary>
        /// 竞技币
        /// </summary>
        arenaCoin = 509,
        /// <summary>
        /// 秘境币
        /// </summary>
        secretAreaCoin = 510,
        /// <summary>
        /// 时空力
        /// </summary>
        spaceTimePower = 511,
        /// <summary>
        /// 熔炼币
        /// </summary>
        smeltCoin = 512,    
        /// <summary>
        /// 通行证经验
        /// </summary>
        PasscardExp = 514,
        /// <summary>
        /// 军需货币
        /// </summary>
        militaryCoin = 515,
        /// <summary>
        /// 索托币
        /// </summary>
        sotoCoin = 516,
        /// <summary>
        /// 购买格子的特殊货币
        /// </summary>
        resonanceCrystal = 517,
        /// <summary>
        /// 贝壳币
        /// </summary>
        shellCoin = 518,
        /// <summary>
        /// 活动币（运营币）
        /// </summary>
        activityCoin = 519,
        /// <summary>
        /// 阵营币
        /// </summary>
        campCoin = 520,
        /// <summary>
        ///  装备返还数
        /// </summary>
        equipReturnItem = 521,
        /// <summary>
        /// 装备返还银币
        /// </summary>
        equipReturnGold = 522,
        /// <summary>
        /// 总亲密度
        /// </summary>
        travelAffinity = 523,
        /// <summary>
        ///跨服挑战擂台币
        /// </summary>
        crossChallengeCoin = 524,
        /// <summary>
        ///学院币
        /// </summary>
        schoolCoin = 525,
        /// <summary>
        /// 时空币
        /// </summary>
        spaceTimeCoin = 527,
        /// <summary>
        /// 祈愿币
        /// </summary>
        prayCoin = 528,
        /// <summary>
        /// 漂流币
        /// </summary>
        driftExploreCoin = 529,
    }

    public enum CounterType
    {
        None = 0,
        ///// <summary>
        ///// 举报
        ///// </summary>
        //TipOff = 1,
        ///// <summary>
        ///// 空间点赞次数
        ///// </summary>
        //LikeSpace = 2,
        ///// <summary>
        ///// 天梯历史最高分
        ///// </summary>
        //LadderHistoryMaxScore =3,
        ///// <summary>
        ///// 天梯总胜场
        ///// </summary>
        //LadderTotalWinNum = 4,
        ///// <summary>
        ///// 战斗金币产出计数
        ///// </summary>
        //BattleGold = 5,
        ///// <summary>
        ///// 战斗钻石产出计数
        ///// </summary>
        //BattleDiamond = 6,
        ///// <summary>
        ///// 战斗产出次数
        ///// </summary>
        //BattleReward = 7,
        /// <summary>
        /// 吐槽次数
        /// </summary>
        Suggest = 8,
        ///// <summary>
        ///// 每日答题次数
        ///// </summary>
        //DailyQuestion = 9,
        ///// <summary>
        ///// 物品关卡被邀请次数
        ///// </summary>
        //ItemGameLevelInvited = 10,
        ///// <summary>
        ///// boss 双人挑战奖励次数
        ///// </summary>
        //BossTeamReward = 11,
        ///// <summary>
        ///// 每日海图挑战次数
        ///// </summary>
        //OnePieceChallenge = 12,
        ///// <summary>
        ///// 每日海图扫荡次数
        ///// </summary>
        //OnePieceSweep = 13,
        ///// <summary>
        ///// 每日领取鱼饵
        ///// </summary>
        //GetBait = 14,
        /// <summary>
        /// 每日赠送爱心次数
        /// </summary>
        GiveHeartCount =18,
        /// <summary>
        /// 每日收获爱心次数
        /// </summary>
        TakeHeartCount = 19,
        /// <summary>
        /// 每日赠送爱心够买次数
        /// </summary>
        GiveHeartCountBuy = 20,
        /// <summary>
        /// 每日收获爱心够买次数
        /// </summary>
        TakeHeartCountBuy = 21,
        /// <summary>
        /// 阵营养成每日祝福值
        /// </summary>
        CampBlessingCount = 22,
        /// <summary>
        /// 魂师试炼金币副本挑战次数
        /// </summary>
        BenefitsGold = 23,
        /// <summary>
        /// 魂师试炼金币副本购买次数
        /// </summary>
        BenefitsGoldBuy = 24,
        /// <summary>
        /// 魂师试炼经验副本挑战次数
        /// </summary>
        BenefitsExp = 25,
        /// <summary>
        /// 魂师试炼经验副本购买次数
        /// </summary>
        BenefitsExpBuy = 26,
        /// <summary>
        /// 魂师试炼魂力副本挑战次数
        /// </summary>
        BenefitsSoulPower = 27,
        /// <summary>
        /// 冰火两仪副本购买次数
        /// </summary>
        BenefitsSoulPowerBuy = 28,
        /// <summary>
        /// 魂师试炼魂息副本挑战次数
        /// </summary>
        BenefitsSoulBreath = 29,
        /// <summary>
        /// 高原之乡副本购买次数
        /// </summary>
        BenefitsSoulBreathBuy = 30,
        /// <summary>
        /// 猎杀魂兽购买次数
        /// </summary>
        HuntingBuy = 31,
        /// <summary>
        /// 猎杀魂兽次数
        /// </summary>
        HuntingCount = 32,
        /// <summary>
        /// 整点Boss挑战次数
        /// </summary>
        IntegralBoss = 33,
        /// <summary>
        /// 整点Boss购买次数
        /// </summary>
        IntegralBossBuy = 34,
        /// <summary>
        /// 帮杀次数
        /// </summary>
        TeamHelpCount = 35,
        /// <summary>
        /// 竞技场挑战次数
        /// </summary>
        ChallengeCount = 36,
        /// <summary>
        /// 竞技场购买次数
        /// </summary>
        ChallengeCountBuy = 37,
        /// <summary>
        /// 秘境挑战次数
        /// </summary>
        //SecretAreaCount = 38,
        /// <summary>
        /// 秘境挑战购买次数
        /// </summary>
        //SecretAreaCountBuy = 39,
        /// <summary>
        /// 秘境刷新次数
        /// </summary>
        SecretAreaSweepCount = 40,
        /// <summary>
        /// 秘境刷新购买次数
        /// </summary>
        SecretAreaSweepCountBuy = 41,
        /// <summary>
        /// 稀有抽卡免费次数
        /// </summary>
        RareDrawFreeCount = 42,
        /// <summary>
        /// 时空力购买次数
        /// </summary>
        TimeSpacePowerBuyCount = 43,
        /// <summary>
        /// 成神之路体力(对弈七斗罗)
        /// </summary>
        GodPathPowerBuyCount = 44,
        /// <summary>
        /// 穿越海洋挑战次数
        /// </summary>
        AcrossOceanCount = 45,
        /// <summary>
        /// 穿越海洋购买次数
        /// </summary>
        AcrossOceanBuyCount = 46,
        /// <summary>
        /// 大斗魂场商城每日刷新次数
        /// </summary>
        ArenaShopRefreshCount = 48,
        /// <summary>
        /// 索托城商城每日刷新次数
        /// </summary>
        NormalShopRefreshCount = 49,
        /// <summary>
        /// 促销商城每日刷新次数
        /// </summary>
        PromotionShopRefreshCount = 50,
        /// <summary>
        /// 阵营建设筛子每日刷新次数
        /// </summary>
        CampBuildRefreshDiceCount = 51,
        /// <summary>
        ///阵营建设每日可购买筛子次数
        /// </summary>
        CampBuildBuyDiceCount = 52,
        /// <summary>
        /// 委派事件发放数量
        /// </summary>
        DelegateCount = 53,
        ///// <summary>
        ///// 委派事件每日购买次数
        ///// </summary>
        //DelegateBuyCount = 54,
        /// <summary>
        /// 委派事件每日刷新次数
        /// </summary>
        DelegateRefreshCount = 55,
        /// <summary>
        /// 行动力次数
        /// </summary>
        ActionCount = 56,
        /// <summary>
        /// 行动力购买次数
        /// </summary>
        ActionBuyCount = 57,
        /// <summary>
        /// 阵营宝箱领取数量
        /// </summary>
        CampBoxCount = 58,
        /// <summary>
        /// 挂机快速战斗次数
        /// </summary>
        OnhookCount = 59,
        /// <summary>
        /// 挂机快速战斗购买次数
        /// </summary>
        OnhookBuyCount = 60,
        /// <summary>
        /// 刷新商店每日刷新次数
        /// </summary>
        RefreshShopRefreshCount = 61,
        /// <summary>
        /// 阵营商店每日刷新次数
        /// </summary>
        CampShopRefreshCount = 62,
        /// <summary>
        /// 新商店1每日刷新次数
        /// </summary>
        NewShop1RefreshCount = 63,
        /// <summary>
        /// 新商店2每日刷新次数
        /// </summary>
        NewShop2RefreshCount = 64,
        /// <summary>
        /// 新商店3每日刷新次数
        /// </summary>
        NewShop3RefreshCount = 65,
        /// <summary>
        ///新商店4每日刷新次数
        /// </summary>
        NewShop4RefreshCount = 66,
        /// <summary>
        /// 新商店5每日刷新次数
        /// </summary>
        NewShop5RefreshCount = 67,
        /// <summary>
        /// 购买阵营战属性次数
        /// </summary>
        BuyCampBattleNattureCount = 68,
        /// <summary>
        /// 购买阵营战属性次数
        /// </summary>
        GetContributionCount = 69,
        /// <summary>
        /// 跨服战次数
        /// </summary>
        CrossBattleCount = 70,
        /// <summary>
        /// 跨服战购买次数
        /// </summary>
        CrossBattleBuyCount = 71,
        /// <summary>
        /// 主题Boss次数
        /// </summary>
        ThemeBossCount = 72,
        /// <summary>
        /// 主题Boss购买次数
        /// </summary>
        ThemeBossBuyCount = 73,
        /// <summary>
        /// 求援
        /// </summary>
        AskTopRankHelp = 74,
        /// <summary>
        /// 跨服boss行动力次数
        /// </summary>
        CrossBossActionCount = 75,
        /// <summary>
        /// 跨服boss行动力购买次数
        /// </summary>
        CrossBossActionBuyCount = 76,
        /// <summary>
        /// 举报次数
        /// </summary>
        TipOffCount = 77,
        /// <summary>
        /// 龙舟门票购买次数
        /// </summary>
        DragonBoatTicketBuyCount = 78,
        /// <summary>
        /// 嘉年华Boss次数
        /// </summary>
        CarnivalBossCount = 79,
        /// <summary>
        /// 嘉年华Boss购买次数
        /// </summary>
        CarnivalBossBuyCount = 80,
        /// <summary>
        /// 轮盘购买次数
        /// </summary>
        RouletteBuyCount = 81,
        /// <summary>
        /// 魂师挑战
        /// </summary>
        CrossChallengeCount = 82,
        /// <summary>
        /// 跨服挑战购买次数
        /// </summary>
        CrossChallengeBuyCount = 83,

        //TODO:Jinzi 百兽玩法 计数枚举ENum
        /// <summary>
        /// 百兽玩法购买次数（爬梯）
        /// </summary>
        SpaceTimeTowerCount = 84,
        /// <summary>
        /// 百兽玩法挑战购买次数（爬塔）
        /// </summary>
        SpaceTimeTowerBuyCount = 85,
    }

    public enum CampType
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 天斗帝国
        /// </summary>
        TianDou = 1,
        /// <summary>
        /// 星罗帝国
        /// </summary>
        XingLuo = 2
    }

    public enum CampCoin
    {
        None = 0,
        /// <summary>
        /// 粮草
        /// </summary>
        Grain = 1,
        /// <summary>
        /// 宝箱领取资格
        /// </summary>
        BoxCount = 2,
        /// <summary>
        /// 建设值
        /// </summary>
        BuildValue = 3,
        /// <summary>
        /// 积分
        /// </summary>
        BattleScore = 4
    }

    public enum PvpType
    {
        None = 0,
        Person = 1, // 个人PVP
    }

    public enum AOIType
    {
        /// <summary>
        /// 附近
        /// </summary>
        Nearby = 0,
        /// <summary>
        /// 全图
        /// </summary>
        All = 1,
    }

    // 挑战Player类型
    public enum ChallengePlayerType
    {
        Arena = 1, // 竞技场
        ForFun = 2, // 切磋玩
        Runfor = 3, //竞选
    }

    public enum ReviveType
    {
        Home = 1,
        Entrance = 2,
        Immediately = 3
    }


    public enum NPCType
    {
        Normal = 0,
        IntegralBoss = 1,//整点boss
        TransferDoor = 2,//传送门
        ThemeBoss = 3,//主题Boss
        CarnivalBoss = 4,//嘉年华Boss
    }

    public enum NotesType
    {
        Normal = 0,
        HidderWeaponItem = 101,
        SeaTreasure = 102,
        DivineLove = 103,
        StoneWall = 104,
    }

    public enum ANNOUNCEMENT_TYPE
    {
        /// <summary>
        /// 喇叭 {playerName} {playerCamp} {Content}
        /// </summary>
        SPEAKER = 1,

        /// <summary>
        /// 赠送礼物
        /// </summary>
        GIFT_GIVING = 101,
        /// <summary>
        /// 电台赠送礼物
        /// </summary>
        RADIO_GIFT_GIVING = 102,

        /// <summary>
        /// 达到封号斗罗
        /// </summary>
        MAX_HERO_TITLE_LEVEL = 201,
        /// <summary>
        /// 装备升到满级
        /// </summary>
        MAX_EQUIPMENT_LEVEL = 202,
        /// <summary>
        /// 熔炼出极品魂骨
        /// </summary>
        SMELT_BEST_SOULBONE = 203,
        /// <summary>
        /// 最高年份魂环
        /// </summary>
        MAX_YEAR_SOULRING = 204,
        /// <summary>
        /// 最高品质卷轴
        /// </summary>
        HIGHEST_QUALITY_SCROLL = 205,
        /// <summary>
        /// 狩猎魂兽中通关全部魂兽所有难度
        /// </summary>
        PASS_ALL_DIFFICULTY_HUNTING = 206,
        /// <summary>
        /// 赢得阵营战
        /// </summary>
        WIN_CAMP_BATTLE = 207,
        /// <summary>
        /// 竞技场第一
        /// </summary>
        ARENA_FIRST = 208,
        /// <summary>
        /// 抽到1张SSR
        /// </summary>
        DRAW_ONE_SSR_CARD = 209,
        /// <summary>
        /// 竞技场第一上线
        /// </summary>
        ARENA_FIRST_LOGIN = 210,
        /// <summary>
        /// 装备升到指定等级
        /// </summary>
        EQUIPMENT_UPTO_LEVEL = 211,
        /// <summary>
        /// 抽到2张SSR
        /// </summary>
        DRAW_TWO_SSR_CARD = 212,
        /// <summary>
        /// 抽到3张及以上SSR
        /// </summary>
        DRAW_THREE_ORMORE_SSR_CARD = 213,
        /// <summary>
        /// 镶嵌指定品质玄玉
        /// </summary>
        INLAY_XUANYU_LEVEL = 214,
        /// <summary>
        /// 首充
        /// </summary>
        FIRST_RECHARGE = 215,
        /// <summary>
        /// 解锁神位
        /// </summary>
        UNLOCK_GOD_TYPE = 216,
        /// <summary>
        /// 主题招募1SSR
        /// </summary>
        DRAW_UP_ONE_SSR = 217,
        /// <summary>
        /// 主题招募2SSR
        /// </summary>
        DRAW_UP_TWO_SSR = 218,
        /// <summary>
        /// 主题招募3SSR
        /// </summary>
        DRAW_UP_THREE_SSR = 219,

        /// <summary>
        /// 获得物品
        /// </summary>
        GET_FASHION = 301,
        /// <summary>
        /// 获得皮肤
        /// </summary>
        GET_HERO_SKIN = 302,
        /// <summary>
        /// 使用烟花
        /// </summary>
        USE_FIREWORK = 401,
        /// <summary>
        /// 钓鱼
        /// </summary>
        FISHING = 501,


        /// <summary>
        /// 整点boss战
        /// </summary>
        HOUR_BOSS_BATTLE = 601,

        /// <summary>
        /// 攻克boss
        /// </summary>
        HOLD_BOSS = 701,
        /// <summary>
        /// 攻克据点
        /// </summary>
        HOLD_FORT = 702,
        /// <summary>
        /// 获得额外粮草
        /// </summary>
        GET_EXTRA_GRAIN = 703,
        /// <summary>
        /// 阵营战获胜阵营通告
        /// </summary>
        CAMP_WIN= 704,

        /// <summary>
        /// 64
        /// </summary>
        CROSS_BATTLE_64 = 801,
        /// <summary>
        /// 32
        /// </summary>
        CROSS_BATTLE_32 = 802,
        /// <summary>
        /// 16
        /// </summary>
        CROSS_BATTLE_16 = 803,
        /// <summary>
        /// 8
        /// </summary>
        CROSS_BATTLE_8 = 804,
        /// <summary>
        /// 4
        /// </summary>
        CROSS_BATTLE_4 = 805,
        /// <summary>
        /// 2
        /// </summary>
        CROSS_BATTLE_2 = 806,
        /// <summary>
        /// 1
        /// </summary>
        CROSS_BATTLE_1 = 807,
        /// <summary>
        /// 周期奖励
        /// </summary>
        HIDDER_WEAPON_MAX_VALUE = 808,
        /// <summary>
        /// 特殊物品公告
        /// </summary>
        HIDDER_WEAPON_ITEM = 809,
        /// <summary>
        /// 跨服BOSS通关
        /// </summary>
        CROSS_BOSS_PASS = 810,
        /// <summary>
        /// 周期奖励
        /// </summary>
        SEA_TREASURE_MAX_VALUE = 811,
        /// <summary>
        /// 特殊物品公告
        /// </summary>
        SEA_TREASURE_ITEM_2 = 812,
        /// <summary>
        /// 特殊物品公告
        /// </summary>
        SEA_TREASURE_ITEM_3 = 813,
        /// <summary>
        /// 乾坤问情物品
        /// </summary>
        DIVINE_LOVE_ITEM = 814,
        /// <summary>
        /// 周期奖励
        /// </summary>
        DIVINE_LOVE_MAX_VALUE = 815,
        /// <summary>
        /// 昊天石壁物品
        /// </summary>
        STONE_WALL_ITEM = 816,
        /// <summary>
        /// 昊天石壁
        /// </summary>
        STONE_WALL_MAX_VALUE = 817,

        /// <summary>
        /// 64
        /// </summary>
        CROSS_CHALLENGE_64 = 821,
        /// <summary>
        /// 32
        /// </summary>
        CROSS_CHALLENGE_32 = 822,
        /// <summary>
        /// 16
        /// </summary>
        CROSS_CHALLENGE_16 = 823,
        /// <summary>
        /// 8
        /// </summary>
        CROSS_CHALLENGE_8 = 824,
        /// <summary>
        /// 4
        /// </summary>
        CROSS_CHALLENGE_4 = 825,
        /// <summary>
        /// 2
        /// </summary>
        CROSS_CHALLENGE_2 = 826,
        /// <summary>
        /// 1
        /// </summary>
        CROSS_CHALLENGE_1 = 827,
        /// <summary>
        /// 神域赐福
        /// </summary>
        DOMAIN_BENEDICTION = 828,
        /// <summary>
        /// GM系统公告
        /// </summary>
        SYSTEM = 1000,
        /// <summary>
        /// 客服系统公告 
        /// </summary>
        CUSTOM_SYSTEM = 1001,
    }


    public enum CampBattleAnnouncementType
    {
        None  =1, //空
        Monster = 2,//怪物
        Defender = 3,//有人
        GiveUp = 4,//弃
        Inspire = 5 //鼓舞
    }

    public enum ActivityType
    {   
        /// <summary>
        /// 猎杀魂兽
        /// </summary>
        Hunting = 1,
        /// <summary>
        /// 整点boss
        /// </summary>
        HourBoss = 2,
    }

    public enum DropItemReason
    {
        PVPDie = 1,
    }

    public enum FamilyContentType
    {
        Declaration = 1,
        Notice = 2
    }

    public enum ChatChannel
    {
        System = 0,
        World = 1,
        Recruit = 2,
        Team = 3,
        Camp = 4,
        Family = 5,
        Person = 6,
        Speaker = 7,
        PersonSystem = 8, //私聊中的系统代发消息
    }

    public enum OnlineState
    {
        CLOSE = 0, // 关闭
        NORMAL = 1, // 流畅
        HOT = 2, // 拥挤
        VERY_HOT = 3 // 火爆
    }

    public enum RedPacketType
    {
        World = 1,
        Camp = 2,
        Family = 3,
    }

    public enum ChestState
    {
        CD = 1, //倒计时
        CanUnlock = 2, //可以解锁
        WinProgress = 3,//胜场进度条
        CanOpen = 4, //可以打开
        Lock = 5,//锁定状态
    }

    /// <summary>
    /// 筛选录像类型
    /// </summary>
    public enum VedioFilterType
    {
        /// <summary>
        /// 胶着
        /// </summary>
        Tough = 1,
        /// <summary>
        /// 快速
        /// </summary>
        Fast = 2,
    }

    /// <summary>
    /// 推荐录像类型
    /// </summary>
    public enum RecommentVedioType
    {
        /// <summary>
        /// 个人
        /// </summary>
        Personal = 0,
        /// <summary>
        /// 1v1
        /// </summary>
        Single = 1,
        /// <summary>
        /// 2v2
        /// </summary>
        Team = 2,
    }

    /// <summary>
    /// 举报类型
    /// </summary>
    public enum TipOffType
    {
        All = 0, // 全部
        Name = 1,//昵称违规
        Porn = 2, // 色情
        Cheat = 3, // 诈骗
        StealTrade = 4, // 盗号交易
        AD = 5, // 广告     
        Others = 6, // 其他
    }

    public enum LiftState
    {
        Down = 1, // 停在下面
        GoingUp = 2, // 上升中
        Up = 3, // 停在上面
        GoingDown = 4, // 下降中
    }

    public enum MapLayer
    {
        Invalid = -1,
        Square = 0, // 平层
        Up = 1, // 上路
        Down = 2, // 下路
    }

    public enum FreezeState
    {
        Normal = 0,
        Freeze = 1,
        ForeverFreeze = 2
    }

    public enum FireworkType
    {
        Small = 1,
        Middle = 2,
        Big = 3,
        Lucky = 4,
    }

    public enum WaitStreamState
    {
        Normal = 0,
        Half = 1,
        Quarter = 2,
        IGNORE = 3
    }


    public enum FriendlyHeartCountType
    {
        Give,
        Take
    }

    public enum MixSkillState
    {
        Stopped = 1,
        Started = 2,
    }

    public enum ActivityPlayType
    {
        Normal = 1,
        High = 2,
    }

    public enum ItemWarehouseType
    {
        SoulRing = 1,
    }

    public enum AnswerQuestionType
    {
        School = 1,
    }
}
