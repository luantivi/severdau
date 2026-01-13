using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class WelfarePlayerItem
    {
        public int ServerId { get; set; }
        public int Uid { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public int LastTime { get; set; }

    }

    [DataContract]
    public class WelfarePlayerInfoList
    {
        [DataMember(Order = 0, IsRequired = true)] // id
        public List<WelfarePlayerInfo> list = new List<WelfarePlayerInfo>();

    }

    [DataContract]
    public class WelfarePlayerInfo
    {
        [DataMember(Order = 0, IsRequired = true)] // id
        public int id
        { get; set; }

        [DataMember(Order = 1, IsRequired = true)] // 名字
        public string name
        { get; set; }

        [DataMember(Order = 2, IsRequired = true)] // 服务器ID
        public int serverId
        { get; set; }

        [DataMember(Order = 3, IsRequired = true)] // 玩家uid
        public int uid
        { get; set; }

        [DataMember(Order = 7, IsRequired = true)] // 时间
        public string LastTime
        { get; set; }
    }
}
