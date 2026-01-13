using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum BagType
    {
        Normal = 1,//材料与消耗品用一个背包
        SoulRing = 2,
        Equip = 3,
        SoulBone = 4,
        Fashion = 5,
        FaceFrame = 6,
        ChatFrame = 7,
        HeroFragment = 8,
        HiddenWeapon = 9,
    }


    public enum MainType
    {
        /// <summary>
        /// 消耗品
        /// </summary>
        Consumable = 11,
        /// <summary>
        /// 材料
        /// </summary>
        Material = 21,
        /// <summary>
        /// 魂环
        /// </summary>
        SoulRing = 31,
        /// <summary>
        /// 魂骨
        /// </summary>
        SoulBone = 41,
        /// <summary>
        /// 装备
        /// </summary>
        Equip = 51,
        /// <summary>
        /// 时装
        /// </summary>
        Fashion = 61,
        /// <summary>
        /// 头像框
        /// </summary>
        FaceFrame = 71,
        /// <summary>
        /// 聊天框
        /// </summary>
        ChatFrame = 81,
        /// <summary>
        /// 伙伴碎片
        /// </summary>
        HeroFragment = 91,
        /// <summary>
        /// 暗器
        /// </summary>
        HiddenWeapon = 101,
    }

    public enum RewardDropType
    {
        /// <summary>
        /// 没找到
        /// </summary>
        None = 0,
        /// <summary>
        /// 固定奖励
        /// </summary>
        Fixed = 1,
        /// <summary>
        /// 独立随机
        /// </summary>
        Independent = 2,
        /// <summary>
        /// 整体随机
        /// </summary>
        Entirety = 3,
        /// <summary>
        /// 整体随机
        /// </summary>
        EntiretyNew = 4,
    }

    public enum RewardType
    {
        /// <summary>
        /// 货币（暂时添加 主要用于rewardmanager 
        /// 中掉落货币的情况，当有其他方式确定，需要删除该类型）
        /// </summary>
        Currencies = 1,
        /// <summary>
        /// 普通物品（非装备，魂骨，大部分情况应为消耗品）
        /// </summary>
        NormalItem = 2,
        /// <summary>
        /// 魂环
        /// </summary>
        SoulRing = 3,
        /// <summary>
        /// 魂骨
        /// </summary>
        SoulBone = 4,
        /// <summary>
        /// 装备
        /// </summary>
        Equip = 5,
        /// <summary>
        /// 任务
        /// </summary>
        Task = 6,
        /// <summary>
        /// 伙伴
        /// </summary>
        Hero = 7,
        /// <summary>
        /// 伙伴碎片
        /// </summary>
        HeroFragment = 9,
        /// <summary>
        /// 次数
        /// </summary>
        Counter = 10,
        /// <summary>
        /// 聊天气泡框
        /// </summary>
        ChatFrame = 11,
        /// <summary>
        /// 粮草
        /// </summary>
        Grain = 12,
        /// <summary>
        /// 暗器
        /// </summary>
        HiddenWeapon = 13,
        /// <summary>
        /// 时间物品
        /// </summary>
        ItemChange = 20,
        /// <summary>
        /// 宠物
        /// </summary>
        Pet = 21,
        /// <summary>
        /// 魂导器
        /// </summary>
        GuideSoulItem = 22,
    }

    /// <summary>
    /// 消耗品枚举类型
    /// </summary>
    public enum ConsumableType
    {
        /// <summary>
        /// 宝箱
        /// </summary>
        Box = 1,//
        /// <summary>
        /// 背包扩容
        /// </summary>
        Ticket = 2,//
        /// <summary>
        /// 称号
        /// </summary>
        Task = 5,//
        /// <summary>
        /// 阵营投票
        /// </summary>
        Vote = 6,
        /// <summary>
        /// 海神亲和力药水小
        /// </summary>
        AffinitySmall = 7,
        /// <summary>
        /// 海神亲和力药水
        /// </summary>
        AffinityNormal = 8,
        /// <summary>
        /// 背包扩容
        /// </summary>
        SpaceTicket = 9,
        /// <summary>
        /// 遥控骰子
        /// </summary>
        HeightItemControl = 11,
        /// <summary>
        /// 点数翻倍
        /// </summary>
        HeightItemDouble = 12,
        /// <summary>
        /// 额外一次
        /// </summary>
        HeightItemAddOnce = 13,
        /// <summary>
        /// 烟花
        /// </summary>
        FireWork = 14,
        /// <summary>
        /// 魂师徽章
        /// </summary>
        HeroTitleLevelBadge = 15,
        /// <summary>
        /// 陣營戰屬性道具
        /// </summary>
        CampBattleNatureItem = 16,
        /// <summary>
        /// 改名卡
        /// </summary>
        ChangeNameCard = 17,
        /// <summary>
        /// 挂机经验卡
        /// </summary>
        OnhookExpCard = 18,
        /// <summary>
        /// 挂机金币卡
        /// </summary>
        OnhookGoldCard = 19,
        /// <summary>
        /// 拼图碎片
        /// </summary>
        JigsawPuzzlePieces = 20,
        /// <summary>
        /// 充值代币
        /// </summary>
        RechargeToken = 21,
        /// <summary>
        /// 藏宝图
        /// </summary>
        TreasureMap = 22,
        /// <summary>
        /// 称号卡
        /// </summary>
        TitleCard = 23,
        /// <summary>
        /// 月卡激活
        /// </summary>
        MonthCardActivate = 24,
        /// <summary>
        /// 装备强化等级石
        /// </summary>
        EquipmentUpgradeLevelStone = 25,
        /// <summary>
        /// 重置钻石礼包双倍
        /// </summary>
        ResetDiamondGiftDoubleFlag = 26,
        /// <summary>
        /// 改变钻石礼包钻石倍率
        /// </summary>
        ChangeDiamondGiftRatio = 27,
        /// <summary>
        /// 根据已经获得的最高品质的装备决定品质的装备
        /// </summary>
        EquipQualityByMaxQualityEquip = 31,
        /// <summary>
        /// 根据已经获得的最高品质的魂骨决定品质的魂骨
        /// </summary>
        SoulBoneQualityByMaxQualitySoulBone = 32,
        /// <summary>
        /// 根据当前秘境进度决定随机概率的玄玉
        /// </summary>
        XuanyuBySecretArea= 33,
        /// <summary>
        /// 商店折扣券
        /// </summary>
        ShopCoupon = 34,
        /// <summary>
        /// 主题烟花
        /// </summary>
        ThemeFirework = 35,
        /// <summary>
        /// 自选宝箱
        /// </summary>
        ChooseBox = 40,
        /// <summary>
        /// 食物
        /// </summary>
        Food = 101,
        /// <summary>
        /// 7连抽卡
        /// </summary>
        DrawCard7 = 4008,
        /// <summary>
        /// 普通兽魂
        /// </summary>
        //EquipmentUpgrade1 = 6301,
        ///// <summary>
        ///// 稀有兽魂
        ///// </summary>
        //EquipmentUpgrade2 = 6302,
        /// <summary>
        /// 史诗兽魂
        /// </summary>
       EquipmentGhost3 = 6303,
        ///// <summary>
        ///// 传说兽魂
        ///// </summary>
        //EquipmentGhost4 = 6303,
        /// <summary>
        /// 装备强化晶石
        /// </summary>
        EquipmentSpar = 6601,
        /// <summary>
        /// 猎杀魂兽扫荡券
        /// </summary>
        HuntingSweep = 7201,
    }

    public enum ItemOperationType
    {
        BothUseAndSell = 0,
        OnlyUse =1,
        OnlySell = 2,
    }

    /// <summary>
    /// 装备穿戴类型
    /// </summary>
    public enum EquipIndexType
    {
        None = 0,//未被穿戴
    }
}
