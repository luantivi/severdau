using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System;

namespace ServerModels
{
    public class RechargeGiftModel
    {
        public RechargeGiftType GiftType { get; private set; }
        public int SubType { get; private set; }
        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }
        public DateTime ShowEnd { get; private set; }
        public DateTime GiveReward { get; private set; }
        public int ServerOpenDayStart { get; private set; }
        public int ServerOpenDayEnd { get; private set; }
        public bool ShowShop { get; private set; }         
        public DateTime StartWeekTime { get; private set; }
        public DateTime EndWeekTime { get; private set; }

        public RechargeGiftModel(Data data, DateTime openServerDate)
        {
            GiftType = (RechargeGiftType)data.GetInt("GiftType");
            SubType = data.GetInt("SubType");
            string startTime = data.GetString("ShowStart");
            if (!string.IsNullOrEmpty(startTime))
            {
                StartTime = DateTime.Parse(startTime);
            }
            else
            {
                StartTime = DateTime.MinValue;
            }
            string endTime = data.GetString("ShowEnd");
            if (!string.IsNullOrEmpty(endTime))
            {
                EndTime = DateTime.Parse(endTime);
            }
            else
            {
                EndTime = DateTime.MinValue;
            }
            string giveReward = data.GetString("GiveReward");
            if (!string.IsNullOrEmpty(giveReward))
            {
                GiveReward = DateTime.Parse(giveReward);
            }
            else
            {
                GiveReward = DateTime.MinValue;
            }

            string showEnd = data.GetString("TabShowEnd");
            if (!string.IsNullOrEmpty(showEnd))
            {
                ShowEnd = DateTime.Parse(showEnd);
            }
            else
            {
                ShowEnd = EndTime;
            }
            ServerOpenDayStart = data.GetInt("OpenStart");
            ServerOpenDayEnd = data.GetInt("OpenEnd");
            ShowShop = data.GetBoolean("ShowShop");

            StartWeekTime = GetWeekTime(data.GetString("ShowWeekStart"), openServerDate);
            //需要屏蔽的老服活动的真实开启时间
            if (StartWeekTime != DateTime.MinValue && StartTime != DateTime.MinValue && StartWeekTime < StartTime)
            {
                StartWeekTime = StartTime;
            }
            EndWeekTime = GetWeekTime(data.GetString("ShowWeekEnd"), openServerDate);
        }

        private DateTime GetWeekTime(string showWeekStr, DateTime openServerDate)
        {
            DateTime weekTime = DateTime.MinValue;

            int openServerWeekDay = (int)openServerDate.DayOfWeek;
            if (openServerWeekDay == 0)
            {
                openServerWeekDay = 7;
            }

            string[] weekArr;
            string[] timeArr;
            if (!string.IsNullOrEmpty(showWeekStr))
            {
                weekArr = StringSplit.GetArray("|", showWeekStr);
                if (weekArr.Length == 3)
                {
                    int week = int.Parse(weekArr[0]);
                    int weekDay = int.Parse(weekArr[1]);
                    timeArr = StringSplit.GetArray(":", weekArr[2]);
                    if (timeArr.Length == 3)
                    {
                        int deltaDays = (week - 1) * 7 + weekDay - openServerWeekDay;
                        DateTime date = openServerDate.AddDays(deltaDays);
                        weekTime = new DateTime(date.Year, date.Month, date.Day, int.Parse(timeArr[0]), int.Parse(timeArr[1]), int.Parse(timeArr[2]));
                    }                 
                }
            }        
            return weekTime;
        }
    }
}
