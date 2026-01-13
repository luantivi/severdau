using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace ServerModels
{
    [DataContract]
    public class CharacterSimpleInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int uid { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public string name { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public int level { get; set; }
    }

    [DataContract]
    public class CharacterList
    {
        [DataMember(Order = 0, IsRequired = true)]
        public List<CharacterSimpleInfo> list
        { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public int result
        { get; set; }
    }

    [DataContract]
    public class CharacterInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int uid
        { get; set; }
        [DataMember(Order = 1, IsRequired = true)]
        public string name
        { get; set; }
        [DataMember(Order = 2, IsRequired = true)]
        public int level
        { get; set; }
        [DataMember(Order = 3, IsRequired = true)]
        public int prestige
        { get; set; }
        [DataMember(Order = 4, IsRequired = true)]
        public int vip
        { get; set; }
        [DataMember(Order = 5, IsRequired = true)]
        public int sex
        { get; set; }
        [DataMember(Order = 6, IsRequired = true)]
        public int power
        { get; set; }
        [DataMember(Order = 7, IsRequired = true)]
        public string timeCreated
        { get; set; }
        [DataMember(Order = 8, IsRequired = true)]
        public int camp
        { get; set; }
        [DataMember(Order = 9, IsRequired = true)]
        public string job
        { get; set; }
        [DataMember(Order = 10, IsRequired = true)]
        public int gold
        { get; set; }
        [DataMember(Order = 11, IsRequired = true)]
        public int comsumeDiamond
        { get; set; }
        [DataMember(Order = 12, IsRequired = true)]
        public int diamond
        { get; set; }
        [DataMember(Order = 13, IsRequired = true)]
        public string family
        { get; set; }
        [DataMember(Order = 14, IsRequired = true)]
        public string lastLoginTime
        { get; set; }
        [DataMember(Order = 15, IsRequired = true)]
        public int result
        { get; set; }

    }

    [DataContract]
    public class BagItem
    {
        [DataMember(Order = 0, IsRequired = true)]
        public UInt64 uid { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public int type { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public int num { get; set; }
    }

    [DataContract]
    public class BagItemList
    {
        [DataMember(Order = 0, IsRequired = true)]
        public List<BagItem> list
        { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public int result
        { get; set; }
    }

    [DataContract]
    public class JsonLength
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int length
        { get; set; }
    }

    [DataContract]
    public class OrderState
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int result
        { get; set; }
        [DataMember(Order = 1, IsRequired = true)]
        public int uid
        { get; set; }
        [DataMember(Order = 2, IsRequired = true)]
        public string orderId
        { get; set; }
        [DataMember(Order = 3, IsRequired = true)]
        public int money
        { get; set; }
        [DataMember(Order = 4, IsRequired = true)]
        public string time
        { get; set; }
        [DataMember(Order = 5, IsRequired = true)]
        public int state
        { get; set; }
        [DataMember(Order = 6, IsRequired = true)]
        public int productId
        { get; set; }
    }

    [DataContract]
    public class AccountId
    {
        [DataMember(Order = 1, IsRequired = true)]
        public string accountName
        { get; set; }

        [DataMember(Order = 0, IsRequired = true)]
        public int result { get; set; }
    }

    [DataContract]
    public class ResponseResult
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int result
        { get; set; }
    }

    [DataContract]
    public class SendItemFailed
    {
        [DataMember(Order = 0, IsRequired = true)]
        public string item { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public int result
        { get; set; }
    }

    [DataContract]
    public class ResponseHKResult
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int ret
        { get; set; }
        [DataMember(Order = 1, IsRequired = true)]
        public string msg
        { get; set; }
        [DataMember(Order = 2, IsRequired = true)]
        public int resIndex
        { get; set; }
    }

    [DataContract]
    public class HKSingleUserInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int roleId { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public int force { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public int level { get; set; }

        [DataMember(Order = 3, IsRequired = true)]
        public int gold { get; set; }

        [DataMember(Order = 4, IsRequired = true)]
        public int diamond { get; set; }

        [DataMember(Order = 5, IsRequired = true)]
        public string nick { get; set; }
    }

    [DataContract]
    public class HKUserInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public List<HKSingleUserInfo> data
        { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public int ret
        { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public string msg
        { get; set; }

        [DataMember(Order = 3, IsRequired = true)]
        public int resIndex
        { get; set; }
    }

    [DataContract]
    public class ItemProduceList
    {
        [DataMember(Order = 0, IsRequired = true)]
        public List<ProduceConsumItemInfo> list
        { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public int result
        { get; set; }
    }

    [DataContract]
    public class ItemConsumeList
    {
        [DataMember(Order = 0, IsRequired = true)]
        public List<ProduceConsumItemInfo> list
        { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public int count
        { get; set; }
        
        [DataMember(Order = 2, IsRequired = true)]
        public int page
        { get; set; }
        
        [DataMember(Order = 3, IsRequired = true)]
        public int result
        { get; set; }
    }

    [DataContract]
    public class ProduceConsumItemInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int uid { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public string time { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public int level { get; set; }

        [DataMember(Order = 3, IsRequired = true)]
        public string way { get; set; }
        [DataMember(Order = 4, IsRequired = true)]
        public string channel { get; set; }

        [DataMember(Order = 5, IsRequired = true)]
        public string type { get; set; }

        [DataMember(Order = 6, IsRequired = true)]
        public int currNum { get; set; }

        [DataMember(Order = 7, IsRequired = true)]
        public int changeNum { get; set; }

        [DataMember(Order = 8, IsRequired = true)]
        public string modelId { get; set; }

        [DataMember(Order = 9, IsRequired = true)]
        public string extraParam { get; set; }
    }

    [DataContract]
    public class LoginLogoutList
    {
        [DataMember(Order = 0, IsRequired = true)]
        public List<LoginLogoutInfo> list
        { get; set; }
        
        [DataMember(Order = 1, IsRequired = true)]
        public int page
        { get; set; }
        
        [DataMember(Order = 2, IsRequired = true)]
        public int count
        { get; set; }
        
        [DataMember(Order = 3, IsRequired = true)]
        public int result
        { get; set; }
    }

    [DataContract]
    public class LoginLogoutInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int uid;
        [DataMember(Order = 1, IsRequired = true)]
        public string accountId;
        [DataMember(Order = 2, IsRequired = true)]
        public string name;
        [DataMember(Order = 3, IsRequired = true)]
        public string serverId;
        [DataMember(Order = 4, IsRequired = true)]
        public int level;
        [DataMember(Order = 5, IsRequired = true)]
        public string channel;
        [DataMember(Order = 6, IsRequired = true)]
        public string time;
        [DataMember(Order = 7, IsRequired = true)]
        public bool isLogin;
        [DataMember(Order = 8, IsRequired = true)]
        public string ip;
        [DataMember(Order = 9, IsRequired = true)]
        public int exp;
        [DataMember(Order = 10, IsRequired = true)]
        public int diamond;
        [DataMember(Order = 11, IsRequired = true)]
        public int gold;
    }

    [DataContract]
    public class ServerInfoList
    {
        [DataMember(Order = 0, IsRequired = true)]
        public List<ServerDetailInfo> serverInfos { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public int Page { get; set; }
        
        [DataMember(Order = 2, IsRequired = true)]
        public int ServerCount { get; set; }

        [DataMember(Order = 3, IsRequired = true)]
        public int result { get; set; }
    }

    [DataContract]
    public class ServerDetailInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int serverId { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public int registCount { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public bool isRecommend { get; set; }

        [DataMember(Order = 3, IsRequired = true)]
        public bool isMainTaining { get; set; }
        [DataMember(Order = 4, IsRequired = true)]
        public bool isOpening { get; set; }
    }
}
