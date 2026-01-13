using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class GiftCodeInfo
    {
        public int Id { get; private set; }
        public int Mode { get; private set; }
        public int IsUniversal { get; private set; }
        public string CodeTop4 { get; private set; }
        public string Type { get; private set; }
        public string SubType { get; private set; }
        public string BeginTime { get; private set; }
        public string EndTime { get; private set; }
        public string Rewards { get; private set; }
        public int EmailId { get; private set; }

        private string[] channels = new string[] { };
        public string[] Channels
        {
            get { return channels; }
            set { channels = value; }
        }

        public GiftCodeInfo(Data data)
        {
            Id = data.ID;
            CodeTop4 = data.GetString("CodeTop4");
            Mode = data.GetInt("Mode");
            Type = data.GetString("Type");
            SubType = data.GetString("SubType");
            IsUniversal = data.GetInt("IsUniversal");
            BeginTime = data.GetString("BeginTime");
            EndTime = data.GetString("EndTime");
            Rewards = data.GetString("Rewards");
            EmailId = data.GetInt("EmailId");
            string channelStr = data.GetString("Channel");
            channels = StringSplit.GetArray("|", channelStr);
        }
    }
}
