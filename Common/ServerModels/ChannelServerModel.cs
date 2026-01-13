using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    [DataContract]
    public class GeneralResult
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int resIndex
        { get; set; }
        [DataMember(Order = 1, IsRequired = true)]
        public int errcode
        { get; set; }
        [DataMember(Order = 2, IsRequired = true)]
        public string errmsg
        { get; set; }
    }
    //"errcode": 0, "errmsg": "ok", "data": [ { "service": "70", "service_name": "白羊座-70服", "roles": [ "Lr↘卡尔" ] } ]

    [DataContract]
    public class Service
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int service
        { get; set; }
        [DataMember(Order = 1, IsRequired = true)]
        public string service_name
        { get; set; }
        [DataMember(Order = 2, IsRequired = true)]
        public List<string> roles
        { get; set; }
    }
    
    [DataContract]
    public class ChannelCharacterList
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int resIndex
        { get; set; }
        [DataMember(Order = 1, IsRequired = true)]
        public int errcode
        { get; set; }
        [DataMember(Order = 2, IsRequired = true)]
        public string errmsg
        { get; set; }
        [DataMember(Order = 3, IsRequired = true)]
        public List<Service> data
        { get; set; }
    }
}
