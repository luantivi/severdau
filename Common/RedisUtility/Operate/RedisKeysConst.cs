using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    //Ac :Activity 活动
    //Ab :Absorb 魂环吸收

    //7D: 7 day, 7天
    //BL：BlackList, 黑名单
    //Ba: battle,  战斗
    //Bu：build,  建设
    //Bak：backip,  备份
    //Bo：boss,  Boss

    //C: Chest,  宝箱
    //Ca: Camp 阵营id
    //CC: ChestCount, 宝箱使用次数统计
    //Ch: chat 聊天
    //Cha: Chapter 章节
    //Co: Contribution 贡献
    //Col: collection, 采集
    //Cro: cross, 跨服
    //Cho: choose, 选择

    //De: defense, 防守

    //El: Election 选举

    //F：Fighting, 出战
    //Fr：Friend, 好友
    //FC: 战斗次数
    //FrHF:FriendHeartFlag 好友爱心赠送标示
    //FrHI:FriendlyHeartInfo 爱心可操作信息
    //FrS:FriendScore 友好度


    //G: Guild,公会
    //Ga: Garden,花园
    //GI:GuildInfo 公会信息
    //Geo：Geography, GeoHash
    //GiR: GiftRecord 送礼记录
    //Gu: Guessing 竞猜

    //H: Hero, 英雄
    //HU: HeroUseCount, 英雄使用次数统计
    //Hw: HidderWeapon 暗器
    //I: info, 信息
    //J: json
    //L: List, 列表
    //Lo: Login, 登录
    //LkS: LikeSpace, 点赞空间
    //In: Index, 点赞空间

    //No:Notes 记录

    //OLS：OnlineLevelSort//在线玩家uid记录，等级排序

    //P: Player, 玩家
    //Pe: Period Rank周期
    //Ph: Photo, 照片
    //PI: PhashInfo ,期数信息
    //Pr: PrestigeRank 旧的声望排名数据


    //R: Recharge, 充值
    //Ra: Radio,电台
    //Re: Result,结果
    //Rew: Reward,奖励
    //Rk: Rank,排名
    //Rq: Request, 请求
    //RqL: Request, 请求列表
    //RcL: Recent, 最近联系人列表
    //RqM: RequestMsg, 请求信息
    //PoR: PopRank, 热度榜
    //RV: RecommentVedio, 推荐视频

    //S: Skill, 技能
    //Sc: Score, 积分
    //SD: StatData, 统计数据
    //Se: Season, 赛季
    //Sr: serverId 服务器id
    //St: Sort ,排序
    //Si: Site ,站点

    //Ti: Timing ,时间

    //V:  Value
    //Ve: Version 版本号
    //VI: VedioInfo, 录像信息
    //VL: VedioList, 录像列表

    //WC:Win count 胜利次数


    //
    public struct HashKeyConst
    {
        public const string PlayerInfo = "P:{0}:I";

        public const string FriendScore = "P:{0}:FrS";
        public const string FriendlyHeartInfo = "P:{0}:FrHI";
        public const string CharacterChat = "P:{0}:Ch";
        public const string Absorb = "P:{0}:H:{1}:AB";

        public const string CampPeriod = "Sr:{0}:Ca:{1}:Pe";
        public const string CampElectionPeriod = "Sr:{0}:Ca:{1}:El:Pe";
        public const string CampElectionRankInfo = "Sr:{0}:Ca:{1}:El:RK:{2}:I";
        public const string CampBuildPhaseInfo = "Sr:{0}:CB:{1}:Ph";
        /// <summary>
        /// 阵营据点
        /// </summary>
        public const string CampBattleFortInfo = "Sr:{0}:CBa:{1}:F";
        /// <summary>
        /// 阵营副本
        /// </summary>
        public const string CampBattleDungeonInfo = "Sr:{0}:CBa:{1}:D";
        /// <summary>
        /// 阵营战历史最高分
        /// </summary>
        public const string CampBattleHistoricalMaxCampScore = "Sr:{0}:HMS";

        public const string VedioInfo = "P:{0}:VI";
        public const string RecommenInfoKey = "RV:{0}:{1}:I";
        public const string GuildList = "GL";
        public const string GuildInfo = "G:{0}:I";
        public const string CharacterGuildInfo = "P:{0}:GI";
        public const string VersionFighting = "Ve:{0}:F:{1}";
        public const string VersionFightingWin = "Ve:{0}:F:{1}:WC";
        public const string VersionFightingCount = "Ve:{0}:F:{1}:FC";
        

        public const string RankCampBuild = "Sr:{0}:Ca:{1}:Bu";//服id 阵营， 建设值排名
        public const string RankCampScore = "Sr:{0}:Ca:{1}:Sc";//服id 阵营， 积分排名
        public const string RankCampFight = "Sr:{0}:Ca:{1}:Fi";//服id 阵营， 战斗排名
        public const string RankCampCollection = "Sr:{0}:Ca:{1}:Col";//服id 阵营， 采集排名

        public const string RankCampPrestige = "Sr:{0}:Ca:{1}:Pre";//服id 阵营， 声望排名
        public const string RankCampElection = "Sr:{0}:Ca:{1}:Ele";//服id 阵营， 投票排名

        public const string RankCampBuildTime = "Sr:{0}:Ca:{1}:BuT";//服id 阵营， 建设值排名 
        public const string RankCampScoreTime = "Sr:{0}:Ca:{1}:ScT";//服id 阵营， 积分排名
        public const string RankCampFightTime = "Sr:{0}:Ca:{1}:FiT";//服id 阵营， 战斗排名
        public const string RankCampCollectionTime = "Sr:{0}:Ca:{1}:ColT";//服id 阵营， 采集排名

        public const string RankCampPrestigeTime = "Sr:{0}:Ca:{1}:PrT";//服id 阵营， 声望排名
        public const string RankCampElectionTime = "Sr:{0}:Ca:{1}:ElT";//服id 阵营， 投票排名

        public const string RankCampPrestigeRestore = "Sr:{0}:Ca:{1}:Pe:{2}:Pre";//历史存储的内容
        public const string RankReward = "Sr:{0}:Rk:{1}:Rew";//服id 阵营， 采集排名

        public const string BattleGuessingPlayer = "Ba:Gu:{0}:{1}:P";
        public const string BattleGuessingInfo = "Ba:Gu:{0}:{1}:Cho";
        public const string BattleGuessingReward = "Ba:Gu:{0}:{1}:Rew";

        public const string ChallengeGuessingPlayer = "CC:Gu:{0}:{1}:P";
        public const string ChallengeGuessingInfo = "CC:Gu:{0}:{1}:Cho";
        public const string ChallengeGuessingReward = "CC:Gu:{0}:{1}:Rew";

        public const string BattleBaseInfo = "Ba:I";
        public const string BattleInfos = "Ba:Gr:";
        public const string BattlePlayers = "Ba:Gr:{0}:P";
        public const string BattlePlayerInfo = "Ba:Gr:P:{0}:I";
        public const string BattleFightInfo = "Ba:Gr:{0}:Ba:{1}:In:{2}";
        public const string BattleFightVedioList = "Ba:Gr:{0}:Ba:{1}:VL";

        //CrossChallenge
        public const string ChallengeBaseInfo = "CC:I";
        public const string ChallengeBattleInfos = "CC:Gr:";
        public const string ChallengeBattlePlayers = "CC:Gr:{0}:P";
        public const string ChallengeBattlePlayerInfo = "CC:Gr:P:{0}:I";
        public const string ChallengeBattleFightInfo = "CC:Gr:{0}:Ba:{1}:In:{2}";
        public const string ChallengeBattleFightVedioList = "CC:Gr:{0}:Ba:{1}:VL";
        public const string ChallengeBattleFightBattleInfoList = "CC:Gr:{0}:Ba:{1}:BI";

        public const string BattleBackup = "Ba:Bak";
        public const string BattleBackupPlayerInfo = "Ba:Bak:{0}:P:{1}:I";
        public const string BattleBackupFightInfo = "Ba:Bak:{0}:Ba:{1}:In:{2}";

        public const string CrossPlayerJsonInfo = "P:Gr:{0}:JI";
        public const string CrossRank = "Rk:{0}:Gr:{1}";
        public const string HidderWeaponValue = "Ac:Hw:v";
        public const string SeaTreasureValue = "Ac:St:v";
        public const string DivineLoveValue = "Ac:Dl:v";
        public const string StoneWallValue = "Ac:Sw:v";
        public const string BossChapterRank = "Rk:{0}:Gr:{1}:Cha:{2}";
        public const string BossSiteRank = "Rk:{0}:Gr:{1}:Si:{2}";
        public const string GardenRank = "Rk:{0}:Gr:{1}:Ga";
        public const string IslandHighRank = "Rk:{0}:Gr:{1}:IH";
        public const string IslandHighLastRank = "Rk:{0}:Gr:{1}:IHL";
        public const string CarnivalBossRank = "Rk:{0}:Gr:{1}:CB";
        public const string RouletteRank = "Rk:{0}:Gr:{1}:RT";
        public const string CanoeRank = "Rk:{0}:Gr:{1}:Can";
        public const string MidAutumnRank = "Rk:{0}:Gr:{1}:MA";
        public const string ThemeFireworkRank = "Rk:{0}:Gr:{1}:TF";
        public const string NineTestRank = "Rk:{0}:Gr:{1}:NT";

        public const string NotesInfo = "No:{0}:Gr:{1}:I";

        public const string BossPlayerInfo = "Bo:Gr:{0}:P";
        public const string BossSiteInfo = "Bo:Gr:{0}:Si";
        public const string BossDefenseInfo = "Bo:Gr:{0}:De";

        #region StatData
        ///// <summary>
        ///// 统计数据
        ///// </summary>
        //public const string StatData = "P:{0}:SD";
        ///// <summary>
        ///// 英雄
        ///// </summary>
        //public const string StatData_Hero = "P:{0}:H:{1}:SD";
        ///// <summary>
        ///// 技能
        ///// </summary>
        //public const string StatData_Skill = "P:{0}:S:{1}:SD";
        ///// <summary>
        ///// 宝箱
        ///// </summary>
        //public const string StatData_Chest = "P:{0}:C:{1}:SD";
        /////// <summary>
        /////// 英雄7天出战数
        /////// </summary>
        ////public const string StatData_HeroFighting = "P:{0}:H:{1}:7D:F";
        /////// <summary>
        /////// 技能7天出战数
        /////// </summary>
        ////public const string StatData_SkillFighting = "P:{0}:S:{1}:7D:F";
        ///// <summary>
        ///// 玩家赛季数据
        ///// </summary>
        //public const string StatData_Season = "P:{0}:Se:{1}:SD";
        ///// <summary>
        ///// 玩家7天登录
        ///// </summary>
        //public const string StatData_7DayLogin = "P:{0}:7D:Lo";


        #endregion


        public static string GetScoreKey(int serverId, int campId, RankType rankType)
        {
            string key = null;
            switch (rankType)
            {
                //case RankType.None:
                //    break;
                //case RankType.Camp:
                //    break;
                //case RankType.Election:
                //    break;
                //case RankType.SecretAreaStrongAttacker:
                //    break;
                //case RankType.SecretAreaAgileAttacker:
                //    break;
                //case RankType.SecretAreaController:
                //    break;
                //case RankType.SecretAreaSupport:
                //    break;
                case RankType.CampBattleScore:
                    key = MakeKey(HashKeyConst.RankCampScore, serverId, campId);
                    break;
                case RankType.CampBattleCollection:
                    key = MakeKey(HashKeyConst.RankCampCollection, serverId, campId);
                    break;
                //case RankType.CampBattleFight:
                //    key = MakeKey(HashKeyConst.RankCampFight, serverId, campId);
                //    break;
                case RankType.CampBuild:
                    key = MakeKey(HashKeyConst.RankCampBuild, serverId, campId);
                    break;
                case RankType.CampPrestige:
                    key = MakeKey(RankCampPrestige, serverId, campId);
                    break;
                case RankType.CampElection:
                    key = MakeKey(RankCampElection, serverId, campId);
                    break;
                case RankType.CampLeader:
                    break;
                default:
                    break;
            }
            return key;
        }
        public static string GetTimeKey(int serverId, int campId, RankType rankType)
        {
            string key = null;
            switch (rankType)
            {
                //case RankType.None:
                //    break;
                //case RankType.Camp:
                //    break;
                //case RankType.Election:
                //    break;
                //case RankType.SecretAreaStrongAttacker:
                //    break;
                //case RankType.SecretAreaAgileAttacker:
                //    break;
                //case RankType.SecretAreaController:
                //    break;
                //case RankType.SecretAreaSupport:
                //    break;
                case RankType.CampBattleScore:
                    key = MakeKey(HashKeyConst.RankCampScoreTime, serverId, campId);
                    break;
                case RankType.CampBattleCollection:
                    key = MakeKey(HashKeyConst.RankCampCollectionTime, serverId, campId);
                    break;
                //case RankType.CampBattleFight:
                //    key = MakeKey(HashKeyConst.RankCampFightTime, serverId, campId);
                //    break;
                case RankType.CampBuild:
                    key = MakeKey(HashKeyConst.RankCampBuildTime, serverId, campId);
                    break;
                case RankType.CampPrestige:
                    key = MakeKey(RankCampPrestigeTime, serverId, campId);
                    break;
                case RankType.CampElection:
                    key = MakeKey(RankCampElectionTime, serverId, campId);
                    break;
                case RankType.CampLeader:
                    break;
                default:
                    break;
            }
            return key;
        }

        public static string GetCrossRankKey(RankType rankType, int groupId, int paramId)
        {
            string scorekey = string.Empty;
            switch (rankType)
            {
                case RankType.SeaTreasure:
                case RankType.HidderWeapon:
                case RankType.DivineLove:
                case RankType.StoneWall:
                    scorekey = string.Format(CrossRank, (int)rankType, groupId);
                    break;
                case RankType.CrossBoss:
                    scorekey = string.Format(BossChapterRank, (int)rankType, groupId, paramId);
                    break;
                case RankType.CrossBossSite:
                    scorekey = string.Format(BossSiteRank, (int)rankType, groupId, paramId);
                    break;
                case RankType.Garden:
                    scorekey = string.Format(GardenRank, (int)rankType, groupId);
                    break;
                case RankType.IslandHigh:
                    scorekey = string.Format(IslandHighRank, (int)rankType, groupId);
                    break;
                case RankType.IslandHighLastStage:
                    scorekey = string.Format(IslandHighLastRank, (int)rankType, groupId);
                    break;
                case RankType.CarnivalBoss:
                    scorekey = string.Format(CarnivalBossRank, (int)rankType, groupId);
                    break;
                case RankType.Roulette:
                    scorekey = string.Format(RouletteRank, (int)rankType, groupId);
                    break;
                case RankType.Canoe:
                    scorekey = string.Format(CanoeRank, (int)rankType, groupId);
                    break;
                case RankType.MidAutumn:
                    scorekey = string.Format(MidAutumnRank, (int)rankType, groupId);
                    break;
                case RankType.ThemeFirework:
                    scorekey = string.Format(ThemeFireworkRank, (int)rankType, groupId);
                    break;
                case RankType.NineTest:
                    scorekey = string.Format(NineTestRank, (int)rankType, groupId);
                    break;
                default:
                    break;
            }
            return scorekey;
        }


        public static string MakeKey(string key, params object[] args)
        {
            return string.Format(key, args);
        }
    }

    public struct SetKeyConst
    {
        public const string LikeSpace = "P:{0}:LkS";
        public const string Photo = "P:{0}:Ph";
        public const string BlackList = "P:{0}:BL";
        public const string IntegralBossKill = "P:{0}:IBK";
    }

    public struct SortedSetKeyConst
    {
        //public const string FriendList = "P:{0}:Fr:L";
        public const string OnlineLevelSort = "OLS:{0}";  //在线等级排序列表

        public const string VedioList = "P:{0}:VL";
        public const string PopRank = "PoR";
        public const string RecommenListKey = "RV:{0}:{1}:L";
        public const string SeasonRank = "Se:{0}:{1}:Sc";
        public const string SeasonResult = "Se:{0}:{1}:Ba";
        public const string HeroUseCount = "P:{0}:HU";

        public const string RadioAnchorList = "Ra:{0}:L";
        public const string RadioAllList = "Ra:L";
        public const string RadioAllContributionList = "Ra:Co";

        public const string CampPrestigeRank = "Sr:{0}:Ca:{1}:Pr";//服id 阵营， 声望排名
        public const string CampPrestigeRankRestore = "Sr:{0}:Ca:{1}:Pe:{2}:Pr"; //上次排名改名
        public const string CampElectionRank = "Sr:{0}:Ca:{1}:El";//服id 阵营， 投票排名
        public const string CampBuildRank = "Sr:{0}:Ca:{1}:Bu";//服id 阵营， 建设值排名
        public const string CampScore = "Sr:{0}:Ca:{1}:Sc";//服id 阵营， 积分排名
        public const string CampFight = "Sr:{0}:Ca:{1}:Fi";//服id 阵营， 战斗排名
        public const string CampCollection = "Sr:{0}:Ca:{1}:Col";//服id 阵营， 采集排名
        public const string CampBattlePower = "Sr:{0}:Ca:{1}:BP";//服id 阵营，战力排名

        public const string SecretAreaJobRank = "Sr:{0}:SAJ";//服id 秘境排行

        public const string BattlePowerRank = "Sr:{0}:BP";//服id 战力排行 职业
        public const string SecretAreaRank = "Sr:{0}:SA";//服id 秘境排行 职业
        public const string HuntingRank = "Sr:{0}:H";//服id 猎杀魂兽 职业
        public const string PushFigureRank = "Sr:{0}:PF";//服id 推图 职业
        public const string ContributionRank = "Sr:{0}:Co";//服id 战力排行 职业
        public const string CrossBattleRank = "Sr:{0}:Cro";//服id 战力排行 职业
        public const string ThemeBossRank = "Sr:{0}:The";//服id 击杀进度排行
        public const string CrossChallengeRank = "Sr:{0}:CroC";//服id 战力排行 职业

        public const string CrossChallengeSeasonRank = "CCSe:{0}:{1}:Sc";
        public const string CrossChallengeSeasonResult = "CCSe:{0}:{1}:Ba";


        public static string GetRankKey(RankType rankType, int serverId)
        {
            string scorekey = string.Empty;
            switch (rankType)
            {
                case RankType.BattlePower:
                    scorekey = string.Format(SortedSetKeyConst.BattlePowerRank, serverId);
                    break;
                case RankType.PushFigure:
                    scorekey = string.Format(SortedSetKeyConst.PushFigureRank, serverId);
                    break;
                case RankType.Hunting:
                    scorekey = string.Format(SortedSetKeyConst.HuntingRank, serverId);
                    break;
                case RankType.SecretArea:
                    scorekey = string.Format(SortedSetKeyConst.SecretAreaRank, serverId);
                    break;
                case RankType.Contribution:
                    scorekey = string.Format(SortedSetKeyConst.ContributionRank, serverId);
                    break;
                case RankType.CrossServer:
                    scorekey = string.Format(SortedSetKeyConst.CrossBattleRank, serverId);
                    break;
                case RankType.ThemeBoss:
                    scorekey = string.Format(SortedSetKeyConst.ThemeBossRank, serverId);
                    break;
                case RankType.CrossChallenge:
                    scorekey = string.Format(SortedSetKeyConst.CrossChallengeRank, serverId);
                    break;
                default:
                    break;
            }
            return scorekey;
        }

        public static string GetCampRankKey(RankType rankType, int serverId,CampType campType)
        {
            string scorekey = string.Empty;
            switch (rankType)
            {
                case RankType.CampBattlePower:
                    scorekey = string.Format(SortedSetKeyConst.CampBattlePower, serverId,(int)campType);
                    break;
                default:
                    break;
            }
            return scorekey;
        }

    }

    public struct StringKeyConst
    {
    }

    public struct ListKeyConst
    {
        public const string GiftRecord = "P:{0}:GiR";
        public const string BrotherList = "P:{0}:Br:L";  //金兰
        public const string CampBattleAnnouncementList = "Sr:{0}:An";  //战报

        public const string BrotherInviteList = "P:{0}:BrInvL";  //金兰申请
        public const string FriendInviteList = "P:{0}:FrInvL";  //好友申请


        public const string FriendHeartGiveFlag = "P:{0}:FrHG"; //送星标记
        public const string FriendHeartRecvFlag = "P:{0}:FrHR"; //收星标记
        public const string FriendHeartRecvList = "P:{0}:FrHRL"; //收星
    }
}
