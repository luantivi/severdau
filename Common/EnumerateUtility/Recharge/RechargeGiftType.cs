using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum RechargeGiftType
    {
        None = 0,
        /// <summary>
        /// 常规礼包
        /// </summary>
        Common = 1,
        /// <summary>
        /// 首充
        /// </summary>
        FirstRecharge = 2,
        /// <summary>
        /// 限时礼包
        /// </summary>
        LimitTime = 3,
        /// <summary>
        /// 月卡
        /// </summary>
        MonthCard = 5,
        /// <summary>
        /// 魂师手札
        /// </summary>
        PassCard = 8,
        /// <summary>
        /// 主题通行证
        /// </summary>
        ThemePass = 9,
        /// <summary>
        /// 主题Boss
        /// </summary>
        ThemeBoss = 11,
        /// <summary>
        /// 成长基金
        /// </summary>
        GrowthFund = 12,
        /// <summary>
        /// 1元礼包
        /// </summary>
        PettyMoney = 13,
        /// <summary>
        /// 暗器
        /// </summary>
        HiddenWeapon = 14,
        /// <summary>
        /// 每日充值
        /// </summary>
        DailyRecharge = 15,
        /// <summary>
        /// 角色七日奖励
        /// </summary>
        HeroDaysRewards = 16,
        /// <summary>
        /// 海岛宝藏
        /// </summary>
        SeaTreasure = 17,
        /// <summary>
        /// 新服促销
        /// </summary>
        NewServerPromotion = 18,
        /// <summary>
        /// 幽香草园
        /// </summary>
        Garden = 19,
        /// <summary>
        /// 直购礼包
        /// </summary>
        DirectPurchase = 20,
        /// <summary>
        /// 乾坤问情
        /// </summary>
        DivineLove = 21,
        /// <summary>
        /// 幸运翻翻乐
        /// </summary>
        LuckyFlipCard = 22,
        /// <summary>
        /// 海岛登高
        /// </summary>
        IslandHigh = 23,
        /// <summary>
        /// 海岛登高礼包
        /// </summary>
        IslandHighGift = 24,
        /// <summary>
        /// 三叉戟礼包
        /// </summary>
        Trident = 25,
        /// <summary>
        /// 端午活动
        /// </summary>
        DragonBoat = 26,
        /// <summary>
        /// 昊天石壁
        /// </summary>
        StoneWall = 27,
        //嘉年华Boss
        CarnivalBoss = 28,
        /// <summary>
        /// 嘉年华累充
        /// </summary>
        CarnivalRecharge = 29,
        /// <summary>
        /// 微商城
        /// </summary>
        VWall = 30,
        /// <summary>
        /// 嘉年华特卖场
        /// </summary>
        CarnivalMall = 31,
        /// <summary>
        /// 史莱克邀约
        /// </summary>
        ShrekInvitation = 32,
        /// <summary>
        /// 轮盘
        /// </summary>
        Roulette = 33,
        /// <summary>
        /// 皮划艇
        /// </summary>
        Canoe = 34,
        /// <summary>
        /// 中秋
        /// </summary>
        MidAutumn = 35,
        /// <summary>
        /// 主题烟花
        /// </summary>
        ThemeFirework = 36,
        /// <summary>
        /// 九考试炼
        /// </summary>
        NineTest = 37,
        /// <summary>
        /// 钻石返利
        /// </summary>
        DiamondRebate = 38,
        /// <summary>
        /// 新直购礼包
        /// </summary>
        NewRechargeGift = 39,
        /// <summary>
        /// 玄天宝箱
        /// </summary>
        XuanBox = 40,
        /// <summary>
        /// n日连续充值
        /// </summary>
        DaysRecharge = 41,
        /// <summary>
        /// 九笼祈愿
        /// </summary>
        WishLantern = 42,
        /// <summary>
        /// 夺宝翻翻乐
        /// </summary>
        TreasureFlipCard = 43,
        /// <summary>
        /// 史莱克乐园
        /// </summary>
        Shrekland = 44,
        /// <summary>
        /// 魔鬼训练
        /// </summary>
        DevilTraining = 45,
        /// <summary>
        /// 神域赐福
        /// </summary>
        DomainBenediction = 46,
        /// <summary>
        /// 漂流探宝
        /// </summary>
        DriftExplore = 47,
    }

    public enum RechargeGiftTimeType
    {
        None = 0,
        /// <summary>
        /// 暗器
        /// </summary>
        HiddenWeaponStart = 1,
        /// <summary>
        /// 海岛宝藏
        /// </summary>
        SeaTreasureStart = 2,
        /// <summary>
        /// 幽香草园
        /// </summary>
        GardenStart = 3,
        /// <summary>
        /// 幽香草园
        /// </summary>
        GardenEndReward = 4,
        /// <summary>
        /// 乾坤问情
        /// </summary>
        DivineLoveStart = 5,
        /// <summary>
        /// 主题Boss开启
        /// </summary>
        ThemeBossStart = 6,
        /// <summary>
        /// 主题Boss结束
        /// </summary>
        ThemeBossEnd = 7,
        /// <summary>
        /// 海岛登高礼包开始
        /// </summary>
        IslandHighGiftStart = 8,

        /// <summary>
        /// 海岛登高
        /// </summary>
        IslandHighStart = 9,
        /// <summary>
        /// 海岛登高
        /// </summary>
        IslandHighEnd = 10,
        /// <summary>
        /// 海岛登高最终阶段结算阶段1-7
        /// </summary>
        IslandHighFianlStage1 = 11,
        IslandHighFianlStage2 = 12,
        IslandHighFianlStage3 = 13,
        IslandHighFianlStage4 = 14,
        IslandHighFianlStage5 = 15,
        IslandHighFianlStage6 = 16,
        IslandHighFianlStage7 = 17,
        /// <summary>
        /// 三叉戟
        /// </summary>
        Trident = 20,
        /// <summary>
        /// 端午活动开始
        /// </summary>
        DragonBoatStart = 21,
        /// <summary>
        /// 昊天石壁开始
        /// </summary>
        StoneWallStart = 22,
        /// <summary>
        /// 嘉年华Boss开始
        /// </summary>
        CarnivalBossStart = 23,
        /// <summary>
        /// 嘉年华累充开始
        /// </summary>
        CarnivalRechargeStart = 24,
        /// <summary>
        /// 嘉年华特卖场开始
        /// </summary>
        CarnivalMallStart = 25,
        /// <summary>
        /// 角色七日奖开始
        /// </summary>
        HeroDaysRewardsStart = 26,
        /// <summary>
        /// 史莱克邀约
        /// </summary>
        ShrekInvitaionStart = 27,
        /// <summary>
        /// 轮盘开始
        /// </summary>
        RouletteStart = 28,
        /// <summary>
        /// 轮盘结束
        /// </summary>
        RouletteEnd = 29,
        /// <summary>
        /// 皮划艇开始
        /// </summary>
        CanoeStart = 30,
        /// <summary>
        /// 皮划艇结束
        /// </summary>
        CanoeEnd = 31,
        /// <summary>
        /// 皮划艇礼包开始
        /// </summary>
        CanoeGiftStart = 32,
        /// <summary>
        /// 登高礼包3开始
        /// </summary>
        IslandGiftThreeStart = 33,
        /// <summary>
        /// 新服三叉戟结束
        /// </summary>
        NewServerTridentEnd = 34,
        /// <summary>
        /// 中秋活动开始
        /// </summary>
        MidAutumnStart = 35,
        /// <summary>
        /// 中秋活动结束
        /// </summary>
        MidAutumnEnd = 36,
        /// <summary>
        /// 主题烟花开始
        /// </summary>
        ThemeFireworkStart = 37,
        /// <summary>
        /// 主题烟花结束
        /// </summary>
        ThemeFireworkEnd = 38,
        /// <summary>
        /// 活动商店开启
        /// </summary>
        ActivityShopStart = 39,
        /// <summary>
        /// 活动商店结束
        /// </summary>
        ActivityShopEnd = 40,
        /// <summary>
        /// 九考试炼开始
        /// </summary>
        NineTestStart = 41,
        /// <summary>
        /// 九考试炼结束
        /// </summary>
        NineTestEnd = 42,
        /// <summary>
        /// 钻石返利开始
        /// </summary>
        DiamondRebateStart = 43,
        /// <summary>
        /// 玄天宝箱开始
        /// </summary>
        XuanBoxStart = 44,
        /// <summary>
        /// 九笼祈愿开始
        /// </summary>
        WishLanternStart = 45,
        /// <summary>
        /// 新直购礼包
        /// </summary>
        NewRechargeGiftStart = 46,
        /// <summary>
        /// n日连续充值
        /// </summary>
        DaysRechargeStart = 48,
        /// <summary>
        /// 史莱克乐园
        /// </summary>
        ShreklandStart = 49,
        /// <summary>
        /// 魔鬼训练
        /// </summary>
        DevilTrainingStart = 50,
        /// <summary>
        /// 神域赐福
        /// </summary>
        DomainBenedictionStart = 51,
    }

    public enum CommonGiftType
    {
        None = 0,
        Daily = 1,
        Weekly = 2,
        Monthly = 3,
        Diamond = 4,
    }

    public enum FirstRechargeType
    {
        FirstDay = 1,
        SecondDay = 2,
        ThirdDay = 3,
    }

    public enum MonthCardType
    {
        Normal = 1,
        Super = 2,
    }

    public enum GrowthFundType
    {
        Normal = 1,
        Super = 2,
    }

    public enum VMallItemType
    {
        RechargeToken = 1,//代金券
    }

    public enum IslandHighGiftSubType
    {
        IslandHigh = 1,//登高
        Canoe = 2,//皮划艇
        Three = 3,
    }
}
