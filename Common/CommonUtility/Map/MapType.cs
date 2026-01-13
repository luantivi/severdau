namespace CommonUtility
{
    /// <summary>
    /// 地图类型
    /// </summary>
    public enum MapType
    {
        Map = 1, // 普通地图
        CommonSingleDungeon = 2, // 普通单人副本
        TeamDungeon = 3,//组队副本
        Gold = 4,//福利金币副本
        Exp = 5,//福利经验副本
        SoulPower = 6,//福利魂力副本
        SoulBreath = 7,//福利魂息副本
        Hunting = 8,//猎杀魂兽副本
        HuntingDeficute = 9,//猎杀魂兽困难副本
        IntegralBoss = 10,//整点Boss
        Task = 11, //任务特定副本
        HuntingTeamDevil = 12,//猎杀魂兽组队副本魔王难度
        Arena = 13, //竞技场
        SecretArea = 14,//秘境
        Chapter = 15,//章节
        NoCheckSingleDungeon = 16,//普通单人副本，由前端自己演算战斗
        GodPath = 17,//成神之路副本
        GodPathAcrossOcean = 18,//成神之路穿越海洋
        CrossBattle = 19, // 跨服战
        CampBattle = 20, // 阵营战
        CampGatherEncounterEnemy = 21,//采集遇敌
        CampGatherEncounterMonster = 22,//采集遇怪
        CampDefense = 23,//阵营防守，真人PK
        Tower = 24,//爬塔
        CampBattleNeutral = 25,//打中立据点
        PushFigure = 26,//推图
        Versus = 27, //切磋场
        VideoPlay = 28,//录像
        HuntingActivitySingle = 29,//猎杀凶兽副本
        HuntingActivityTeam = 30,//猎杀凶兽组队副本
        ThemeBoss = 31,//主题Boss
        CrossFinals = 32,//跨服战最终阶段
        CrossBoss = 33,//跨服Boss
        CrossBossSite = 34,//跨服Boss防守
        CarnivalBoss = 35,//嘉年华Boss
        IslandChallenge = 36,//海岛挑战
        SecretAreaSweep = 37,//秘境扫荡
        SpaceTimeTower = 38,//时空塔

        HuntingTeamHelp = 201,//猎杀魂兽组队求援模式
        HuntingActivityTeamHelp = 202,//猎杀凶兽组队副本求援模式

        CrossChallenge = 203,//魂师擂台挑战赛
        CrossChallengeFinals = 204,//魂师擂台挑战赛
        CrossChallengeVideoPlay = 205,//魂师擂台挑战赛战斗录像
        HuntingIntrude = 210,//凶兽入侵副本
    }

    public enum CallHeroRule
    {
        None =0,//不召唤伙伴
        One = 1,//召唤一个伙伴
        Two = 2,//召唤两个个伙伴
        AllEquip = 3,//召唤全部伙伴
        Follower = 4,//召唤跟随
    }

    public enum DungeonState
    {
        Open = 1, // 创建完成，逻辑并未开始
        Started = 2, // 副本开始
        Stopped = 3, // 副本逻辑结束（完成胜负条件）
        Closed = 4,  // 关闭，强制踢出player并回收
    }

    public enum DungeonResult
    {
        None = 0,       // 无结果
        Failed = 1,     // 失败
        Tie = 2,        // 平局
        Success = 3,    // 胜利
        HelpCountUseUp = 4,//挑战次数和帮杀次数都用完了
        TimeOut = 5,//超时
    }

    /// <summary>
    /// 副本难度
    /// </summary>
    public enum DungeonDifficulty
    {
        Easy = 1,//简单
        Hard = 2,//困难
        Devil = 3,//魔王
        Hell = 4,//地狱
        Abnormal = 5,//变态
        TopLevel = 6,//顶配
    }

    public enum CallPetRule
    {
        Follower = 1,//召唤跟随
        MainBattleQueue = 2,//主战阵容
        DungeonQueue = 3,//副本阵容
    }
}   
