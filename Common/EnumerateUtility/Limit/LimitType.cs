using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum LimitType
    {
        BattleSoul = 1001,
        SoulRing = 1011,

        //-- 阵营
        //阵营星宿
        CampStars = 1021,
        CampNormal = 1031,
        CampPlay = 1041,
        CampLeader = 1051,
        //-- 养成
        Equipment = 1061,
        //-- 委派
        DelegationEvent = 1071,
        SoulBone = 1081,
        Property = 1091,

        //-- 猎杀魂兽
        Hunting = 1111,
        //猎杀魂兽组队
        HuntingTeam = 1113,

        //世界频道
        WorldChat = 1202,
        PersonChat = 1203,
        ChatTrumpet = 1205,

        FriendHeart = 1303,


        //福利副本
        BenefitsGold = 1601,
        BenefitsExp = 1602,
        BenefitsSoulBreath = 1603,
        BenefitsSoulPower = 1604,

        //整点Boss
        IntegralBoss = 1800,

        //秘境
        SecretArea = 2200,
        //异域迷岛
        Tower = 2210,
        //成神之路
        GodPath = 2212,

        //阵营商店开启
        CampShopOpen = 2304,
        //大斗魂场商店开启
        ArenaShopOpen = 2501,
        //普通商店（银币商店）开启
        NormalShopOpen = 2502,
        //促销商店（兑换商店）开启
        PromotionShopOpen = 2503,
        //刷新商店开启
        FreshShopOpen = 2505,
        //新商店1开启
        NewShop1Open = 2506,
        //新商店2开启
        NewShop2Open = 2507,
        //新商店3开启
        NewShop3Open = 2508,
        //新商店4开启
        NewShop4Open = 2509,
        //新商店5开启
        NewShop5Open = 2510,
        /// <summary>
        /// 活动
        /// </summary>
        Activity = 3007,
        //拟态训练 挂机
        Onhook = 3010,
        //挂机 快速战斗
        OnhookFastReward = 3011,

        //限时礼包
        GiftGainCharacter = 3015,
        GiftLevelUp = 3016,
        GiftBreak = 3017,
        GiftSoulRing = 3018,
        GiftSoulRingLevelUp = 3019,
        GiftSoulRingBreak = 3020,
        GiftGold = 3021,
        GiftDiamond = 3022,
        GiftSoulBone = 3023,
        GiftEquipmentUpgrade = 3024,
        GiftEquipmentInject = 3025,

        //藏宝图合成
        TreasureMapCompose = 3027,

        //海岛挑战
        IslandChallenge = 3201,

        //嘉年华
        CarnivalMall = 3301,//特卖场    
             
        //宠物战斗
        PetBattle = 5102,

        //时空塔
        SpaceTimeTower = 5103,
        /// <summary>
        /// 活动
        /// </summary>
        SpecialActivity = 4001,
        /// <summary>
        /// 流失
        /// </summary>
        RunAway = 4002,


        //漂流探宝
        DriftExplore = 5105,
    }
}
