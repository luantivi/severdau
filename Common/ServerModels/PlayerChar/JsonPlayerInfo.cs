using EnumerateUtility;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace ServerModels
{
    [DataContract]
    public class JsonPlayerInfo
    {

        [DataMember(Order = 0, IsRequired = true)]
        public int Uid { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public string Name { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public int MainId { get; set; }

        [DataMember(Order = 3, IsRequired = true)]
        public int HeroId { get; set; }

        [DataMember(Order = 4, IsRequired = true)]
        public int BattlePower { get; set; }

        [DataMember(Order = 5, IsRequired = true)]
        public int GodType { get; set; }
        [DataMember(Order = 6, IsRequired = true)]
        public int Icon { get; set; }

        public JsonPlayerInfo()
        {
        }
        public JsonPlayerInfo(Dictionary<HFPlayerInfo, object> dataList)
        {

            Uid = GetIntValue(dataList, HFPlayerInfo.Uid);
            Name = GetStringValue(dataList, HFPlayerInfo.Name);
            MainId = GetIntValue(dataList, HFPlayerInfo.MainId);
            HeroId = GetIntValue(dataList, HFPlayerInfo.HeroId);
            BattlePower = GetIntValue(dataList, HFPlayerInfo.BattlePower);
            GodType = GetIntValue(dataList, HFPlayerInfo.GodType);
            Icon = GetIntValue(dataList, HFPlayerInfo.Icon);
        }

        public int GetIntValue(Dictionary<HFPlayerInfo, object> dataList, HFPlayerInfo type)
        {
            string data = GetStringValue(dataList, type);
            if (!string.IsNullOrEmpty(data))
            {
                int i;
                if (int.TryParse(data, out i))
                {
                    return i;
                }
            }
            return 0;
        }

        public string GetStringValue(Dictionary<HFPlayerInfo, object> dataList, HFPlayerInfo type)
        {
            object data = GetValue(dataList, type);
            if (data != null)
            {
                return data.ToString();
            }
            else
            {
                return string.Empty;
            }
        }
        public object GetValue(Dictionary<HFPlayerInfo, object> dataList, HFPlayerInfo type)
        {
            object data;
            dataList.TryGetValue(type, out data);
            return data;
        }

    }
}
