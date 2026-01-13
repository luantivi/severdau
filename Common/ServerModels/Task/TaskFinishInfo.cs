using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class TaskFinishInfo
    {
        public int Period { get; set; }
        public int DailyNum { get; set; }
        public int WeeklyNum { get; set; }
        public List<int> DailyRewarded { get; set; }
        public List<int> WeeklyRewarded { get; set; }

        public TaskFinishInfo()
        {
            DailyRewarded = new List<int>();
            WeeklyRewarded = new List<int>();
        }
    }
}
