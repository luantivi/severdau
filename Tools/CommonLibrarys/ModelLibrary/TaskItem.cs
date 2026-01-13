using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLibrary
{
    public class TaskItem
    {
        public int Id { get; private set; }
        public int TaskId { get; private set; }
        public int CompleteNpcId { get; private set; }
        public int DoTaskNpcId { get; private set; }
        public int TargetType { get; private set; }
        public int ProgType { get; private set; }      
        public bool TaskFly { get; private set; }
        public float PosX { get; private set; }
        public float PosY { get; private set; } 
        Dictionary<string, string> Params = new Dictionary<string, string>();

        public TaskItem(Data data)
        {
            Id = data.ID;
            TaskId = data.GetInt("TaskId");
            CompleteNpcId = data.GetInt("CompleteNpcId");
            DoTaskNpcId = data.GetInt("DoTaskNpcId");
            TargetType = data.GetInt("TargetType");
            ProgType = data.GetInt("ProgType");          
            TaskFly = data.GetBoolean("TaskFly");
            PosX = data.GetFloat("PosX");
            PosY = data.GetFloat("PosY");
            LoadParams(data.GetString("ProgPrama"));
        }

        private void LoadParams(string paramString)
        {
            string[] param = paramString.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in param)
            {
                string[] split = item.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                if (split.Length > 1)
                {
                    Params[split[0]] = split[1];
                }
            }
        }

        private string GetParamValue(string key)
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
    }

    public class ZoneNpcItem
    {
        public int Id { get; private set; }
        public float PosX { get; private set; }
        public float PosY { get; private set; }

        public ZoneNpcItem(Data data)
        {
            Id = data.ID;
            PosX = data.GetFloat("PosX");
            PosY = data.GetFloat("PosY");
        }
    }
}
