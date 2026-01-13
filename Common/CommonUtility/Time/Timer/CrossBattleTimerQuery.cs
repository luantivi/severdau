using EnumerateUtility.Timing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    public class CrossBattleTimerQuery : TaskTimerQuery
    {
        public CrossBattleTimerQuery(double interval)
        {
            SetInterval(interval);
        }
    }
}
