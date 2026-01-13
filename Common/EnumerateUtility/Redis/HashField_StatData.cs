using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum HashField_StatData
    {
        #region 充值
        /// <summary>
        /// 累计充值
        /// </summary>
        AccumulatedRecharge = 100,
        #endregion

        #region 宝箱
        /// <summary>
        /// 多钻宝箱获得时间
        /// </summary>
        DiamondChestDateTime = 200,
        /// <summary>
        /// 多金宝箱获得时间
        /// </summary>
        GoldChestDateTime = 201,
        /// <summary>
        /// 离线天数
        /// </summary>
        OfflineDays = 202,
        /// <summary>
        /// 7天开宝箱数
        /// </summary>
        OpenChest7Day_0 = 210,
        OpenChest7Day_1 = 211,
        OpenChest7Day_2 = 212,
        OpenChest7Day_3 = 213,
        OpenChest7Day_4 = 214,
        OpenChest7Day_5 = 215,
        OpenChest7Day_6 = 216,
        /// <summary>
        /// 付费宝箱1出现次数
        /// </summary>
        ExpendChest1 = 221,
        ExpendChest2 = 222,
        ExpendChest3 = 223,
        /// <summary>
        /// 勾引宝箱1出现次数
        /// </summary>ata
        AttractChest1 = 231,
        AttractChest2 = 232,
        AttractChest3 = 233,
        /// <summary>
        /// 回归宝箱1出现次数
        /// </summary>
        ReturnChest1 = 241,
        ReturnChest2 = 242,
        /// <summary>
        /// 流失宝箱出现次数
        /// </summary>
        LeaveChest = 250,

        /// <summary>
        /// 英雄七天出战次数
        /// </summary>
        Fight7Day_0 = 260,
        Fight7Day_1 = 261,
        Fight7Day_2 = 262,
        Fight7Day_3 = 263,
        Fight7Day_4 = 264,
        Fight7Day_5 = 265,
        Fight7Day_6 = 266,
        /// <summary>
        /// 英雄获取时间
        /// </summary>
        GenerateTime = 267,

        /// <summary>
        /// 天梯宝箱开启次数
        /// </summary>
        OpenLadderChest = 268,
        #endregion

        #region 生涯第一部分 海风城日常
        /// <summary>
        /// 第一次进入游戏时间 s
        /// </summary>
        FristEnterTime = 300,
        /// <summary>
        /// 游戏总时长
        /// </summary>
        TotalOnlineTime = 301,
        /// <summary>
        /// 第一次世界发言时间
        /// </summary>
        FristSpeakTime = 302,
        /// <summary>
        /// 第一次世界发言内容 s
        /// </summary>
        FristSpeakMsg = 303,
        /// <summary>
        /// 世界发言总次数
        /// </summary>
        TotalSpeakCount = 304,

        /// <summary>
        /// 第一次获得传说誓灵
        /// </summary>
        FristLegendHero = 306,
        /// <summary>
        /// 第一次获得传说誓灵的时间 s
        /// </summary>
        FristLegendHeroTime = 307,
        /// <summary>
        /// 传说誓灵总数
        /// </summary>
        LegendHeroCount = 308,
        /// <summary>
        /// 消耗金币总数
        /// </summary>
        GoldTotalConsume = 309,
        /// <summary>
        /// 第一次把卡牌养到满级的总时长
        /// </summary>
        FristCardMaxLevelTimeConsume = 310,
        /// <summary>
        /// 第一次把卡牌养到满级的时间 s
        /// </summary>
        FristCardMaxLevelTime = 311,
        /// <summary>
        /// <summary>
        /// 第一次把卡牌养到满级的卡牌ID
        /// </summary>
        FristCardMaxLevelId = 312,
        /// <summary>
        ///  主角达到满级
        /// </summary>
        PlayerLevelMaxTime = 313,
        /// <summary>
        /// 完成第一次隐藏任务
        /// </summary>
        FristDailyTask = 314,
        /// <summary>
        /// 完成第一次隐藏任务时间
        /// </summary>
        FristDailyTaskTime = 315,
        /// <summary>
        /// 完成隐藏任务总数
        /// </summary>
        DailyTaskTotalCount = 316,
        /// <summary>
        /// 完成第一次传记任务        Task_Text||id
        /// </summary>
        FristBiogTask = 317,
        /// <summary>
        /// 完成第一次传记任务时间
        /// </summary>
        FristBiogTaskTime = 318,
        /// <summary>
        /// 完成传记任务总数    
        /// </summary>
        BiogTaskTotalCount = 319,
        /// <summary>
        /// 宝箱开启个数
        /// </summary>
        ChestOpenCount = 320,
        /// <summary>
        /// 第一次传奇宝箱开启时间
        /// </summary>
        FristLegendChestOpenTime = 321,
        /// <summary>
        /// 第一次传奇宝箱获得
        /// </summary>
        FristLegendChestRewards = 322,
        /// <summary>
        /// 幸运记录史诗卡次数
        /// </summary>
        LuckyEpicCount =323,
        /// <summary>
        /// 幸运记录传说卡次数
        /// </summary>
        LuckyLegendCount =324,
        /// <summary>
        /// 获取誓灵总数（图鉴开启数）
        /// </summary>
        HeroTotalCount=325,
        /// <summary>
        /// 全图鉴
        /// </summary>
        HeroTotalCountMaxTime =326,

        /// <summary>
        /// 完成每一章任务的时间，{0} 章节号。
        /// </summary>
        Chapter1EndTime = 351,
        Chapter2EndTime = 352,
        Chapter3EndTime = 353,
        Chapter4EndTime = 354,
        Chapter5EndTime = 355,
        Chapter6EndTime = 356,
        Chapter7EndTime = 357,
        Chapter8EndTime = 358,
        Chapter9EndTime = 359,
        Chapter10EndTime = 360,

        /// <summary>
        /// 姓名
        /// </summary>
        Name = 370,
        /// <summary>
        /// 称位
        /// </summary>
        LadderName = 371,
        /// <summary>
        /// 排名比例
        /// </summary>
        LadderRatio = 372,
        /// <summary>
        /// 经常使用英雄
        /// </summary>
        OftenUseHero1 = 373,    //HeroCard_Text||id   
        OftenUseHero2 = 374,    //HeroCard_Text||id   
        OftenUseHero3 = 375,    //HeroCard_Text||id   
        /// <summary>
        /// 战斗次数
        /// </summary>
        FightingCount = 376,
        /// <summary>
        /// 消耗钻石总数
        /// </summary>
        DiamondTotalConsume = 377,
  
        /// <summary>
        /// 满级的总时长
        /// </summary>
        PlayerLevelTimeConsume = 379,
        /// <summary>
        /// 完成第一次传记誓灵        HeroCard_Text||id
        /// </summary>
        FristBiogHero = 380,

        /// <summary>
        /// 宝箱类型数
        /// </summary>
        Chest1Count = 381,
        Chest2Count = 382,
        Chest3Count = 383,
        Chest4Count = 384,
        Chest5Count = 385,
        Chest6Count = 386,
        Chest7Count = 387,
        #endregion

        #region 生涯第二部分  天梯战斗
        /// <summary>
        /// 到达段位时间
        /// </summary>
        BattleLevel1Time = 401,
        BattleLevel2Time = 402,
        BattleLevel3Time = 403,
        BattleLevel4Time = 404,
        BattleLevel5Time = 405,
        BattleLevel6Time = 406,
        BattleLevel7Time = 407,
        BattleLevel8Time = 408,
        BattleLevel9Time = 409,
        BattleLevel10Time = 410,
        BattleLevel11Time = 411,
        BattleLevel12Time = 412,
        BattleLevel13Time = 413,
        BattleLevel14Time = 414,
        BattleLevel15Time = 415,
        BattleLevel16Time = 416,
        BattleLevel17Time = 417,
        BattleLevel18Time = 418,
        BattleLevel19Time = 419,

        OneVsOneCount = 425,
        OneVsOneWinCount = 426,
        TwoVsTwoCount = 427,
        TwoVsTwoWinCount = 428,

        #endregion

        #region 生涯第三部分  皮肤装扮
        /// <summary>
        /// 第一次购买时装
        /// </summary>
        FristFashion = 500,
        /// <summary>
        /// 第一次购买时装时间
        /// </summary>
        FristFashionTime = 501,
        /// <summary>
        /// 购买时装总数
        /// </summary>
        FashionCount = 502,
        /// <summary>
        /// 第一次购买时装
        /// </summary>
        FristSkin = 500,
        /// <summary>
        /// 第一次购买时装时间
        /// </summary>
        FristSkinTime = 501,
        /// <summary>
        /// 购买时装总数
        /// </summary>
        SkinCount = 502,
        /// <summary>
        /// 头像框数
        /// </summary>
        FaceFrameCount =503,
        /// <summary>
        /// 气泡框数
        /// </summary>
        BubbleBoxCount = 504,
        #endregion

        #region 数据统计
        WinCount = 600,
        #endregion
    }

}
