using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    public struct CommonConst
    {
        #region NPC 点击类型
        /// <summary>
        /// NPC对话
        /// </summary>
        public const string NPC_TRIGGER = "NPC_Trigger";
        /// <summary>
        /// 物品采集
        /// </summary>
        public const string GOODS_COLLECT = "Goods_Collect";
        /// <summary>
        /// 宝物挖掘
        /// </summary>
        public const string TREASURE_DIG = "Treasure_Dig";
        /// <summary>
        /// 高级宝物挖掘
        /// </summary>
        public const string HIGH_TREASURE_DIG = "High_Treasure_Dig";
        /// <summary>
        /// NPC 整点boss玩法面板
        /// </summary>
        public const string NPC_INTEGRALBOSSPANEL = "NPC_IntegralBossPanel";
        /// <summary>
        /// NPC 主题Boss
        /// </summary>
        public const string NPC_THEMEBOSS = "NPC_ThemeBoss";
        /// <summary>
        /// NPC 嘉年华Boss
        /// </summary>
        public const string NPC_CARNIVALBOSS = "NPC_CarnivalBoss";
        /// <summary>
        /// Prop 房间中的书
        /// </summary>
        public const string PROP_BOOK = "Prop_Book";
        #endregion

        #region ID
        /// <summary>
        /// 技能ID 最小值
        /// </summary>
        public const int SKILL_MIN_ID = 1;
        /// <summary>
        /// 技能ID 最大值
        /// </summary>
        public const int SKILL_MAX_ID = 500;
        /// <summary>
        /// 资源最小ID
        /// </summary>
        public const int RESOURCE_MIN_ID = 501;
        /// <summary>
        /// 资源最大ID
        /// </summary>
        public const int RESOURCE_MAX_ID = 999;
        /// <summary>
        /// 英雄最小ID
        /// </summary>
        public const int HERO_MIN_ID = 1000;
        /// <summary>
        /// 英雄最大ID
        /// </summary>
        public const int HERO_MAX_ID = 2000;
        /// <summary>
        /// 邮件最小ID
        /// </summary>
        public const int EMAIL_MIN_ID = 2001;
        /// <summary>
        /// 邮件最大ID
        /// </summary>
        public const int EMAIL_MAX_ID = 5000;
        /// <summary>
        /// 物品最小ID
        /// </summary>
        public const int ITEM_MIN_ID = 5001;
        /// <summary>
        /// 物品最大ID
        /// </summary>
        public const int ITEM_MAX_ID = 9999;
        /// <summary>
        /// 任务最小ID
        /// </summary>
        public const int TASK_MIN_ID = 10000;
        /// <summary>
        /// 任务最大ID
        /// </summary>
        public const int TASK_MAX_ID = 99999;
        /// <summary>
        /// 英雄皮肤最大ID
        /// </summary>
        public const int HERO_SKIN_MIN_ID = 100000;
        /// <summary>
        /// 英雄皮肤最大ID
        /// </summary>
        public const int HERO_SKIN_MAX_ID = 200000;
        /// <summary>
        /// 时装最小ID
        /// </summary>
        public const int FASHION_MIN_ID = 300000;
        /// <summary>
        /// 时装最大ID
        /// </summary>
        public const int FASHION_MAX_ID = 400000;

        /// <summary>
        /// 物品路由虚拟ID 最小ID
        /// </summary>
        public const int ITEM_ROUTE_MIN_ID = 1000000;
        /// <summary>
        /// 物品路由虚拟ID 最大ID
        /// </summary>
        public const int ITEM_ROUTE_MAX_ID = 1100000;


        #endregion

        public const string DATETIME_F_TO_STRING = "yyyy-MM-dd HH:mm:ss.ffff";
        public const string RECHARGE_CREATE = "create";
        public const string RECHARGE_MAKE = "make";
        public const string RECHARGE_GET = "get";

        public const int BATTLE_LEVEL_BASE = 500;//200;

        public const int BATTLE_RANKING_VALUE_BASE = 1000;
        public const int BATTLE_RANKING_VALUE_MINI = 1;

        public const string CARD_QUALITY_COMMON = "common";
        public const string CARD_QUALITY_RARE = "rare";
        public const string CARD_QUALITY_EPIC = "epic";
        public const string CARD_QUALITY_LEGENDARY = "legendary";

        public const string EMAIL_HERO_ID = "hero_id";
        public const string EMAIL_ITEM_ID = "item_id";
        public const string CAMP_ID = "camp";
        public const string NAME = "name";
        public const string FORT_ID = "fort_id";
        public const string DUNGEON_ID = "dungeon_id";
        public const string RANK = "rank";
        public const string ACCOUNT = "account";
        public const string PASSWORD = "password";
        public const string ACCOUNT_PASSWORD = "account_password";
            
        public const string MONEY = "money";
        public const string DAY = "day";
        public const string DIAMOND = "diamond";
    }

    static public class SexType
    {
        /// <summary>
        /// 男
        /// </summary>
        public const int Male = 1;
        /// <summary>
        /// 女
        /// </summary>
        public const int Famale = 2;

        public static bool IsMale(int sex)
        {
            if (sex == Male)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
