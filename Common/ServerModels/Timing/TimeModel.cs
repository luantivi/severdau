using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class MonthTimeSpan
    {
        public int Day;
        public TimeSpan TSpan;
        public MonthTimeSpan(int day, TimeSpan sp)
        {
            Day = day;
            TSpan = sp;
        }
    }

    public class WeekTimeSpan
    {
        public int WDay;
        public DayOfWeek Week;
        public TimeSpan TSpan;
        public int AddWeek;
        public WeekTimeSpan(int week, TimeSpan sp)
        {
            Week = (DayOfWeek)week;
            TSpan = sp;
            if (week == 0)
            {
                WDay = 7;
            }
            else
            {
                WDay = week;
            }
        }
    }
}
