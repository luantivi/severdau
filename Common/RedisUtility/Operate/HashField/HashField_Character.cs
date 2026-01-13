using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public struct HashField_Character
    {
        //hashFields 
        public const string UID = "Uid";
        public const string NAME = "Name";
        public const string MainId = "MainId";
        public const string SEX = "Sex";
        public const string HEROID = "HeroId";
        public const string JOB = "Job";
        public const string CURTITLE = "CurTitle";

        /// <summary>
        /// 系统头像
        /// </summary>
        public const string ICON = "Icon";
        /// <summary>
        /// 标示是否显示自定义头像
        /// </summary>
        public const string SHOWDIYICON = "ShowDIYIcon";
        /// <summary>
        /// 头像框
        /// </summary>
        public const string ICONFRAME = "IconFrame";

        /// <summary>
        /// 推送相关
        /// </summary>
        public const string REGISTERID = "registerId";
        /// <summary>
        /// 在线
        /// </summary>s
        public const string ISONLINE = "IsOnline";
        /// <summary>
        /// 离线
        /// </summary>
        public const string LASTLOGOUTTIME = "LastLogoutTime";

        /// <summary>
        /// 阵营编号
        /// </summary>
        public const string CAMPID = "CampId";
        /// <summary>
        ///建设值（阵营）
        /// </summary>
        public const string CAMPIDBUILDVALUE = "CampBuildValue";
        /// <summary>
        /// 声望
        /// </summary>
        public const string PRESTIGE = "Prestige";
        /// <summary>
        /// 历史声望
        /// </summary>
        public const string HISTORYPRESTIGE = "HistoryPrestige";
        /// <summary>
        /// 上次领奖
        /// </summary>
        public const string LASTCAMPREWARDPERIOD = "CampLastRewardPeriod";

   
        public const string LEVEL = "Level";//等级
        public const string BATTLEPOWER = "BattlePower";//战力
        public const string DEFENSIVE = "Defensive";//出战
        public const string MAXBATTLEPOWER = "MaxBattlePower";//最大战力
        public const string MAXHEROLEVEL = "MaxHeroLevel";//最大平均伙伴等级

        public const string ARENASCORE = "ArenaScore";
        public const string ARENALEVEL = "ArenaLevel";
        public const string ARENAPOWER = "ArenaPower";
        public const string ARENADEFENSIVE = "ArenaDefensive";
        public const string ARENADEFPET = "ArenaDefPet";

        public const string CROSSSCORE = "CrossStar";
        public const string CROSSLEVEL = "CrossLevel";
        public const string CROSSPOWER = "CrossPower";
        public const string CROSSDEFENSIVE = "CrossDefensive";


        public const string FIGHTTIME = "CampBattleFightTime";
        public const string COLLECTIONTIME = "CampBattleCollectionTime";
        public const string GODTYPE = "GodType";
        public const string HEROGOD = "HeroGod";
        public const string RESEARCH = "Research";

        public const string CROSSCHALLENGSCORE = "CrossChallengeScore";
        public const string CROSSCHALLENGELEVEL = "CrossChallengeLevel";
        public const string CROSSCHALLENGEPOWER = "CrossChallengePower";
        public const string CROSSCHALLENGEQUEUEPOWER = "CrossChallengeQueuePower";

        //////////////////////
        public const string LASTUPDATEWORSHIP = "lastWorship";
        public const string WORSHIPED1ST = "worshiped1st";
        public const string WORSHIPED2ND = "worshiped2nd";
        public const string WORSHIPED3RD = "worshiped3rd";

        //////////////////////

        //public const string TITLE = "Title";
        //public const string WEAPON = "Weapon";
        //public const string HEAD = "Head";
        //public const string FACE = "Face";
        //public const string CLOTHES = "Clothes";
        //public const string BACK = "Back";
        ///// <summary>
        ///// 聊天气泡框
        ///// </summary>
        //public const string CHATFRAME = "ChatFrame";
        //public const string EXP = "Exp";

        //public const string FAMILY = "Family";
        //public const string FAMILYNAME = "FamilyName";

        //public const string LADDERHISTORYMAXSCORE = "LadderHistoryMaxScore";
        //public const string LADDERTOTALWINNUM = "LadderTotalWinNum";
        //public const string CURQUEUE = "CurQueue";
        //public const string CURQUEUEHERO = "CurQueueHero";
        //public const string CURQUEUESKILL = "CurQueueSkill";

        //public const string HEROCOUNT = "HeroCount";
        //public const string SKINCOUNT = "SkinCount";
        //public const string FASHIONCOUNT = "FashionCount";

        //public const string POPSCORE = "PopScore";
        //public const string HIGHESTPOPSCORE = "HighestPopScore";


        //spaceInfo
        //public const string BRITHDAY = "Birthday";
        //public const string SIGNATURE = "Signature";
        //public const string SHOWVOICE = "ShowVoice";

        //public const string QNUM = "QNum";
        //public const string WNUM = "WNum";
        //public const string INFOSHOWTYPE = "InfoShowType";

        //hashGeo 
        //public const string LONGITUDE = "Longitude";
        //public const string LATITUDE = "Latitude";
        //public const string GEOHASHSTR = "GeoHashStr";

        //public const string PVELEVEL = "PVELevel";
        //public const string INTEGRALBOSSLASTTIME = "IntegralBossLastTime";
    }
}
