using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class TaskInfo
    {
        public int Id { get; set; }
        public int MainType { get; set; }
        public int ParamType { get; set; }
        public int CompleteNpcId { get; set; }
        public string DetailReward { get; set; }
        public int TaskChain { get; set; }
        public int CurStep { get; set; }
        public int TotalStep { get; set; }

        public List<int> BranchTasks = new List<int>();

        public bool HasBranchTsk { get; set; }

        Dictionary<string, string> Params = new Dictionary<string, string>();


        public void LoadParams(string paramString)
        {
            string [] param = paramString.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in param)
            {
                string[] split = item.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                if (split.Length > 1)
                {
                    Params[split[0]] = split[1];
                }
            }
        }

        public void LoadBranchTasks(string taskString)
        {
            string[] param = taskString.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in param)
            {
                int taskId = int.Parse(item);
                if (taskId > 0)
                {
                    BranchTasks.Add(taskId);
                    HasBranchTsk = true;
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

        public bool CheckParamKey(string key)
        {
            //string value;
            //return Params.TryGetValue(key, out value);
            return Params.ContainsKey(key);
        }

        //public int RoleLevel { get; set; }

        //public string TargetName { get; set; }
        //public int Number { get; set; }
        //public int CurrentNumber { get; set; }

        //public int CardId { get; set; }
        //public int Probability { get; set; }

        //public int ActivityValue { get; set; }
        //public int RoleLv { get; set; }

    }
}
