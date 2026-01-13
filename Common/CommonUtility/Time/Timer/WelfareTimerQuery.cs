using EnumerateUtility.Timing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    public class WelfareTimerQuery : TaskTimerQuery
    {
        public Dictionary<DateTime, List<int>> TaskDic = new Dictionary<DateTime, List<int>>();

        public WelfareTimerQuery(double interval, Dictionary<DateTime, List<int>> taskDic)
        {
            SetInterval(interval);
            TaskDic = taskDic;
        }
    }
}
