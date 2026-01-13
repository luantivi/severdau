using System.Collections.Generic;
using System.Runtime.Serialization;

namespace ServerModels
{
    [DataContract]
    public class ArenaInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int uid
        { get; set; }
        [DataMember(Order = 1, IsRequired = true)]
        public string name
        { get; set; }
        [DataMember(Order = 2, IsRequired = true)]
        public int rank
        { get; set; }
        [DataMember(Order = 3, IsRequired = true)]
        public int highestRank
        { get; set; }
        [DataMember(Order = 4, IsRequired = true)]
        public int yesterdayRank
        { get; set; }
    }

    [DataContract]
    public class FamilyMemberInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int uid { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public string name { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public string famlilyTitle { get; set; }
    }

    [DataContract]
    public class FamilyDungeonInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int familyDungeonId { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public int familyCurHp { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public int familyMaxHp { get; set; }
    }

    [DataContract]
    public class FamilyInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public List<FamilyMemberInfo> familyMemberList
        { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public List<FamilyDungeonInfo> familyDungeonList
        { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public string familyName
        { get; set; }

        [DataMember(Order = 3, IsRequired = true)]
        public int familyContribution
        { get; set; }

        [DataMember(Order = 4, IsRequired = true)]
        public int familyLevel 
        { get; set; }

        [DataMember(Order = 5, IsRequired = true)]
        public int familyRank
        { get; set; }
    }

    [DataContract]
    public class ZoneInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int subId { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public ulong memory { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public int frame { get; set; }

        [DataMember(Order = 3, IsRequired = true)]
        public int sleep { get; set; }

        [DataMember(Order = 4, IsRequired = true)]
        public int onlineCount { get; set; }

        [DataMember(Order = 5, IsRequired = true)]
        public int mapCount { get; set; }

        [DataMember(Order = 6, IsRequired = true)]
        public int dungeonCount = 6;
    }

    [DataContract]
    public class ServerInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public List<ZoneInfo> zoneList
        { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public int mainId
        { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public bool managerOn
        { get; set; }

        [DataMember(Order = 3, IsRequired = true)]
        public bool relationOn
        { get; set; }

        [DataMember(Order = 4, IsRequired = true)]
        public int totalCount 
        { get; set; }
    }

    [DataContract]
    public class GigtCode
    {
        [DataMember(Order = 0, IsRequired = true)]
        public bool received { get; set; }
    }

    [DataContract]
    public class GameCounter
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int uid { get; set; }
        [DataMember(Order = 1, IsRequired = true)]
        public string name { get; set; }
        [DataMember(Order = 2, IsRequired = true)]
        public int coinDungeonCount { get; set; }
        [DataMember(Order = 3, IsRequired = true)]
        public int expDungeonCount { get; set; }
        [DataMember(Order = 4, IsRequired = true)]
        public int treasureDungeonCount { get; set; }
        [DataMember(Order = 5, IsRequired = true)]
        public int teamNormalDungeonCount1 { get; set; }
        [DataMember(Order = 6, IsRequired = true)]
        public int teamNormalDunegonCount2 { get; set; }
        [DataMember(Order = 7, IsRequired = true)]
        public int teamNormalDunegonCount3 { get; set; }
        [DataMember(Order = 8, IsRequired = true)]
        public int teamGuardDungeonCount { get; set; }
        [DataMember(Order = 9, IsRequired = true)]
        public int teamBossDungeonCount { get; set; }
        [DataMember(Order = 10, IsRequired = true)]
        public int pveExpTime { get; set; }
        [DataMember(Order = 11, IsRequired = true)]
        public int pvpExp { get; set; }
        [DataMember(Order = 12, IsRequired = true)]
        public int pvpExpTime { get; set; }
        [DataMember(Order = 13, IsRequired = true)]
        public int familyBossCount { get; set; }
        [DataMember(Order = 14, IsRequired = true)]
        public int weekDiamondObtainFreq { get; set; }
        [DataMember(Order = 15, IsRequired = true)]
        public int diamondObtainFreq { get; set; }
        [DataMember(Order = 16, IsRequired = true)]
        public int challengeNumber { get; set; }
        [DataMember(Order = 17, IsRequired = true)]
        public int accumulateTotal { get; set; }
    }

    [DataContract]
    public class ChangeFmailyName
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int result { get; set; }
        [DataMember(Order = 1, IsRequired = true)]
        public string oldName { get; set; }
        [DataMember(Order = 2, IsRequired = true)]
        public string newName { get; set; }
    }

    [DataContract]
    public class FamilyPractise
    {
        [DataMember(Order = 0, IsRequired = true)] // 家族修炼id
        public int id { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 家族修炼等级
        public int level { get; set; }
    }

    [DataContract]
    public class CharAllInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int uid
        { get; set; }
        [DataMember(Order = 1, IsRequired = true)]
        public string name
        { get; set; }
        [DataMember(Order = 2, IsRequired = true)]
        public string accountName
        { get; set; }
        [DataMember(Order = 3, IsRequired = true)]
        public int level
        { get; set; }
        [DataMember(Order = 4, IsRequired = true)]
        public int sex
        { get; set; }

        [DataMember(Order = 5, IsRequired = true)]
        public int camp
        { get; set; }

        [DataMember(Order = 6, IsRequired = true)]
        public int battlePower
        { get; set; }

        [DataMember(Order = 7, IsRequired = true)]
        public string timeCreated
        { get; set; }
        [DataMember(Order = 8, IsRequired = true)]
        public string lastLoginTime
        { get; set; }
        [DataMember(Order = 9, IsRequired = true)]
        public string lastOfflineTime
        { get; set; }
        [DataMember(Order = 10, IsRequired = true)]
        public int freezeState
        { get; set; }
        [DataMember(Order = 11, IsRequired = true)]
        public string freezeTime
        { get; set; }
        [DataMember(Order = 12, IsRequired = true)]
        public string freezeReason
        { get; set; }
        [DataMember(Order = 13, IsRequired = true)]
        public string silenceTime
        { get; set; }
        [DataMember(Order = 14, IsRequired = true)]
        public string silenceReason
        { get; set; }
        [DataMember(Order = 15, IsRequired = true)]
        public int exp
        { get; set; }
        [DataMember(Order = 16, IsRequired = true)]
        public int gold
        { get; set; }
        [DataMember(Order = 17, IsRequired = true)]
        public int diamond
        { get; set; }
        [DataMember(Order = 18, IsRequired = true)]
        public int soulCrystal
        { get; set; }
        [DataMember(Order = 19, IsRequired = true)]
        public int soulPower
        { get; set; }
        [DataMember(Order = 20, IsRequired = true)]
        public int soulDust
        { get; set; }
        [DataMember(Order = 21, IsRequired = true)]
        public int soulBreath
        { get; set; }
        [DataMember(Order = 22, IsRequired = true)]
        public int friendlyHeart
        { get; set; }
        [DataMember(Order = 23, IsRequired = true)]
        public int arenaCoin
        { get; set; }
        [DataMember(Order = 24, IsRequired = true)]
        public int secretAreaCoin
        { get; set; }
        [DataMember(Order = 25, IsRequired = true)]
        public int spaceTimePower
        { get; set; }
        [DataMember(Order = 26, IsRequired = true)]
        public int smeltCoin
        { get; set; }
        [DataMember(Order = 27, IsRequired = true)]
        public int accumulateTotal
        { get; set; }
    }
    

    [DataContract]
    public class ItemSimpleInfo
    {
        [DataMember(Order = 0, IsRequired = true)] // 物品uid
        public string uid { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 物品个数
        public int num { get; set; }
    }

    [DataContract]
    public class ItemTypeList
    {
        [DataMember(Order = 0, IsRequired = true)] // 角色uid
        public int uid { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 物品类型
        public int itemType { get; set; }
        [DataMember(Order = 2, IsRequired = true)] // 物品类型
        public List<ItemSimpleInfo> itemList { get; set; }
        [DataMember(Order = 3, IsRequired = true)] // 物品名称
        public string itemName { get; set; }
    }

    [DataContract]
    public class PetSimpleInfo
    {
        [DataMember(Order = 0, IsRequired = true)] // pet uid
        public string uid { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 宠物个数
        public int num { get; set; }
    }

    [DataContract]
    public class PetTypeList
    {
        [DataMember(Order = 0, IsRequired = true)] // 角色uid
        public int uid { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 宠物类型
        public int petType { get; set; }
        [DataMember(Order = 2, IsRequired = true)] // 宠物列表
        public List<PetSimpleInfo> petList { get; set; }
        [DataMember(Order = 3, IsRequired = true)] // 宠物名称
        public string petName { get; set; }
    }

    [DataContract]
    public class PetMountList
    {
        [DataMember(Order = 0, IsRequired = true)] // 角色uid
        public int uid { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 坐骑type列表
        public List<string> petMountTypeList { get; set; }
        [DataMember(Order = 2, IsRequired = true)] // 当前坐骑
        public string curPetMount { get; set; }
    }

    [DataContract]
    public class DeletePet
    {
        [DataMember(Order = 0, IsRequired = true)] // 角色uid
        public int uid { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 宠物uid
        public string petUid { get; set; }
    }

    [DataContract]
    public class DeletePetMount
    {
        [DataMember(Order = 0, IsRequired = true)] // 角色uid
        public int uid { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 坐骑类型
        public int petMountType { get; set; }
    }

    [DataContract]
    public class EquipInfo
    {
        [DataMember(Order = 0, IsRequired = true)] // 物品类型
        public int itemType { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 精炼等级
        public int strengthLevel { get; set; }
        [DataMember(Order = 2, IsRequired = true)] // 冲星等级
        public int starLevel { get; set; }
        [DataMember(Order = 3, IsRequired = true)] // 镶嵌宝石
        public string mosaics { get; set; }
        [DataMember(Order = 4, IsRequired = true)] // VIP宝石
        public string vipMosaics { get; set; }
        [DataMember(Order = 5, IsRequired = true)] // 物品名称
        public string itemName { get; set; }
    }

    [DataContract]
    public class EquipList
    {
        [DataMember(Order = 0, IsRequired = true)] // 角色uid
        public int uid { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 装备列表
        public List<EquipInfo> equipList { get; set; }
    }

    [DataContract]
    public class GMPetInfo
    {
        [DataMember(Order = 0, IsRequired = true)] // 宠物类型
        public int petType { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 经验
        public ulong exp { get; set; }
        [DataMember(Order = 2, IsRequired = true)] // 等级
        public int level { get; set; }
        [DataMember(Order = 3, IsRequired = true)] // 宠物升星等级
        public int petStarLevel { get; set; }
        [DataMember(Order = 4, IsRequired = true)] // 宠物名称
        public string petName { get; set; }
    }

    [DataContract]
    public class PetList
    {
        [DataMember(Order = 0, IsRequired = true)] // 角色uid
        public int uid { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 装备列表
        public List<GMPetInfo> petList { get; set; }
    }

    [DataContract]
    public class PetMountStrength
    {
        [DataMember(Order = 0, IsRequired = true)] // 角色uid
        public int uid { get; set; }
        [DataMember(Order = 1, IsRequired = true)]
        public int exp { get; set; }
        [DataMember(Order = 2, IsRequired = true)]
        public int level { get; set; }
        [DataMember(Order = 3, IsRequired = true)] // 坐骑突破等级
        public int petMountStarLevel { get; set; }
    }

    [DataContract]
    public class DeleteItem
    {
        [DataMember(Order = 0, IsRequired = true)] // 物品uid
        public string itemUid { get; set; }
    }

    [DataContract]
    public class DeleteChar
    {
        [DataMember(Order = 0, IsRequired = true)] // 角色uid
        public int uid { get; set; }
    }

    [DataContract]
    public class ServerList
    {
        [DataMember(Order = 0, IsRequired = true)] // 服务器列表
        public List<int> servers { get; set; }
    }

    [DataContract]
    public class RecentLoginServers
    {
        [DataMember(Order = 0, IsRequired = true)] // 最近登录服务器列表
        public List<int> recentServers { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 账号名
        public string accountName { get; set; }
    }

    [DataContract]
    public class CharInfo
    {
        [DataMember(Order = 0, IsRequired = true)] // 角色uid
        public int uid { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 角色名
        public string name { get; set; }
    }

    [DataContract]
    public class CharacterListByAccountName
    {
        [DataMember(Order = 0, IsRequired = true)] // 角色信息列表
        public List<CharInfo> charInfoList { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 账号名
        public string accountName { get; set; }
    }

    [DataContract]
    public class OrderInfo
    {
        [DataMember(Order = 0, IsRequired = true)] // 订单号
        public string orderId
        { get; set; }

        [DataMember(Order = 1, IsRequired = true)] // 金额
        public float money
        { get; set; }

        [DataMember(Order = 2, IsRequired = true)] // 时间
        public string time
        { get; set; }

        [DataMember(Order = 3, IsRequired = true)] // 状态
        public int state
        { get; set; }

        [DataMember(Order = 4, IsRequired = true)] // 产品ID
        public int productId 
        { get; set; }

        [DataMember(Order = 5, IsRequired = true)] // 产品名称
        public string productName
        { get; set; }

        [DataMember(Order = 6, IsRequired = true)] // 充值方式
        public string rechargeWay
        { get; set; }
        
        [DataMember(Order = 7, IsRequired = true)] // 订单信息
        public string orderInfo
        { get; set; }
        
        [DataMember(Order = 8, IsRequired = true)] // 奖励获取状态
        public int getState
        { get; set; }
    }

    [DataContract]
    public class Orders
    {
        [DataMember(Order = 0, IsRequired = true)] // 订单列表
        public List<OrderInfo> orderList { get; set; }

        [DataMember(Order = 1, IsRequired = true)] // 页数
        public int page { get; set; }

        [DataMember(Order = 2, IsRequired = true)] // 总数据量
        public int dataCount { get; set; }
     
        [DataMember(Order = 3, IsRequired = true)] // 总数据量
        public int result { get; set; }
    }

    [DataContract]
    public class SpecItem
    {
        [DataMember(Order = 0, IsRequired = true)] // 物品uid
        public string itemUid { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 精炼等级
        public int strengthLevel { get; set; }
        [DataMember(Order = 2, IsRequired = true)] // 冲星等级
        public int starLevel { get; set; }
        [DataMember(Order = 3, IsRequired = true)] // 镶嵌宝石
        public string mosaics { get; set; }
        [DataMember(Order = 4, IsRequired = true)] // VIP宝石
        public string vipMosaics { get; set; }
        [DataMember(Order = 5, IsRequired = true)] // 物品类型
        public int itemType { get; set; }
        [DataMember(Order = 6, IsRequired = true)] // 角色uid
        public int uid { get; set; }
    }

    [DataContract]
    public class SpecPet
    {
        [DataMember(Order = 0, IsRequired = true)] // 宠物uid
        public string petUid { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // 经验
        public ulong exp { get; set; }
        [DataMember(Order = 2, IsRequired = true)] // 等级
        public int level { get; set; }
        [DataMember(Order = 3, IsRequired = true)] // 宠物升星等级
        public int petStarLevel { get; set; }
        [DataMember(Order = 4, IsRequired = true)] // 宠物类型
        public int petType { get; set; }
        [DataMember(Order = 5, IsRequired = true)] // 角色uid
        public int uid { get; set; }
    }

    [DataContract]
    public class Hero
    { 
        [DataMember(Order = 0, IsRequired = true)]
        public int id;
        [DataMember(Order = 1, IsRequired = true)]
        public int level;
        [DataMember(Order = 2, IsRequired = true)]
        public int exp;
        [DataMember(Order = 3, IsRequired = true)]
        public int equipIndex;
        [DataMember(Order = 4, IsRequired = true)]
        public int state;
        [DataMember(Order = 5, IsRequired = true)]
        public int titleLevel;
        [DataMember(Order = 6, IsRequired = true)]
        public int awakenLevel;
        [DataMember(Order = 7, IsRequired = true)]
        public int stepsLevel;
        [DataMember(Order = 8, IsRequired = true)]
        public int strength;
        [DataMember(Order = 9, IsRequired = true)]
        public int physical;
        [DataMember(Order = 10, IsRequired = true)]
        public int agility;
        [DataMember(Order = 11, IsRequired = true)]
        public int outburst; 
        [DataMember(Order = 12, IsRequired = true)]
        public bool isGod; 
    }

    [DataContract]
    public class HeroList
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int uid;

        [DataMember(Order = 1, IsRequired = true)]
        public List<Hero> list;
    }


    [DataContract]
    public class Skill
    { 
        [DataMember(Order = 0, IsRequired = true)]
        public int ownerUid;
        [DataMember(Order = 1, IsRequired = true)]
        public int id;
        [DataMember(Order = 2, IsRequired = true)]
        public int position0;
        [DataMember(Order = 3, IsRequired = true)]
        public int position1;
        [DataMember(Order = 4, IsRequired = true)]
        public int position2;
        [DataMember(Order = 5, IsRequired = true)]
        public int level;
        [DataMember(Order = 6, IsRequired = true)]
        public uint exp;
        [DataMember(Order = 7, IsRequired = true)]
        public int count;
    }

    [DataContract]
    public class SkillList
    {
        [DataMember(Order = 0, IsRequired = true)]
        public List<Skill> list;
    }

    [DataContract]
    public class HeroComment
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int uid; // 作者uid
        [DataMember(Order = 1, IsRequired = true)]
        public string name; //作者名 
        [DataMember(Order = 2, IsRequired = true)]
        public string time; // 评论时间
        [DataMember(Order = 3, IsRequired = true)]
        public string content; // 评论内容
        [DataMember(Order = 4, IsRequired = true)]
        public int likesCount; // 赞数量
        [DataMember(Order = 5, IsRequired = true)]
        public int index; // 索引id
    }

    public class HeroCommentList
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int heroId; // 英雄id
        [DataMember(Order = 1, IsRequired = true)]
        public int page; // 当前页数
        [DataMember(Order = 2, IsRequired = true)]
        public int commentCount; // 该英雄总评论数量
        [DataMember(Order = 2, IsRequired = true)]
        public List<HeroComment> commentList; // 评论内容列表
    }

    [DataContract]
    public class TipOff
    {
        [DataMember(Order = 0, IsRequired = true)] // id
        public int id { get; set; }
        [DataMember(Order = 1, IsRequired = true)] // serverId
        public int serverId { get; set; }
        [DataMember(Order = 2, IsRequired = true)] //  举报人名字
        public string name { get; set; }
        [DataMember(Order = 3, IsRequired = true)] //  被举报Uid
        public int destUid { get; set; }
        [DataMember(Order = 4, IsRequired = true)] // 被举报用户名
        public string destName { get; set; }
        [DataMember(Order = 5, IsRequired = true)] // 举报类型
        public int type { get; set; }
        [DataMember(Order = 6, IsRequired = true)] // 聊天记录
        public string content { get; set; }
        [DataMember(Order = 7, IsRequired = true)] // 描述
        public string description { get; set; }
        [DataMember(Order = 8, IsRequired = true)] // 举报日期
        public string time { get; set; }
    }

    [DataContract]
    public class TipOffList
    {       
        [DataMember(Order = 0, IsRequired = true)]
        public int curPage { get; set; }         //页码

        [DataMember(Order = 1, IsRequired = true)]
        public int totalCount { get; set; }      //总量
        [DataMember(Order = 2, IsRequired = true)]
        public List<TipOff> list { get; set; }  //举报信息
        [DataMember(Order = 3, IsRequired = true)]
        public int result { get; set; }           //结果
    }

    [DataContract]
    public class IgnoreTipOff
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int result { get; set; }           //结果       
    }

    public class ReqGetItemInfo
    {
        public int ServerId { get; set; }           //服务器id       
        public int UserId { get; set; }           //用户id
        public int RewardType { get; set; }           //道具类型
        public int ItemId { get; set; }           //道具类型
    }

    public class ResGetItemInfo
    {
        public int UserId { get; set; }           //用户id
        public int RewardType { get; set; }           //道具类型
        public List<ResItemInfo> ItemList { get; set; }
        public int result { get; set; }//操作结果
    }

    public class ResItemInfo
    {
        public string ItemUid { get; set; }// 道具唯一id
        public string ItemName { get; set; }
        public int ItemId { get; set; }//道具id（配置表Id）
        public int RewardType { get; set; } //道具类型
        public int ItemNum { get; set; } //道具数量

        public int Year { get; set; }
        public int MainNature { get; set; }
        public int SpecNature1 { get; set; }//特殊属性1
        public int SpecNature2 { get; set; }//特殊属性2
        public int SpecNature3 { get; set; }//特殊属性3
        public int SpecNature4 { get; set; }//特殊属性4
        public int Level { get; set; }//强化等级
    }

    public class ReqDeleteItemNum : ReqGetItemInfo
    {
        public ulong ItemUid { get; set; }           //道具唯一id
        public int ItemNum { get; set; }           //数量
    }

    public class ResDeleteItemNum
    {
        public ulong ItemUid { get; set; }      //道具唯一id
        public int ItemId { get; set; }  //道具id
        public int ItemNum { get; set; }//删除后的道具数量
        public int result { get; set; }//操作结果
    }

    public class ReqDelActivityProgress
    {
        public int ServerId { get; set; }           //服务器id       
        public int UserId { get; set; }           //用户id
        public int ActivityType { get; set; }           //活动类型
        public int Num { get; set; }           //删除进度
        public float Price { get; set; }           //删除进度
    }

    public class ResDelActivityProgress
    {
        public int ActivityType { get; set; }           //活动类型
        public int CurNum { get; set; }           //当前进度
        public int result { get; set; }           //删除结果
    }

}
