using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class RankConfigInfo
    {
        public int Id;
        public RankType Type;
        public DayOfWeek BeginWeekDay;
        public int BeginHour;
        public int BeginMinute;
        public int BeginSecond;
        public DayOfWeek EndWeekDay;
        public int EndHour;
        public int EndMinute;
        public int EndSecond;
        public TimeSpan RankUpdateTimeSpan;
        public TimeSpan InfoUpdateTimeSpan;
        public bool SyncUpdate;
        public int ShowCount;
        public int CountPerPage;

        public RankConfigInfo(Data data)
        {
            Id = data.ID;
            Type = (RankType)data.GetInt("RankType");

            string[] beginTemp = StringSplit.GetArray(":", data.GetString("BeginTime"));
            BeginWeekDay = (DayOfWeek)int.Parse(beginTemp[0]);
            BeginHour = int.Parse(beginTemp[1]);
            BeginMinute = int.Parse(beginTemp[2]);
            BeginSecond = int.Parse(beginTemp[3]);

            string[] endTemp = StringSplit.GetArray(":", data.GetString("EndTime"));
            EndWeekDay = (DayOfWeek)int.Parse(endTemp[0]);
            EndHour = int.Parse(endTemp[1]);
            EndMinute = int.Parse(endTemp[2]);
            EndSecond = int.Parse(endTemp[3]);

            string[] rankSpan = StringSplit.GetArray(":", data.GetString("RankUpdateTimeSpan"));
            RankUpdateTimeSpan = new TimeSpan(int.Parse(rankSpan[0]), int.Parse(rankSpan[1]), int.Parse(rankSpan[2]));

            string[] infoSpan = StringSplit.GetArray(":", data.GetString("InfoUpdateTimeSpan"));
            InfoUpdateTimeSpan = new TimeSpan(int.Parse(rankSpan[0]), int.Parse(rankSpan[1]), int.Parse(rankSpan[2]));

            SyncUpdate = data.GetBoolean("SyncUpdate");
            ShowCount = data.GetInt("ShowCount");
            CountPerPage = data.GetInt("CountPerPage");
        }
    }
}
