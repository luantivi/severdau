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
    public class WelfareStallItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int FirstEmail { get; set; }
        public int FixedEmail { get; set; }
        public WelfareSendType Type { get; set; }
        public int Day { get; set; }
        public TimeSpan Time { get; set; }
    }

    [DataContract]
    public class WelfareStallInfoList
    {
        [DataMember(Order = 0, IsRequired = true)] // id
        public List<WelfareStallInfo> list = new List<WelfareStallInfo>();

    }

    [DataContract]
    public class WelfareStallInfo
    {
        [DataMember(Order = 0, IsRequired = true)] // id
        public int id
        { get; set; }

        [DataMember(Order = 1, IsRequired = true)] // 名字
        public string name
        { get; set; }


        [DataMember(Order = 2, IsRequired = true)] // 首次
        public int firstEmail
        { get; set; }

        [DataMember(Order = 3, IsRequired = true)] // 常规
        public int fixedEmail
        { get; set; }

        [DataMember(Order = 4, IsRequired = true)] // 周期
        public int type
        { get; set; }

        [DataMember(Order = 5, IsRequired = true)] // 时间
        public int day
        { get; set; }

        [DataMember(Order = 6, IsRequired = true)] // 时间
        public string time
        { get; set; }
    }
}
