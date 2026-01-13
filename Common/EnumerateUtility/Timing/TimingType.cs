using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility.Timing
{
    public enum TimingType
    {
        /// <summary>
        /// 不刷新
        /// </summary>
        NoRefresh = 0,

        #region 每日刷新 id 1001 - 1999
        /// <summary>
        /// 每天邮件任务
        /// </summary>
        EmailTask = 1001,
        CounterDailyRefresh_1 = 1002,
        CounterDailyRefresh_2 = 1003,
        CounterDailyRefresh_3 = 1004,
        CounterDailyRefresh_4 = 1005,
        CounterDailyRefresh_5 = 1006,
        CounterDailyRefresh_6 = 1007,
        CounterDailyRefresh_7 = 1008,
        /// <summary>
        /// 每日刷新商店刷新
        /// </summary>
        DailRefreshShop = 1010,
        /// <summary>
        /// 人气榜刷新
        /// </summary>
        PopRankRefresh = 1011,
        /// <summary>
        /// 每日活动数据清理
        /// </summary>
        DailyActivityRefresh = 1012,
        /// <summary>
        /// 刷新卡池
        /// </summary>
        RefreshDrawHero = 1013,
        /// <summary>
        /// 最近7日数据清理
        /// </summary>
        Clear7DayStatData = 1100,

        /// <summary>
        /// 每日充值数据清理
        /// </summary>
        ClearDailyRecharge = 1110,

        /// <summary>
        /// 爱心定时刷更新
        /// </summary>
        FriendlyHeartTiming = 1111,

        /// <summary>
        /// 每日委派事件数据刷新
        /// </summary>
        DelegationDataRefresh = 1112,
        ///// <summary>
        ///// 猎杀魂兽定时刷新
        ///// </summary>
        //HuntingTiming = 1201,

        /// <summary>
        /// 通行证每日刷新内容
        /// </summary>
        DailyPassCard = 1211,
        /// <summary>
        /// 成神之路每日刷新
        /// </summary>
        GodPath = 1212,
        /// <summary>
        /// 许愿池第二阶段 每日刷新
        /// </summary>
        WishPool = 1213,
        /// <summary>
        /// 跨服战每日活跃
        /// </summary>
        CrossActiveReward = 1214,
        /// <summary>
        /// 玩家行为分析
        /// </summary>
        Action = 1215,
        /// <summary>
        /// 每日充值
        /// </summary>
        DailyRecharge = 1216,
        /// <summary>
        /// 月卡领取状态刷新
        /// </summary>
        MonthCardReceiveState = 1217,
        /// <summary>
        /// 每日充值额度
        /// </summary>
        DailyRechargeAmount = 1218,
        /// <summary>
        /// 刷新通行证期数
        /// </summary>
        RefreshPassCardPeriod = 1219,
        /// <summary>
        /// 检查更新主题通行证
        /// </summary>
        CheckUpdateThemePass = 1220, 
        /// <summary>
        /// 刷新小额礼包
        /// </summary>
        RefreshPettyGift = 1221,
        /// <summary>
        /// 刷新每日充值
        /// </summary>
        RefreshDailyRecharge = 1222,
        ///// <summary>
        ///// 检查开启新一期主题boss
        ///// </summary>
        //CheckOpenNewThemeBoss = 1223,
        /// <summary>
        /// 刷新新服大促销
        /// </summary>
        RefreshNewServerPromotion = 1224,
        /// <summary>
        /// 刷新幸运翻翻乐
        /// </summary>
        RefreshLuckFlipCard = 1225,
        /// <summary>
        /// 海岛登高礼包
        /// </summary>
        IslandHighGift = 1226,
        /// <summary>
        /// 端午活动
        /// </summary>
        DragonBoat = 1227,
        /// <summary>
        /// 中秋活动
        /// </summary>
        MidAutumn = 1228,
        /// <summary>
        /// 跨服挑战每日活跃
        /// </summary>
        CrossChallengeActiveReward = 1229,
        /// <summary>
        /// 刷新每日学院任务
        /// </summary>
        RefreshDailySchoolTask = 1230,
        /// <summary>
        /// 刷新答题次数
        /// </summary>
        AnswerQuestion = 1231,
        /// <summary>
        /// 刷新夺宝翻翻乐
        /// </summary>
        RefreshTreasureFlipCard = 1232,
        /// <summary>
        /// 刷新神域赐福次数相关
        /// </summary>
        DomainBenedictionNum = 1233,
        #endregion

        #region 指定年月日刷新 id 2001 - 2999
        CounterDateRefresh_1 = 2001,
        DateDrawBlessing = 2002,
        /// <summary>
        /// 跨服战每日赛季
        /// </summary>
        CrossSeason = 2003,
        /// <summary>
        /// 首次充值钻石翻倍重置
        /// </summary>
        FirstRechargeDiamond = 2004,
        /// <summary>
        /// 充值折扣重置
        /// </summary>
        RechargeDiscount = 2005,
        #endregion

        #region 每周刷新 id 3001 - 3999
        WeeklyCampBuildRefresh = 3001,

        /// <summary>
        /// 通行证每周刷新
        /// </summary>
        WeeklyPassCard = 3002,
        /// <summary>
        /// 抽奖祝福值重置时间
        /// </summary>
        WeeklyDrawBlessing = 3003,
        /// <summary>
        /// 每周刷新商店
        /// </summary>
        WeeklyRefreshShop = 3004,
        /// <summary>
        /// 每周充值
        /// </summary>
        WeeklyRecharge = 3005,

        /// <summary>
        /// 阵营战周期重置次数
        /// </summary>
        WeeklyCampBattleRefresh = 3010,

        /// <summary>
        /// 周任务统计
        /// </summary>
        WeeklyActivityFinish = 3020,

        /// <summary>
        /// 刷新每周学院任务
        /// </summary>
        RefreshWeeklySchoolTask = 3030,
        /// <summary>
        /// 时空塔重置
        /// </summary>
        SpaceTimeTowerReset = 3040,

        /// <summary>
        /// 每周刷新漂流探险
        /// </summary>
        RefreshWeeklyDriftExplore = 3050,
        #endregion

        #region 每月刷新 id 4001 - 4999
        PopRankClear = 4001,
        /// <summary>
        /// 每月刷新商店
        /// </summary>
        MonthlyRefreshShop = 4002,
        /// <summary>
        /// 每月充值
        /// </summary>
        MonthlyRecharge = 4003,
        #endregion

        #region Relation 每日刷新 id 5001 - 6000
        ArenaDailyReward = 5001,
        CampBattlePowerRank = 5002,
        ///// <summary>
        ///// 检查主题Boss活动结束
        ///// </summary>
        //CheckThemeBossEnd = 5003,
        #endregion

        #region Relation 每周刷新 id 6001 - 7000
        CampBattleReward = 6001,
        CampBattleResetRank = 6002,
        CampBuildRankReward = 6003,
        SpaceTimeMonsterPeriod = 6004,
        //CrossBattleResetRank = 6003,
        #endregion
    }
}
