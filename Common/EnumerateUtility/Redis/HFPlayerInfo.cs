using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{

    /// <summary>
    /// PlayerInfo  "P:{0}:I"
    /// </summary>
    public enum HFPlayerInfo
    {
        /// <summary>
        /// Uid
        /// </summary>
        Uid = 1,
        Name = 2,
        MainId = 3,
        Sex = 4,
        HeroId = 5,
        Job = 6,
        CurTitle = 7,

        /// <summary>
        /// 系统头像
        /// </summary>
        Icon = 8,
        /// <summary>
        /// 标示是否显示自定义头像
        /// </summary>
        ShowDIYIcon = 9,
        /// <summary>
        /// 头像框
        /// </summary>
        IconFrame =10,

        /// <summary>
        /// 推送相关
        /// </summary>
        registerId = 11,
        /// <summary>
        /// 在线
        /// </summary>
        IsOnline = 12,
        /// <summary>
        /// 离线
        /// </summary>
        LastLogoutTime = 13,
        /// <summary>
        /// 成神后的Hero头像
        /// </summary>
        GodType = 14,
        /// <summary>
        /// 探索度
        /// </summary>
        Research = 15,

        /// <summary>
        /// 等级
        /// </summary>
        Level = 101,
        /// <summary>
        /// 出战
        /// </summary>
        Defensive = 102,
        /// <summary>
        /// 战力
        /// </summary>
        BattlePower = 103,
        BattlePower64 = 104,

        //竞技场
        ArenaScore = 201,
        ArenaLevel = 202,
        ArenaDefensive = 203,
        ArenaPower = 204,
        ArenaPet = 205,

        //跨服战
        CrossScore = 301,
        CrossLevel = 302,
        CrossDefensive = 303,
        CrossPower = 304,

        //阵营
        CampId = 401,
        /// <summary>
        ///建设值（阵营）
        /// </summary>
        CampBuildValue = 402,
        /// <summary>
        /// 声望
        /// </summary>
        CampPrestige = 403,
        /// <summary>
        /// 历史声望
        /// </summary>
        HistoryPrestige = 404,
        /// <summary>
        /// 上次领奖
        /// </summary>
        CampLastRewardPeriod = 405,

        //跨服战
        CrossChallengeScore = 501,
        CrossChallengeLevel = 502,
        CrossChallengeDefensive = 503,
        CrossChallengePower = 504,
        CrossChallengeQueuePower = 505,

        ///// <summary>
        ///// 阵营战攻击
        ///// </summary>
        //CampBattleFightTime = 406,
        ///// <summary>
        ///// 阵营战采集
        ///// </summary>
        //CampBattleCollectionTime = 407,


        //CrossFightTime = 305,
    }

}