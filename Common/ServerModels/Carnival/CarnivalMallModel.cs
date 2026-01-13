using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CarnivalMallModel
    {
        public int Id { get; private set; }
        public int Type { get; private set; }
        public int Stage { get; private set; }
        public string Rewards { get; private set; }

        private string[] price = new string[] { };
        public string[] Price
        {
            get { return price; }
            set { price = value; }
        }

        public CarnivalMallModel(Data data)
        {
            Id = data.ID;
            Type = data.GetInt("Type");
            Stage = data.GetInt("Stage");        
            Rewards = data.GetString("Reward");
            string priceStr = data.GetString("Price");
            Price = StringSplit.GetArray(":", priceStr);
        }
    }
}
