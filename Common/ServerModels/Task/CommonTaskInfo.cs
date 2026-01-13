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
    public class CommonTaskInfo
    {
        public int Id { get; set; }
        public int TaskType { get; set; }
        public int CurNum { get; set; }
        public int ParamNum { get; set; }
        public bool Rewarded { get; set; }
        public int TimeType { get; set; }

        public void LoadXmlData(CommonTaskModel taskModel)
        {
            ParamNum = taskModel.ParamNum;
            TimeType = taskModel.TimeType;
        }

    }

    public class CommonTaskModel
    {
        public int Id { get; private set; }

        public List<int> PeriodList = new List<int>();
        public int TaskType { get; private set; }
        public string TaskParam { get; private set; }

        public int ParamNum { get; private set; }

        public Dictionary<string, HashSet<int>> ParamChecksList = new Dictionary<string, HashSet<int>>();

        public int TimeType { get; private set; }

        public string Reward { get; private set; }

        public CommonTaskModel(Data data)
        {
            Id = data.ID;
            PeriodList = data.GetString("Period").ToList('|');
            TaskType = data.GetInt("TaskType");
            TaskParam = data.GetString("TaskParam");
            string[] param = TaskParam.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
            ParamNum = param[0].Split(':')[1].ToInt();
            if (param.Length > 1)
            {
                for (int i = 1; i < param.Length; i++)
                {
                    string[] pair = param[i].Split(':');
                    string[] nums = pair[1].Split('|');
                    HashSet<int> list = new HashSet<int>();
                    foreach (var item in nums)
                    {
                        list.Add(item.ToInt());
                    }
                    ParamChecksList.Add(pair[0], list);
                }
            }
            TimeType = data.GetInt("TimeType");
            Reward = data.GetString("Reward");
        }
    }
}
