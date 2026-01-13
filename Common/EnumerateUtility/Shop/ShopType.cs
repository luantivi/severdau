using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum ShopRefreshType
    {
        /// <summary>
        /// 上方无货币显示
        /// </summary>
        None = 0,
        /// <summary>
        /// 物品固定，跟随等级更新
        /// </summary>
        Normal = 1,
        /// <summary>
        /// 定时刷新，物品只能购买一份
        /// </summary>
        Timing = 2,
        /// <summary>
        /// 玩家手动刷新
        /// </summary>
        User = 3,
    }

    public enum GiftType
    {
        Item = 1,
        Pet = 2,
        BonusTreasure = 3,
        Vip = 4,
        PetChange = 5,
    }

    public enum ShopType
    {
        None = 0,
        /// <summary>
        /// 魂骨商店
        /// </summary>
        SoulBone = 1,
        /// <summary>
        /// 大斗魂场商店
        /// </summary>
        Arena = 2,
        /// <summary>
        /// 普通商店（银币商店）
        /// </summary>
        Normal = 3,
        /// <summary>
        /// 促销商店（兑换商店）
        /// </summary>
        Promotion = 4,
        /// <summary>
        /// 刷新商店(索托城商店)
        /// </summary>
        Refresh = 5,
        /// <summary>
        /// 阵营商店
        /// </summary>
        Camp = 6,
        /// <summary>
        /// 魂师传记节点商店
        /// </summary>
        TowerNodeShop = 7,
        /// <summary>
        /// 新商店2
        /// </summary>
        NewShop2 = 8,
        /// <summary>
        /// 新商店3
        /// </summary>
        NewShop3 = 9,
        /// <summary>
        /// 新商店4
        /// </summary>
        NewShop4 = 10,
        /// <summary>
        /// 新商店5
        /// </summary>
        NewShop5 = 11,
        /// <summary>
        /// 新商店5
        /// </summary>
        IslandChallengeNodeShop = 12,
        /// <summary>
        /// 新商店5
        /// </summary>
        TravelNodeShop = 13,
        /// <summary>
        /// 漂流探宝商店
        /// </summary>
        DriftExploreShop = 14,
    }

    public enum CommonShopRefresh
    {
        /// <summary>
        /// 不刷新
        /// </summary>
        None = 0,
        /// <summary>
        /// 自动刷新
        /// </summary>
        Auto = 1,
        /// <summary>
        /// 手动刷新
        /// </summary>
        User = 2,
        /// <summary>
        /// 自动手动都有
        /// </summary>
        Both = 3,
    }

    public enum RefreshFreqType
    {
        None = 0,

        Daily = 1,

        Weekly = 2,

        Monthly = 3,
    }
}
