using CommonUtility;
using DataProperty;
using EnumerateUtility.Activity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DriftExploreTaskModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int TaskType { get; private set; }
        public string TaskParam { get; private set; }

        public string Reward { get; private set; }
        public double ParamNum { get; private set; }
        public int ParentId { get; private set; }

        public Dictionary<string, string> ParamChecksList = new Dictionary<string, string>();  
        public DriftExploreTaskModel(Data data, int period)
        {
            Id = data.ID;
            Period = period;
            TaskType = data.GetInt("TaskType");
            TaskParam = data.GetString("TaskParam");
            string[] param = TaskParam.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
            ParamNum = Math.Round(param[0].Split(':')[1].ToFloat(), 2);
            if (param.Length > 1)
            {
                for (int i = 1; i < param.Length; i++)
                {
                    string[] pair = param[i].Split(':');
                    if (pair.Length > 1)
                    {
                        ParamChecksList.Add(pair[0], pair[1]);
                    }
                }
            }
            Reward = data.GetString("Reward");
            ParentId = data.GetInt("ParentId");
        }
        
        
        public string GetParamValue(string key)
        {
            string value;
            ParamChecksList.TryGetValue(key, out value);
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
            if (!string.IsNullOrEmpty(valueString))
            {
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
            }
            return list;
        }
    }
}
