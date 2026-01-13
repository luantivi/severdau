using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CommonGiftCode
    {
        public int Id { get; private set; }
        public int Mode { get; private set; }
        //public int IsUniversal { get; private set; }
        public string Code { get; private set; }
        public string Type { get; private set; }
        public string SubType { get; private set; }
        public string BeginTime { get; private set; }
        public string EndTime { get; private set; }
        public string Rewards { get; private set; }
        public int EmailId { get; private set; }
        public int MaxUseCount { get; private set; }

        private string[] channels = new string[] { };
        public string[] Channels
        {
            get { return channels; }
            set { channels = value; }
        }

        public CommonGiftCode(Data data)
        {
            Id = data.ID;
            Code = data.GetString("Code");
            Mode = data.GetInt("Mode");
            Type = data.GetString("Type");
            SubType = data.GetString("SubType");
            //IsUniversal = data.GetInt("IsUniversal");
            BeginTime = data.GetString("BeginTime");
            EndTime = data.GetString("EndTime");
            Rewards = data.GetString("Rewards");
            EmailId = data.GetInt("EmailId");
            MaxUseCount = data.GetInt("MaxUseCount");
            string channelStr = data.GetString("Channel");
            channels = StringSplit.GetArray("|", channelStr);
        }
    }
}
