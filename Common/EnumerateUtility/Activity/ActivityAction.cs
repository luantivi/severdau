using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility.Activity
{
    public enum ActivityState
    {
        None = 0,
        /// <summary>
        /// 领取
        /// </summary>
        Get = 1,
        /// <summary>
        /// 继续领取
        /// </summary>
        Continuous = 2,
    }
    public enum ActivityAction
    {
        None = 0,
        /// <summary>
        /// 首充
        /// </summary>
        FirstRecharge = 100,
        /// <summary>
        /// 打卡
        /// </summary>
        ClockIn = 101,
        /// <summary>
        /// 签到
        /// </summary>
        SignIn = 102,
        /// <summary>
        /// 战力
        /// </summary>
        BattlePower = 103,
        /// <summary>
        /// 等级
        /// </summary>
        PlayerLevel = 104,
        /// <summary>
        /// 体力
        /// </summary>
        Physical = 105,
        /// <summary>
        /// 在线奖励
        /// </summary>
        OnlineReward = 106,
        /// <summary>
        /// 每日签到
        /// </summary>
        DailyReward = 107,
        /// <summary>
        /// 累计领取
        /// </summary>
        AccumulateGet = 108,
        /// <summary>
        /// 累计签到
        /// </summary>
        AccumulateSignIn = 109,

        /// <summary>
        /// 周卡（购买的）
        /// </summary>
        WeekCard = 110,
        /// <summary>
        /// 月卡
        /// </summary>
        MonthCard = 111,
        /// <summary>
        /// 季卡
        /// </summary>
        SeasonCard = 112,
        /// <summary>
        /// 成长基金
        /// </summary>
        GrowthFund = 113,
        /// <summary>
        /// 追加成长基金
        /// </summary>
        GrowthFundEx = 114,
        /// <summary>
        /// 在线奖励
        /// </summary>
        OnlineRewardOnce = 115,

        ///// <summary>
        ///// 天梯单人参战
        ///// </summary>
        //FightOne = 201,
        ///// <summary>
        ///// 天梯单人胜利
        ///// </summary>
        //FightOneWin = 202,
        ///// <summary>
        ///// 天梯双人参战
        ///// </summary>
        //FightTwo = 203,
        ///// <summary>
        ///// 天梯双人胜利
        ///// </summary>
        //FightTwoWin = 204,
        ///// <summary>
        ///// 参与N次组队BOSS（不需要判断是否是主动邀请）
        ///// </summary>
        //TeamBoss = 205,
        ///// <summary>
        ///// 与好友参与N次组队boss
        ///// </summary>
        //TeamBossAndFriend = 206,
        ///// <summary>
        ///// PVP胜利
        ///// </summary>
        //FightWin = 207,
        ///// <summary>
        ///// 天梯积分达到N分
        ///// </summary>
        //LadderScore = 251,
        ///// <summary>
        ///// 任意誓灵升星到N星
        ///// </summary>
        //HeroPveLevel = 252,


        ///// <summary>
        ///// 单个物品兑换
        ///// </summary>
        //ExchangeOneItem = 301,

        ///// <summary>
        ///// 问卷调查
        ///// </summary>
        //Questionnaire = 401,

        ///// <summary>
        ///// 进行N次钓鱼
        ///// </summary>
        //Fishing = 501,
        ///// <summary>
        ///// 一次性兑换获得N以上的鱼币
        ///// </summary>
        //FishCoinConvert = 502,
        ///// <summary>
        ///// 剧情普通章节全通关（完成某个任务）
        ///// </summary>
        //StoryGameLevel = 531,
        ///// <summary>
        ///// 完成N个传记任务
        ///// </summary>
        //HeroStoryTaskCount = 541,



        CompleteDelegation = 1001,
        GetDelegationReward = 1002,
    }

    public enum TaskFinishType
    {
        Daily = 1,
        Weekly = 2,
    }

    public enum SpecialAction
    {
        SignIn = 100,
        /// <summary>
        /// 领取
        /// </summary>
        AnyMoney = 101,
        /// <summary>
        /// 继续领取
        /// </summary>
        FixedMoney= 102,
    }

    public enum RunawayAction
    {
        /// <summary>
        /// 活动触发
        /// </summary>
        Open = 99,
        /// <summary>
        /// A、登录即可领取
        /// </summary>
        SignIn = 100,
        /// <summary>
        /// B、完成N项日常任务
        /// </summary>
        DailyTask = 101,
        /// <summary>
        /// C、完成N次兽袭玩法
        /// </summary>
        IntegralBoss = 102,
        /// <summary>
        /// D、完成任意战斗N次
        /// </summary>
        Fight = 103,
        /// <summary>
        /// E、在线时长超过N分钟
        /// </summary>
        OnlinTime = 104,
        /// <summary>
        /// F、猎杀魂兽N次
        /// </summary>
        Hunting = 105,
        /// <summary>
        /// G、委派事件N次
        /// </summary>
        Delegation = 106,
        /// <summary>
        /// H、参与大斗魂场战斗N次
        /// </summary>
        Aren = 107,
        /// <summary>
        /// I、拟态训练快速战斗N次
        /// </summary>
        Onhook = 108,
    }

    public enum WebPayRebateAction
    {
        /// <summary>
        /// 储值金额
        /// </summary>
        Money = 101,
        /// <summary>
        /// 登录
        /// </summary>
        SignIn = 102,
        /// <summary>
        /// 储值钻石
        /// </summary>
        Diamond = 103,
    }
}
