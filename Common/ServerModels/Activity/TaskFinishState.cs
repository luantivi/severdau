using System;
using System.Collections.Generic;

namespace ServerModels
{
    public class TaskFinishState
    {
       public int DailyNum { get; set; }
       public int WeeklyNum { get; set; }
       public int Period { get; set; }
        public DateTime DailyRefreshTime { get; set; }
        public DateTime WeeklyRefreshTime { get; set; }
        public List<int> DailyRewarded { get; set; }
        public List<int> WeeklyRewarded { get; set; }

        public TaskFinishState()
        {
            DailyRewarded = new List<int>();
            WeeklyRewarded = new List<int>();
        }
    }
}
