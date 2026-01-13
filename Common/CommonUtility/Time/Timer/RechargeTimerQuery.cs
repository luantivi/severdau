using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    public class RechargeTimerQuery : TaskTimerQuery
    {
        public Dictionary<DateTime, List<RechargeGiftTimeType>> TaskDic = new Dictionary<DateTime, List<RechargeGiftTimeType>>();

        public RechargeTimerQuery(double interval, Dictionary<DateTime, List<RechargeGiftTimeType>> taskDic)
        {
            SetInterval(interval);
            TaskDic = taskDic;
        }
    }
}
