using System;
using System.Linq;
using System.Text;

namespace ServerModels
{
    public class DriftExploreTaskInfo
    {
        public int Id { get; set; }
        public int TaskType { get; set; }
        public double CurNum { get; set; }
        public double ParamNum { get; set; }
        public bool Rewarded { get; set; }

        public void LoadXmlData(DriftExploreTaskModel taskModel)
        {
            ParamNum = taskModel.ParamNum;
        }
    }
}
