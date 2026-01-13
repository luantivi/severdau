using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum WelfareConditionType
    {
        Task = 1,
        Level = 2,
        Recharge = 3,
    }

    public enum WelfareType
    {
        Email = 101,
        Quest = 102,
    }

    public enum WelfareTriggerState
    {
        Default = 0,
        Start = 1,
        End = 2,
        Timeout = 3,
        Miss = 4,
    }

    public enum WelfareSendType
    {
        Daily = 1,
        Week = 2,
        Month = 3,
    }
}
