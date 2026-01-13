using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum ErrorCode
    {
        Success = 1,
        Fail = 2,

        NoTeam = 3,
        MapTeamLimit = 4,
        NotTeamCaptain = 5,
        TeamFull = 6,
        TeamInviterOffline = 7,
        TeamAlreadyInvite = 8,
        CapInDungeon = 9,//队长在副本中不允许跟随
        LevelLimit = 11,
        KickMemberNotInTeam = 13,
        NoTeamType = 14,
        TeamMemberOffline = 15,
        TeamMemberLevelLimit = 16,
        SameTeamType = 17,
        MemberNotInTeam = 18,
        AnswerJoinMemberInOtherTeam = 19,
        InDungeon = 20,
        HeroLevelLimit = 21,
        //MapNotRevive = 22, // 当前地图不允许复活
        //ReviveCountLimit = 23, // 复活次数达到上限
        //ReviveTimeNotReached = 24, // 复活时间未到
        DiamondNotEnough = 25, // 钻石不足
        CurrenciesMaxLimit = 26, // 货币达到上限
        NoCamp = 27, // 无阵营
        //系统频道
        NoChat = 28,
        //家族频道
        NoFamily = 29,
        //家族频道
        ChatLimit = 30,
        //NotSameCamp = 30, // 阵营不符
        //TeamBossAlreadyRecord = 32, // 已经成功申请
        //NotSpeaker = 33, // 非喇叭
        //NoItem = 34, // 背包中无该物品
        //SpeakerContentTooLong = 35, // 喇叭内容过长
        //FamilyNotExist = 36, // 不存在该家族
        //InFamily = 37, // 已有家族
        //FamilyMemberCount = 38, // 家族成员已达上线
        //GoldNotEnough = 39, // 金币不足
        //BadFamilyName = 40, // 家族名非法
        //FamilyNameTooLong = 41, // 家族名过长
        //FamilyNameExist = 42, // 家族名已存在
        //FamilyTitleLimit = 43, // 家族权限不足
        //NotInFamily = 44, // 当前无家族
        //NotInFamilyApplyList = 45, // 未申请加入该家族
        //MemberNotExist = 46, // 成员不存在
        //FamilyTitleFull = 47, // 该家族职位满员
        //FamilyChief = 48, // 家族族长
        //MemberNotInFamily = 49, // 成员不在家族中
        //FamilyBlessCount = 50, // 家族祈祷次数不足
        //FamilyContentLength = 51, // 内容过长
        //BadWord = 52, // 敏感词
        //FamilyPracticeNotExist = 53, // 家族修炼不存在
        //FamilyLevel = 54, // 家族等级限制
        //FamilyContributionNotEnough = 55, // 家族贡献不足
        ItemNotEnough = 56, // 物品不足
        AlreadyApplyFamily = 57, // 已申请该家族
        TeamInDungeon = 58, // 队伍已经进入副本
        //InvalidGiftCode = 59, // 兑换码错误
        //CatchOfflineClose = 60, // 断线重连关闭
        //FamilyNameNumber = 61, // 家族名不允许纯数字
        NameLength = 62, // 名字过长
        //NoOfflineReward = 63, // 没有离线奖励
        //InSameMap = 64, // 在同一张地图内
        //NoRank = 65, // 没有排名
        //AlreadReceived = 66, // 已领取
        //NotArenaFirst = 67, // 不是竞技场第一名
        //NotCampLeader = 68, // 不是阵营领袖
        NotOpen = 69, // 未开启
        Maintaining = 70, // 维护中
        //NotFamilyWarMember = 70, // 不是家族战冠军成员
        //NotFamilyWarLeader = 71, // 不是家族战冠军族长
        CharNotExist = 72, // 角色不存在
        ServerNotExist = 73, // 服务器不存在
        NotNativeLanguage = 74, // 不是韩语 英文 数字之外的字符
        SpecWord = 75, // 特殊字符
        NoRedPacket = 76, // 红包抢光
        RedPacketAlreadyGrapped = 77, // 已抢过该红包
        VipLimit = 78, // 等级不足
        NoMarried = 79, //未婚
        EndWedding = 80, //婚礼结束不能使用喇叭
        MarriedTimeError = 81, //婚礼结束不能使用喇叭
        LeaveFamilyTimeError = 82, //离开家族后冷却时间未到不能从新加入家族
        AlreadyLogin = 83, // 已经登录
        BadPassword = 84, // 密码错误
        AlreadyRegisted = 85, // 已经注册过
        NotCreating = 86, // 未创建
        NameExisted = 87, // 名字已存在
        Unknown = 88, // 通用错误码
        MapNotMounted = 89, // 没有挂载该地图
        FullPC = 90, //地图满人

        CasterIsFighting = 91,//发起者正在战斗
        CasterIsMatching = 92,//发起者正在匹配战斗
        CasterNotFindHero = 93,//发起者未找到英雄
        CasterNotFindSkill = 94,//发起者未找到技能
        CasterOffline = 96,//发起者离线
        CasterNotFind = 97,//发起者未找到

        TargetIsFighting = 98,//目标正在战斗
        TargetIsMatching = 99,//目标正在匹配战斗
        TargetNotFindHero = 100,//目标未找到英雄
        TargetNotFindSkill = 101,//目标未找到技能
        TargetOffline = 102,//目标离线
        TargetNotFind = 103,//目标未找到

        MatchingTypeError = 104,//匹配类型错误
        NotFindBattleServer = 105,//未找到战斗服务器
        NotInFighting = 106,//不在战斗状态
        NotInMatching = 107,//不在匹配状态

        BadQueueIndex = 108, // 队列不存在
        InQueue = 109, // 在队列中
        HeroNotExist = 110, // 英雄不存在
        SkillNotExist = 111, // 技能不存在
        NoData = 112, // 配表不存在
        MaxLevel = 113, // 最大等级
        NotEnough = 114, // 材料不足
        CommentNotExist = 115, // 评论不存在
        LengthLimit = 116, // 长度不合法
        BadWord = 117, // 输入内容包含非法内容
        GoldLimit = 118, // 金币不足

        //
        ChestInCD = 119,//宝箱队列在CD
        WinCountNotEnough = 120,//胜场数不足
        ChestDiamondOpen = 121,//钻石开箱
        ChestIsNotUnlock = 122,//宝箱未解锁
        ChestUnknowError = 123,//未知错误
        ClientTimeError = 124, //客户端时间错误

        HasEmailTask = 125,//领取失败，提示已经含有邮件任务，先做完邮件任务再领取任务
        HeroSkinNotExit = 126, // 英雄皮肤不存在
        MaxCount = 127, // 已达到数量上限

        //ITEM
        NotFoundItem = 128,//没有找到指定物品
        Already = 129, // 已做过

        ItemNotEffective = 130,//物品还未生效，不可使用
        ItemExpiration = 131,//物品过期失效

        //Friend
        FriendExist = 132, //好友重复添加
        FriendListFull = 133,//好友列表已经满
        FriendRequestExist = 134, //重复申请
        HisFriendListFull = 135,//对方好友列表已经满
        CasterWaitingChallenge = 136,//发起者 请求挑战状态
        TargetWaitingChallenge = 137,//目标  请求挑战状态
        FriendAddSuccess = 138, //成功添加为好友

        NotExist = 140, // 通用错误码 不存在
        InvalidAccount = 141, // 帐号名不对
        NotInMap = 142, // 不在地图中



        //push
        RegistIdUpdateFail = 143, //极光registrationId  修改失败
        BadVersion = 144, // 版本不对

        //屏蔽名单
        InBlack = 145, //在自己黑名单
        InTargetBlack = 146, //在对方黑名单
        BlackListFull = 147, //黑名单满

        NotHisFriend = 148, //你不是对方好友

        //检查token字段
        BadToken = 149,//token不正确

        //InviteFightingNotFind = 149, //没有匹配到
        InviteFightingRejectOrIsFighting = 150, //拒绝或者进入战斗
        InviteFightingTimeOut = 151, //组队邀请超时失效
        ChallengeTimeOut = 152, //切磋邀请超时失效


        //Guild
        NoGuildCoin = 153, //未选择会徽
        BadGuildName =154, //非法公会名
        GuildNameExist = 155, //公会名已被注册

        //认输
        //CanNotSurrender=156,//不可以认输
        MapClose = 157,
        TwoVsTwo = 158,
        NotClosed = 159,

        NotInTeam = 180,//不在组队状态

        //Treasure
        TreasureMapIsUsing = 181,//宝图还未使用结束

        //合成系统
        NoComposeInfo = 182,

        //boss
        NotOnTime =183, //错误的时间段

        //SDK
        SDKCheckFailed = 184,

        //Pet
        NotSummoned = 185, // 未召唤
        AlreadySummoned = 186, // 已召唤

        NoHeroInfo = 187, // 没有英雄信息
        HeroStateError = 188, // 英雄状态错误
        NoHeroLevelInfo = 189, // 没有等级配置
        NoCoin = 190, // 货币不足

        //soulbone
        SmeltFail = 191,//熔炼失败
        NoItemInfo = 192,//没有物品信息
        AddToBagFail = 193,//加入背包失败
        NoSuchItem = 194,//未找到该物品

        //bag
        CanNotResolve = 195,//不能分解
        BagSpaceNotEnough = 196,//背包空间不足
        CanNotCompose = 197,//不能合成
        CanNotForge = 198,//不能打造
        CanNotSell = 199,//不能出售
        CanNotUse = 200,//不能使用
        MaxBagSpace = 201,//达到背包最大空间


        //好友送心
        FriendTakeHeartFail = 202, //好友收心失败
        ChatTargetOffline =203,

        //阵营
        NotAllowed = 204,//不允许的操作
        InRank =205,//在榜上

        //Team
        InTeam = 206,
        DungeonMemberCountLimit = 207,//组队副本人数限制
        NotInDungeon = 208,//不再副本中
        RelivePlayerNotInDungeon = 209,//复活对象不再副本中
        RelivePlayerNotDead = 210,//复活对象没有死亡
        ReliveDrugNotEnough = 211,//复活药水不够
        ReliveTimeCD = 212,//复活CD
        SendTeamHelpTooQuick = 213,//太频繁
        CanNotFlowSelf = 214,//不能跟随自己
        CaptainNotInTeam = 215,//队长不再队伍中
        TeamMemberInDungeon = 216,//队员在副本中
        TeamMemberOfflineOfDungeon = 217,//队员离线不能创建副本
        CapDungeonLevelLimit = 218,//队长所在副本等级限制
        CapMapTeamLimit = 219,//队长所在地图不允许跟随

        // Dungeon
        CreateDungeonFailed = 220,
        IsTransforming = 221,
        TeamInDungeonChangeCap = 222,//队伍在副本中不能移交队长
        ChapterTaskNotFinish = 223,//章节任务未完成不允许组队
        TeamMemberChapterTaskNotFinish = 224,//队友章节任务未完成不允许组队
        InviterChapterTaskNotFinish = 225,//邀请队友章节任务未完成不允许组队
        FriendNotOpenDungeon = 226,//好友暂未开启该副本
        FriendResearchNotEnough = 227,//好友探索度不够
        TeamMemberChapterLimit = 228,//队员章节未开启
        AskTopRankCountNotEnough = 229,//江湖求援次数不够

        //soulring
        WaitAwaken = 230,
        SoulDustNotEnough = 231, // 魂尘不足
        GoldNotEnough = 232, // 金币不足
        SoulBreathNotEnough = 233, // 魂息不足
        SoulRingSwapYearWrong = 234, //魂环替换年份错误
        SoulRingABLevelLimit = 235, //魂环觉醒等级未达到
        SoulRingABHeroLevelLimit = 236, //英雄等级未达到该魂环要求
        SoulRingOwnMonsterRepeated = 237, //重复吸收相同怪的魂环
        SoulRingNotExist = 238,//魂环不存在
        SoulRingOnAbsort = 239,//魂环正在吸收中

        //Equipment
        NoEquipment  = 240,
        InjectionSlotNotOpen = 241,
        NoInjectionSlot =242,
        NoInjectionJewelChoose = 243, //没有珠宝信息
        NotEnoughJewel = 244,//珠宝不够
        EquipmentCracked = 245,
        EquipmentRollBack = 246,
        SlotLevelLimit = 247,

        //dungeon
        ChallengeCountNotEnough = 250,//挑战次数不足
        JobNotPermission = 251,//职业限定
        MaxBuyCount = 252,//购买上限
        DungeonNotOpen = 253,//副本未开启
        NoCrossPreliminary = 254,//没有参加海选

        //delegation
        BasicReward = 260,//基础奖励
        MaxDelegteCount = 261,//每日委派次数可能达到的上限
        DelegateCountNotEnough = 262,//剩余委派次数不足

        //IntegralBoss
        KilledIntegralBoss = 270,//击杀过该Boss

        //chat
        NumIsZero = 280,//购买数量为0
        NotOnSale = 281,//不在售
        PassLevelNotEnough = 282,//通行证等级不够      

        // 战斗
        Dead = 301,   // 死亡
        CheckSkillFailed = 302, // 释放技能检查未通过
        NoSuchHero = 303, // 伙伴不存在
        ReviveHeroNotDead = 304, // 复活的伙伴未死亡
        CanNotReviveSelf = 305, // 不能复活自己


        // 竞技场
        RankLevelNotEnough = 400,//段位等级不够     
        AlreadyGetRankLevelReward = 401,//已经领取过段位奖励
        NotFindChallengerInfo = 402,//挑战者信息没有找到     
        NotFindRobotInfo = 403,//机器人信息没有找到
        ChalllengeTimeError = 404,//挑战时间不正确
        SaveSameHeroId = 405,//保存相同Hero

        //抽卡
        NoDrawType = 420,//没有找到抽奖系统    
        NoFreeDraw = 421,//没有免费抽奖    
        NoItemDraw = 422,//没有兑换券抽奖   
        NoCostDraw = 423,//没有兑换券抽奖 
        NoHeroCombo = 424,//没有找到羁绊  
        SameHeroCombo = 425,//没有找到羁绊  

        //秘境副本
        NotFindModel = 500,//没有该关卡
        SweepCountNotEnough = 501,//扫荡次数不够
        CanNotSweepSecretArea = 502,//当前关卡不能扫荡
        SecretAreaHadPassed = 503,//当前关卡已经通关
        SecretAreaNeedPassLast = 504,//需要先通过上一关
        SecretAreaCoinUpperLimit = 505,//秘境币达到上限

        //商店
        ShopBuyItemLimit = 509,//商品购买数量限制
        ShopCannotRefresh = 510,//商店不允许刷新
        SoulBoneShopNeedReward = 511,//魂骨商店需要先领取奖励
        SoulBoneShopNeedRefresh= 512,//魂骨商店需要先刷新出奖励

        //章节
        ChapterNotOpen = 506,//当前章节未开启
        ChapterNotExitTheReward = 507,//当前章节不存在该奖励
        ChapterHadReward = 508,//已经下发了该奖励
        ChapterProgressNotEnough = 513,//章节进度不够
        SpaceTimePowerNotEnough = 514,//时空力不足
        ChapterDungeonHadPassed = 515,//已经通关了
        DungeonHadNotPassed = 516,//未通关
        EarlierTaskNotFinished = 517,//前置任务未完成
        ChapterRewardHadGived = 518,//已经下发了奖励

        //Team 
        HeroNumMinLimit = 519,//伙伴数量最小限制

        //成神之路
        AffinityNotEnough = 520,//亲和力不够
        GodPathNoThisTask = 521,//没有该任务
        GodPathThisTaskFinished = 523,//该任务已经完成
        GodPathMaxStage = 524,//该hero达到最大阶段
        GodPathTrainHPNotEnough = 525,//炼体hero血量不足
        GodPathTrainFinished = 526,//hero炼体完成
        GodPathPowerNotEnough = 527,//体力不足
        GodPathTaskNotAllFinished = 528,//当前阶段有任务未完成
        GodPathTaskAllFinished = 529,//当前阶段已经完成
        GodPathCurrStageNotOpen = 530,//当前阶段未开启
        GodPathThisTaskNotFinished = 531,//该任务未完成
        GodPathHadGodTaskReward= 532,//该任务奖励已经领取
        GodPathWinCountNotEnough = 533,//胜利场次不够
        GodPathFightIsNotWin =534,//当前战斗未获得胜利
        GodPathAffinityFull = 544,//亲和力已满
        GodPathShieldHadBuy = 545,//当前阶段买过盾
        GodPathHaertNotFull = 546,//当前阶段买过盾
        GodPathCurrPuzzleLighted = 547,//当前已经点亮
        NeedPassLowDiffcuteDungeon = 548,//需要先通关低难度副本
        CanNotSweepAccrossOcean = 549,//当前关卡通关后才可以扫荡
        GodPathHeightResCountNotEnough = 550,//登高次数不够
        GodPathHeightItemError = 551,//道具非法
        GodPathHeightControlIllegale = 552,//控制点数非法
        GodPathHeightNeedToGrid = 553,//需要先到达该格子
        GodPathHeightNoReward = 554,//没有该格子奖励
        GodPathHeightNeedBuy = 555,//需要先购买然后才能继续领奖
        GodPathHeightHadGotAllReward = 556,//已经领取了所有奖励
        GodPathHeightHadBought = 557,//已经购买过
        GodPathHeightHadUsed = 558,//已经使用过，存在当前状态，需要先消耗掉

        //防沉迷
        Addiction = 601, //因为防沉迷系统不允许登录
        AddictionKick = 602,//因为防沉迷系统踢下线
        //SDK
        SDKError = 610,//因为sdk未通过

        //passcard
        MaxPasscardLevel = 620,
        PasscardNotComplete = 621,

        //许愿池
        WishPoolAlreadyUsed = 630,

        //阵营建设
        DiceCountNotEnough = 640,

        //阵营战
        CampBattlNotOpen = 641,
        ActionCountNotEnough = 650,//行动力不足
        PleaseAttackFollowerFrist = 651 , //需先打小怪
        DungeonAlreadyHold = 652, //副本已经被攻占领
        FortAlreadyHold = 653,      //据点已经被占领
        GrianNotEnough = 654, //粮草不足
        CanNotBeAttack = 655, //不可被攻击
        CampFortInCD = 656, //据点攻击冷却
        NotInRank = 657, //不在排行榜中
        BadDungeonId = 658,//非法副本id
        CampFortNotInCD = 659, //据点不在攻击冷却

        //爬塔
        TowerNeedPassed = 660,//需要先通关
        TowerHadRewarded = 661,//已经领取过奖励
        TowerNotOpen = 662,//未开启
        TowerShopBuyed = 663,//已经购买过
        TowerEquipDeadHero = 664,//不能上阵死亡伙伴

        //bag
        UseItemLevelLimt = 665,//等级不够不能使用
        HeroJobLimited= 666,//职业限制

        //挂机
        RewardCountNotEnough = 670,//快速战斗次数不够
        OnhookRewardLimit = 671,//limt限制，未开启

        //推图
        PushFigureTaskFinished = 680,//当前管卡已完成
        PushFigureNeedFinishBefore = 681,//需要完成之前关卡
        PushFigureNotOpening= 682,//当前关卡未开启

        //礼包码
        TypeCodeAlreayUse = 690,//该类礼包码已使用
        NotOnRightTime = 691,//时间不对
        ChannelError = 692,//渠道信息错误  
        CodeNotExist = 693,//礼包码不存在 
        CodeUseMaxCount = 694,//最大使用次数限制   

        //武魂共鳴
        HeroInResonanceList = 700, //武魂在共鳴隊列

        TowerPassAll = 710,//已通关
        TowerFormationNoHero = 711,//没有上阵伙伴
        TowerNoDeadHero = 712,//没有阵亡伙伴
        TowerHaveNoCachedBuff = 713,//没有可选择buff

        HuntingResearchNotEnough = 720,//调查指数不够
        HuntingCurrNotPassedCanNotSweep = 721,//当前关未通关不能扫荡
        HuntingSweepCountNotEnough= 722,//猎杀魂兽扫荡次数不够


        CurDungeonCanNotSkipBattle = 723,//当前副本不能跳过战斗
        CanNotSkipBattle = 724,//不能跳过战斗

        //金兰
        FriendBrotherListFull = 751,  //好友金兰列表已经满
        NotFriendBrotherListFull = 752,  //不是金兰
        OfflineBrotherOnline = 753,//离线好友上线
        InviteOfflineBrotherSuccess = 754,//邀请离线义结金兰好友成功
        AskTopRankHelpTargetOffline = 755,//江湖求援对象离线

        //成神
        HaveNotThisGodType = 760,//当前伙伴没有该神位
        ThisGodTypeLimited = 761,//该神位解锁条件未达到
        ThisGodTypelocked = 762,//该神位已经解锁
        ThisGodTypeUnlocked = 763,//该神位未解锁

        //挖宝
        NotHavePuzzleInfo = 771,//当前没有拼图信息

        //主题通信证/主题Boss
        NotBought = 780,//未激活
        AlreadyGot = 781,//已领取
        NotReach = 782,//未达标

        HuntingActivityUnlocked = 790,//猎杀魂兽活动，当前管卡已经解锁
        NoDefensiveQueew = 791,//未设置防守阵容

        RebateHadReward = 800,//返利奖励已领取
        RebateServerLimited = 801,//当前服务器不能领取返利
        RebateNotStart = 802,//返利未开启
        RebateEnd = 803,//返利未开启
        HaveNoRebate = 804,//当前账号没有返利

        HaveNoThisReward = 805,//没有该奖励
        ActivityFinishStateHadReward= 806,//该奖励已领取


        AlreadyReceived = 810,//已领取
        NotReachTime = 811,//时间未到
        MonthCardOpened = 812,//月卡已开启
        
        SoulRingYearNotEnough = 820,//魂环年限不够

        GardenScoreNotEnough = 830,//积分不够不能领取
        GardenScoreRewarded = 831,//该积分奖励以领取
        GardenShopNotOpen = 832,//兑换商店没有开启

        SoulBoneHaveNoSpecRepeat = 840,//没有可以替换的特殊效果
        CurrenciesNotEnough = 841,
        SoulBoneNotWardAble = 842,//包含不可穿戴魂骨

        IslandHighFinished = 850,//登高完成完成
        IslandHighControlNumError = 851,//遥控骰子点数错误
        IslandHighHadRewarded = 852,//领取过该奖励
        IslandHighGridNotEnough = 853,//登高层数不够

        //V商城
        NotFindRechargeItemId = 860, //品相错误
        NotFindRechargeItemPrice = 861, //价格错误
        OrderNumberRepeated = 862, //订单重复

        //三叉戟
        TridentNotOpen = 870,//三叉戟活动未开启
        TridentRewarded = 871,//领取了该奖励
        TridentHaveNoThisReward= 872,//无法领取该奖励
        TridentShovelNotEnough= 873,//铲子数量不足
        TridentShovelNotFindGift= 874,//没有找到产品ID
        TridentShovelRechargeReward= 875,//不能购买RechargeReward
        TridentShovelRechargeIdError= 876,//RechargeId错误

        //海岛挑战
        IslandChallengeWinCountNotEnough = 880,//胜利场次不够
        IslandChallengeNeedSetHeroPos = 881,//需要先设置出站队伍
        IslandChallengeCannotSetPos = 882,//不能调整队伍

        //嘉年华
        NotReachGetCondition = 890,//未达领取条件


        //漫游
        HeroHasActivate = 900,//已经激活
        HeroIsTravel = 901,//正在游历
        HeroNotTravel = 902,//正在游历

        //暗器
        NoHiddenWeapon = 904,//暗器不存在
        HeroHadNotEquipHiddenWeapon = 905,//没有装备暗器
        HiddenWeaponMaxLevel = 906,//暗器达到最大等级
        HiddenWeaponNeedStar = 907,//暗器需要升星
        HiddenWeaponHaveNotWashNature = 908,//没有可以洗练的属性
        HiddenWeaponWashItemNotEnough = 909,//洗脸材料不够

        RouletteScoreNotEnough = 910,//积分不够不能领取
        RouletteScoreRewarded = 911,//该积分奖励以领取
        RouletteNotOpen = 912,//未开启

        //跨服挑战
        CrossChallengeQueenNotSet = 920, //未设置阵容
        CrossChallengeGuessingNotOpen = 921,//跨服挑战竞猜未开启

        HeroGodStepUpStepLimit = 1000,//品质不够
        HeroGodStepUpGodTypeLimit = 1001,//高阶神位未解锁

        CurJewelCannotAdvance = 1010,//该魂玉不能洗练

        HadEnteredSchool = 1020,//已经加入了学院
        HadNotEnteredSchool = 1021,//没有加入学院
        SchoolPoolMaxLevel = 1022,//学院等级达到最高

        HuntingIntrudeOOT = 1030,//魂兽入侵已过期

        EnchantNotAllowed = 1100,//不允许附魔
        EnchantItemTypeError = 1101,//附魔道具类型错误

        XuanBoxNotOpen = 1301,//未开启
        XuanBoxScoreNotEnough = 1302,//积分不够不能领取
        XuanBoxScoreRewarded = 1303,//该积分奖励以领取

        WishLanternNotOpen = 1310,//未开启
        WishLanternGotAllReward = 1311,//已经获取了所有奖励
        WishLanternLightFail = 1312,//点亮失败
        WishLanternHadNotSelectReward = 1313,//未选择奖励
        
        SpaceTimeTowerRefreshMaxNum = 1320, //百兽时空达到卡池刷新最大次数
        SpaceTimeTowerGetAwardAlready = 1321, //百兽时空领取阶段奖励 奖励已经领取过
        SpaceTimeTowerReqHeroExceedMax = 1322, //百兽时空 使用英雄升星 大于英雄可以升级的最大数
        SpaceTimeTowerHeroTroopNotExist = 1323, //百兽时空 要升星的英雄不在自己部队中
        SpaceTimeTowerHeroStarIsMax = 1324, //百兽时空 要升星的英雄已经达到最大星级
        SpaceTimeTowerClientReqParamFail = 1325, //百兽时空 客户端请求参数错误
        SpaceTimeTowerHeroGodMax = 1326, //百兽时空 英雄神袛已经突破到最大
        SpaceTimeTowerHeroQualityDifferent = 1327, //百兽时空 英雄品质不同不可以传承
        SpaceTimeTowerHeroOneLessHeroTwo = 1328, //百兽时空 英雄1的神袛小于英雄2的神袛
        SpaceTimeTowerShopNotBuyNum = 1329, //百兽时空 商城没有购买次数
        SpaceTimeTowerBuyConditionNot = 1330, //百兽时空 商品购买条件不满足
        SpaceTimeTowerHundaoqiGetMax = 1331, //百兽时空 魂导器全部获得 不可以在获得
        SpaceTimeTowerHeroTeamLimit = 1332,//时空塔 英雄队伍已满
        SpaceTimeTowerHeroQueueLimit = 1333,//时空塔 英雄阵容上阵人数限制
        PetMaxNumLimit = 1314,//宠物最大数量限制
        SpaceTimeTowerCountNotEnough = 1315,//时空塔挑战次数不足
        SpaceTimeTowerNotGetStageAward = 1316,//时空塔没有领取阶段奖励
        SpaceTimeTowerNotFindPastRewards = 1317,//时空塔没有找到可领取奖励

        DomainBenedictionGetAwardAlready = 1400, //神域赐福 已经领取过阶段奖励
        DomainBenedictionTableDataNotFound = 1401, //神域赐福 表数据为找到
        DomainBenedictionIntegralNotEnough = 1402, //神域赐福 积分不足
        DomainBenedictionIntegralNotGetBaseAward = 1403, //神域赐福 积分不足
    }
}
