using CommonUtility;
using DataProperty;
using EnumerateUtility.Activity;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace ServerModels
{
    public class ActivityInfo
    {
        public int Id { get; set; }
        public ActivityAction Type { get; set; }
        public int Num { get; set; }

        public DateTime StartDate = DateTime.MinValue;
        public DateTime EndDate = DateTime.MaxValue;

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public int IsDailyRefresh { get; set; }
        public string Reward { get; set; }

        Dictionary<string, string> Params = new Dictionary<string, string>();

        public bool IsEveryDate { get; set; }
        public bool IsEveryTime { get; set; }

        public int RelatedId { get; set; }
        public ActivityInfo(Data data, DateTime openServer)
        {
            Id = data.ID;
            Type = (ActivityAction)data.GetInt("Type");
            Num = data.GetInt("Num");
            IsDailyRefresh = data.GetInt("IsDailyRefresh");

            int openEnd = data.GetInt("OpenEnd");
            if (openEnd > 0)
            {
                //说明是开服活动
                EndDate = openServer.Date.AddDays(openEnd);

                int openStart = data.GetInt("OpenStart");
                StartDate = openServer.Date.AddDays(openStart);
            }
            else
            {
                //不是开服活动
                string start = data.GetString("StartDate");
                if (!string.IsNullOrEmpty(start))
                {
                    StartDate = DateTime.Parse(start);
                }

                string end = data.GetString("EndDate");
                if (!string.IsNullOrEmpty(end))
                {
                    EndDate = DateTime.Parse(end);
                }
                else
                {
                    IsEveryDate = true;
                }
            }

            string startTIme = data.GetString("StartTime");
            if (!string.IsNullOrEmpty(startTIme))
            {
                StartTime = TimeSpan.Parse(startTIme);
            }
            else
            {
                StartTime = TimeSpan.Parse("00:00:00");
            }
            string endTime = data.GetString("EndTime");
            if (!string.IsNullOrEmpty(endTime))
            {
                EndTime = TimeSpan.Parse(endTime);
            }
            else
            {
                EndTime = TimeSpan.Parse("23:59:59");
                IsEveryTime = true;
            }


            LoadParams(data.GetString("Param"));
            Reward = data.GetString("Reward");
            RelatedId = data.GetInt("RelatedId");
        }

        public void LoadParams(string paramString)
        {
            string [] param = paramString.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in param)
            {
                string[] split = item.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                if (split.Length > 1)
                {
                    Params[split[0]] = split[1];
                }
            }
        }

        public string GetParamValue(string key)
        {
            string value;
            Params.TryGetValue(key, out value);
            return value;
        }

        public int GetParamIntValue(string key)
        {
            string valueString = GetParamValue(key);
            int value;
            int.TryParse(valueString, out value);
            return value;
        }

        public int GetParamContainsIntValue(string key)
        {
            string valueString = Params[key];
            int value;
            int.TryParse(valueString, out value);
            return value;
        }

        public string GetParamContainsStringValue(string key)
        {
            return Params[key];
        }

        public bool CheckParamKey(string key)
        {
            return Params.ContainsKey(key);
        }
    }


    public class SpecialActivityInfo
    {
        public int Id { get; set; }
        public SpecialAction SpecialType { get; set; }

        public DateTime OpenStart = DateTime.MinValue;
        public DateTime OpenEnd = DateTime.MaxValue;

        public SpecialActivityParam Params = new SpecialActivityParam();

        public int EmailId { get; set; }
        public int Num { get; set; }
        public SpecialActivityInfo(Data data)
        {
            Id = data.ID;
            SpecialType = (SpecialAction)data.GetInt("SpecialType");

            //不是开服活动
            string start = data.GetString("OpenStart");
            if (!string.IsNullOrEmpty(start))
            {
                OpenStart = DateTime.Parse(start);
            }

            string end = data.GetString("OpenEnd");
            if (!string.IsNullOrEmpty(end))
            {
                OpenEnd = DateTime.Parse(end);
            }

            EmailId = data.GetInt("EmailId");
            Num = data.GetInt("Num");
        }

        public bool CheckTime(DateTime now)
        {
            if (OpenStart <= now && now <= OpenEnd)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public class RunawayActivityInfo
    {
        public int Id { get; set; }

        public int Type { get; set; }
        public RunawayAction RunawayType { get; set; }

        public int Day { get; set; }

        public SpecialActivityParam Params = new SpecialActivityParam();

        public string Reward { get; set; }
        public RunawayActivityInfo(Data data)
        {
            Id = data.ID;
            Type = data.GetInt("Type");
            RunawayType = (RunawayAction)data.GetInt("ActivityType");

      
            Day = data.GetInt("Day");
            Reward = data.GetString("Reward");
        }

    }

    [DataContract]
    public class SpecialActivityParam
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int day { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public float money { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public int num { get; set; }

        [DataMember(Order = 3, IsRequired = true)]
        public int diamond { get; set; }
    }

    [DataContract]
    public class RechargeRebateParam
    {
        [DataMember(Order = 0, IsRequired = true)]
        public string diamond { get; set; }
    }

    public class WebPayRebateInfo
    {
        public int Id { get; private set; }
        public int PayMode { get; private set; }
        public string Rewards { get; private set; }
        public string[] ConditionParamArr { get; private set; }
        public bool GetRewardAfterEnd { get; private set; }

        public List<int> ConditionTypes { get; private set; }
        public List<SpecialActivityParam> ConditionParams = new List<SpecialActivityParam>();
        public RechargeRebateParam RebateParams = new RechargeRebateParam();

        public WebPayRebateInfo(Data data)
        {
            Id = data.ID;
            PayMode = data.GetInt("PayMode");
            Rewards = data.GetString("Rewards");
            ConditionTypes = data.GetString("ConditionType").ToList('|');
            ConditionParamArr = StringSplit.GetArray("|", data.GetString("ConditionParam"));
            GetRewardAfterEnd = data.GetBoolean("GetRewardAfterEnd");
        }
    }
   
}
