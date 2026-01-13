using CommonUtility;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class RedisPlayerInfo
    {
        public DateTime UpdateTime { get; set; }

        public Dictionary<HFPlayerInfo, object> DataList = new Dictionary<HFPlayerInfo, object>();

        public RedisPlayerInfo(Dictionary<HFPlayerInfo, object> dataList)
        {
            this.DataList = dataList;
        }

        public object GetValue(HFPlayerInfo type)
        {
            object data;
            DataList.TryGetValue(type, out data);
            return data;
        }

        public int GetIntValue(HFPlayerInfo type)
        {
            string data = GetStringValue(type);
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

        public long GetlongValue(HFPlayerInfo type)
        {
            string data = GetStringValue(type);
            if (!string.IsNullOrEmpty(data))
            {
                long i;
                if (long.TryParse(data, out i))
                {
                    return i;
                }
            }
            return 0;
        }

        public string GetStringValue(HFPlayerInfo type)
        {
            object data = GetValue(type);
            if (data != null)
            {
                return data.ToString();
            }
            else
            {
                return string.Empty;
            }
        }

        public bool GetBoolValue(HFPlayerInfo type)
        {
            string data = GetStringValue(type);
            if (!string.IsNullOrEmpty(data))
            {
                bool b;
                if (bool.TryParse(data, out b))
                {
                    return b;
                }
            }
            return false;
        }

        public void SetValue(HFPlayerInfo type, object data)
        {
            DataList[type] = data;
        }

        public bool CheckKey(HFPlayerInfo type)
        {
            return DataList.ContainsKey(type);
        }


        //public List<int> GetIntList(HFPlayerInfo type, string split)
        //{
        //    List<int> list = new List<int>();
        //    string str = GetStringValue(type);
        //    if (!string.IsNullOrEmpty(str))
        //    {
        //        string[] defensive = StringSplit.GetArray(split, str);
        //        foreach (var hero in defensive)
        //        {
        //            list.Add(int.Parse(hero.Split(':')[0]));
        //        }
        //    }
        //    return list;
        //}

        //public List<int> GetIntList4HeroPos()
        //{
        //    List<int> list = new List<int>();
        //    string str = GetStringValue(HFPlayerInfo.ArenaDefensive);
        //    if (!string.IsNullOrEmpty(str))
        //    {
        //        string[] defensive = StringSplit.GetArray("|", str);
        //        foreach (var hero in defensive)
        //        {
        //            list.Add(int.Parse(hero.Split(':')[1]));
        //        }
        //    }
        //    return list;
        //}
    }
}
