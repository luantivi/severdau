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
    public class DrawTimeModel
    {
        public int Id { get; set; }
        public int Type { get; set; }

        public DateTime Begin { get; set; }
        public DateTime End { get; set; }

        public DateTime DiscountBegin { get; set; }
        public DateTime DiscountEnd { get; set; }

        public DateTime OpenServerBegin { get; set; }
        public DateTime OpenServerEnd { get; set; }

        public DateTime OpenServerDiscountBegin { get; set; }
        public DateTime OpenServerDiscountEnd { get; set; }

        public DateTime BeginWeekTime { get; set; }
        public DateTime EndWeekTime { get; set; }

        public DrawTimeModel(Data data, DateTime openServer)
        {
            Id = data.ID;
            Type = data.GetInt("Type");

            string beginString = data.GetString("BeginTime");
            if (!string.IsNullOrEmpty(beginString))
            {
                Begin = DateTime.Parse(beginString);
            }
            string endString = data.GetString("EndTime");
            if (!string.IsNullOrEmpty(endString))
            {
                End = DateTime.Parse(endString);
            }

            string discountBeginString = data.GetString("DiscountBegin");
            if (!string.IsNullOrEmpty(discountBeginString))
            {
                DiscountBegin = DateTime.Parse(discountBeginString);
            }
            string discountEndString = data.GetString("DiscountEnd");
            if (!string.IsNullOrEmpty(discountEndString))
            {
                DiscountEnd = DateTime.Parse(discountEndString);
            }

            string openServerBeginTimeString = data.GetString("OpenServerBeginTime");
            if (!string.IsNullOrEmpty(openServerBeginTimeString))
            {
                OpenServerBegin = openServer.Date.AddDays(int.Parse(openServerBeginTimeString));
            }
            string openServerEndTimeString = data.GetString("OpenServerEndTime");
            if (!string.IsNullOrEmpty(openServerEndTimeString))
            {
                OpenServerEnd = openServer.Date.AddDays(int.Parse(openServerEndTimeString));
            }

            string openServerDiscountBeginString = data.GetString("OpenServerDiscountBegin");
            if (!string.IsNullOrEmpty(openServerDiscountBeginString))
            {
                OpenServerDiscountBegin = openServer.Date.AddDays(int.Parse(openServerDiscountBeginString));
            }
            string openServerDiscountEndString = data.GetString("OpenServerDiscountEnd");
            if (!string.IsNullOrEmpty(openServerDiscountEndString))
            {
                OpenServerDiscountEnd = openServer.Date.AddDays(int.Parse(openServerDiscountEndString));
            }

            BeginWeekTime = GetWeekTime(data.GetString("BeginWeekTime"), openServer.Date);
            //需要屏蔽的老服活动的真实开启时间
            if (BeginWeekTime != DateTime.MinValue && Begin != DateTime.MinValue && BeginWeekTime < Begin)
            {
                BeginWeekTime = Begin;
            }
            EndWeekTime = GetWeekTime(data.GetString("EndWeekTime"), openServer.Date);
        }


        public bool CheckOpen(DateTime time, bool ignoreNewServerActivity)
        {
            //有日期，先判断开服日期是否有
            if (OpenServerBegin != DateTime.MinValue && OpenServerEnd != DateTime.MinValue)
            {
                //有日期，判断开始时间
                if (OpenServerBegin <= time && time <= OpenServerEnd)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (BeginWeekTime != DateTime.MinValue && !ignoreNewServerActivity)//按周开放
            {
                //新服活动
                if (EndWeekTime != DateTime.MinValue)
                {
                    if (time >= BeginWeekTime && time <= EndWeekTime)
                    {
                        return true;
                    }
                    return false;
                }
                else
                {
                    //需屏蔽老服活动
                    if (time >= BeginWeekTime && time <= End)
                    {
                        return true;
                    }
                    return false;
                }
            }
            else
            {
                if (Begin == DateTime.MinValue || End == DateTime.MinValue)
                {
                    //没有说明是永久
                    return true;
                }
                else
                {
                    //没有说明是没有特殊
                    if (Begin <= time && time <= End)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }

        public bool CheckDiscount(DateTime time)
        {
            if (DiscountBegin == DateTime.MinValue || DiscountEnd == DateTime.MinValue)
            {
                //没有说明是永久
                return true;
            }
            else
            {
                //有日期，先判断开服日期是否有
                if (OpenServerDiscountBegin == DateTime.MinValue || OpenServerDiscountEnd == DateTime.MinValue)
                {
                    //没有说明是没有特殊
                    if (DiscountBegin <= time && time <= DiscountEnd)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    //有日期，判断开始时间
                    if (OpenServerDiscountBegin <= time && time <= OpenServerDiscountEnd)
                    {
                        return true;
                    }
                    else
                    {
                        if (DiscountBegin <= time && time <= DiscountEnd)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
        }

        private DateTime GetWeekTime(string weekTimeStr, DateTime openServerDate)
        {
            DateTime weekTime = DateTime.MinValue;

            int openServerWeekDay = (int)openServerDate.DayOfWeek;
            if (openServerWeekDay == 0)
            {
                openServerWeekDay = 7;
            }

            if (!string.IsNullOrEmpty(weekTimeStr))
            {
                string[] weekArr = StringSplit.GetArray("|", weekTimeStr);
                if (weekArr.Length == 3)
                {
                    int week = int.Parse(weekArr[0]);
                    int weekDay = int.Parse(weekArr[1]);
                    string[] timeArr = StringSplit.GetArray(":", weekArr[2]);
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
