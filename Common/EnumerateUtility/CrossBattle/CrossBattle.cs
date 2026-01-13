using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum CrossRewardState
    {
        None = 0,
        /// <summary>
        /// 领取
        /// </summary>
        Get = 1,
    }

    public enum CrossBattleState
    {
        //Battle = 1,
        ///// <summary>
        ///// 决赛
        ///// </summary>
        //BattleFinals = 2,
        ///// <summary>
        ///// 4强
        ///// </summary>
        //Battle4 = 4,
        ///// <summary>
        ///// 8强
        ///// </summary>
        //Battle8 = 8,
        ///// <summary>
        ///// 16强
        ///// </summary>
        //Battle16 = 16,
        ///// <summary>
        ///// 32强
        ///// </summary>
        //Battle32 = 32,
        ///// <summary>
        ///// 64强
        ///// </summary>
        //Battle64 = 64,
        /// <summary>
        /// 64进32
        /// </summary>
        Battle1 = 1,
        /// <summary>
        /// 32进16
        /// </summary>
        Battle2 = 2,
        /// <summary>
        /// 16进8
        /// </summary>
        Battle3 = 3,
        /// <summary>
        /// 8进4
        /// </summary>
        Battle4 = 4,
        /// <summary>
        /// 4进2
        /// </summary>
        Battle5 = 5,
        /// <summary>
        /// 2进1
        /// </summary>
        Battle6 = 6,
    }

    public enum CrossBattleTiming
    {

        Start = 1,

        /// <summary>
        /// 决赛
        /// </summary>
        FinalsStart = 10,
        /// <summary>
        /// 64进32
        /// </summary>
        BattleTime1 = 11,
        /// <summary>
        /// 32进16
        /// </summary>
        BattleTime2 = 12,
        /// <summary>
        /// 16进8
        /// </summary>
        BattleTime3 = 13,
        /// <summary>
        /// 8进4
        /// </summary>
        BattleTime4 = 14,
        /// <summary>
        /// 4进2
        /// </summary>
        BattleTime5 = 15,
        /// <summary>
        /// 2进1
        /// </summary>
        BattleTime6 = 16,
        /// <summary>
        /// 奖励
        /// </summary>
        FinalsReward = 19,
        /// <summary>
        /// End
        /// </summary>
        End = 20,


        /// <summary>
        /// 64进32
        /// </summary>
        PrepareTime1 = 21,
        /// <summary>
        /// 32进16
        /// </summary>
        PrepareTime2 = 22,
        /// <summary>
        /// 16进8
        /// </summary>
        PrepareTime3 = 23,
        /// <summary>
        /// 8进4
        /// </summary>
        PrepareTime4 = 24,
        /// <summary>
        /// 4进2
        /// </summary>
        PrepareTime5 = 25,
        /// <summary>
        /// 2进1
        /// </summary>
        PrepareTime6 = 26,

        /// <summary>
        /// 竞赛
        /// </summary>
        GuessingTime = 30,
        /// <summary>
        /// 64进32
        /// </summary>
        ShowTime1 = 31,
        /// <summary>
        /// 32进16
        /// </summary>
        ShowTime2 = 32,
        /// <summary>
        /// 16进8
        /// </summary>
        ShowTime3 = 33,
        /// <summary>
        /// 8进4
        /// </summary>
        ShowTime4 = 34,
        /// <summary>
        /// 4进2
        /// </summary>
        ShowTime5 = 35,
        /// <summary>
        /// 2进1
        /// </summary>
        ShowTime6 = 36,
    }

    public enum CrossTimeCheck
    {
        /// <summary>
        /// 海选阶段
        /// </summary>
        Preliminary = 1,
        /// <summary>
        /// 决赛阶段
        /// </summary>
        Finals = 2,

        /// <summary>
        /// 准备时间
        /// </summary>
        PrepareTime = 3,
        /// <summary>
        /// 下注时间
        /// </summary>
        GuessingTime = 4,

    }

    public enum HFCrossBattleGroup
    {
        //public const string Uid = "Uid";
        //public const string Battle1 = "Battle1";
        //public const string Battle2 = "Battle2";
        //public const string Battle3 = "Battle3";
        //public const string Battle4 = "Battle4";
        //public const string Battle5 = "Battle5";
        //public const string Battle6 = "Battle6";

        //public const string Group = "Group";
        //public const string Team = "Team";
        //public const string Index = "Index";

        Uid = 1,
        //Battle1 = 2,
        //Battle2 = 3,
        //Battle3 = 4,
        //Battle4 = 5,
        //Battle5 = 6,
        //Battle6 = 7,

        Group = 8,
        Team = 9,
        Index = 10,
        Result = 11,
        OldTeam = 12,
    }

    public enum HFCrossGuessingPlayer
    {
        Uid1 = 1,
        Uid2 = 2,
        Timing = 3,
        Team = 4,
    }
}
