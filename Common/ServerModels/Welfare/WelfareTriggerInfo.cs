using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System.Collections.Generic;

namespace ServerModels
{
    public class WelfareTriggerInfo
    {
        public int Id
        { get; private set; }

        public WelfareConditionType ConditionType
        { get; private set; }

        public int ConditionParam
        { get; private set; }

        public int EndDays
        { get; private set; }

        public WelfareType Type
        { get; private set; }

        public int CheckTime
        { get; private set; }

        public Dictionary<int, string> EmailList = new Dictionary<int, string>();

        public List<string> ChannelLimit = new List<string>();
        public WelfareTriggerInfo(Data data)
        {
            Id = data.ID;

            ConditionType = (WelfareConditionType)(data.GetInt("ConditionType"));
            ConditionParam = data.GetInt("ConditionParam");
            EndDays = data.GetInt("EndDays");
            CheckTime = data.GetInt("CheckTime");
            Type = (WelfareType)(data.GetInt("Type"));
            string emailParam = data.GetString("EmailParam");
            string emails = data.GetString("Emails");
            if (!string.IsNullOrEmpty(emails))
            {
                string[] emailArr = StringSplit.GetArray("|", emails);
                foreach (var item in emailArr)
                {
                    EmailList.Add(int.Parse(item), emailParam);
                }
            }


            string channelLimits = data.GetString("ChannelLimit");
            if (!string.IsNullOrEmpty(channelLimits))
            {
                string[] channelLimitArr = StringSplit.GetArray("|", channelLimits);
                foreach (var item in channelLimitArr)
                {
                    ChannelLimit.Add(item);
                }
            }
        }
    }
}
