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
    public class GiftItemModel
    {
        public int Id { get; private set; }
        public int Type { get; private set; }
        public int TriggerType { get; private set; }
        public int TrggerParam { get; private set; }
        public int Duration { get; private set; }
        public string Rewards { get; private set; }
       
        private string[] price = new string[] { };
        public string[] Price
        {
            get { return price; }
            set { price = value; }
        }

        public GiftItemModel(Data data)
        {
            Id = data.ID;
            Type = data.GetInt("Type");
            Duration = data.GetInt("Duration");
            TriggerType = data.GetInt("TriggerType");
            TrggerParam = data.GetInt("TriggerParam");
            Rewards = data.GetString("Reward");         
            string priceStr = data.GetString("Price");
            Price = StringSplit.GetArray(":", priceStr);
        }
    }
}
