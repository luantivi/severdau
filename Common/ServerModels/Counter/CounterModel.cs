using CommonUtility;
using DataProperty;
using EnumerateUtility;
using EnumerateUtility.Timing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CounterModel
    {
        public int Id { get; set; }

        public CounterType Type { get; set; }
        public TimingType Timing;
        public bool DbColumn { get; set; }
        public bool NeedSync { get; set; }
        public int MaxCount { get; set; }


        public Dictionary<string, string> Params = new Dictionary<string, string>();

        public CounterModel(Data data)
        {
            Id = data.ID;
            Type = (CounterType)data.ID;

            Timing = (TimingType)data.GetInt("RefreshType");
            MaxCount = data.GetInt("MaxCount");
            LoadParams(data.GetString("RefreshParam"));

            NeedSync = data.GetInt("NeedSync") == 1 ? true : false;
            DbColumn = data.GetInt("DbColumn") == 1 ? true : false;
        }

        public void LoadParams(string paramString)
        {
            string[] param = paramString.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in param)
            {
                string[] split = item.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                if (split.Length > 1)
                {
                    Params[split[0]] = split[1];
                }
            }
        }

        public string GetParamValue(string key)
        {
            string value;
            Params.TryGetValue(key, out value);
            return value;
        }

        public int GetParamIntValue(string key)
        {
            string valueString = GetParamValue(key);
            int value;
            int.TryParse(valueString, out value);
            return value;
        }

        public List<int> GetParamIntList(string key)
        {
            List<int> list = new List<int>();
            string valueString = GetParamValue(key);
            string[] param = valueString.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in param)
            {
                int value;
                int.TryParse(item, out value);
                if (value > 0)
                {
                    list.Add(value);
                }
            }
            return list;
        }

        public bool CheckParamKey(string key)
        {
            //string value;
            //return Params.TryGetValue(key, out value);
            return Params.ContainsKey(key);
        }
    }
}
