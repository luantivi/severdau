using EnumerateUtility.Timing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    public class CounterTimerQuery : TaskTimerQuery
    {
        public Dictionary<DateTime, List<TimingType>> TaskDic = new Dictionary<DateTime, List<TimingType>>();

        public CounterTimerQuery(double interval, Dictionary<DateTime, List<TimingType>> taskDic)
        {
            SetInterval(interval);
            TaskDic = taskDic;
        }
    }
}
