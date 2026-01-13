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
    public class CommonShopItemModel
    {
        public int Id { get; private set; }

        public DateTime StartDate = DateTime.MinValue;
        public DateTime EndDate = DateTime.MaxValue;
              
        public int IsDailyRefresh { get; private set; }
        public int ShopId { get; private set; }
        public int BuyLimit { get; private set; }
        public int MaxCount { get; private set; }
        
        private string[] currentPrice = new string[] { };
        public string[] CurrentPrice
        {
            get { return currentPrice; }
            set { currentPrice = value; }
        }
        public string Reward { get; private set; }
        public int GroupType { get; private set; }
        public int Weight { get; private set; }
        public int MinBattlePower { get; private set; }
        public int MaxBattlePower { get; private set; }
        public int MinQuality { get; private set; }
        public int MaxQuality { get; private set; }
        public int TaskId { get; private set; }
        public List<int> SpecialIds { get; private set; }
        public List<int> HeroIds { get; private set; }
        public int RewardType { get; private set; }
        public int AccumulateDiamond { get; private set; }

        public TimingGiftType TimingGiftType { get; private set; }

        public CommonShopItemModel(Data data)
        {
            Id = data.ID;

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

            IsDailyRefresh = data.GetInt("IsDailyRefresh");
            ShopId = data.GetInt("ShopType");
            BuyLimit = data.GetInt("BuyLimit");
            MaxCount = data.GetInt("MaxCount"); 
                     
            string priceStr = data.GetString("CurrentPrice");
            CurrentPrice = StringSplit.GetArray(":", priceStr);

            Reward = data.GetString("Reward");
            GroupType = data.GetInt("GroupType");
            Weight = data.GetInt("Weight");
            MinBattlePower = data.GetInt("MinBattlePower");
            MaxBattlePower = data.GetInt("MaxBattlePower");
            MinQuality = data.GetInt("MinQuality");
            MaxQuality = data.GetInt("MaxQuality");
            TaskId = data.GetInt("TaskId");
            TimingGiftType = (TimingGiftType)data.GetInt("TimingGiftType");
            AccumulateDiamond = data.GetInt("AccumulateDiamond");

            string[] specialIdStr = data.GetString("SpecialId").Split('|');
            SpecialIds = new List<int>();
            foreach (var specialId in specialIdStr)
            {
                int id;
                if (int.TryParse(specialId, out id))
                {
                    SpecialIds.Add(id);
                }
            }


            string[] heroIdStr = data.GetString("HeroId").Split('|');
            HeroIds = new List<int>();
            foreach (var heroId in heroIdStr)
            {
                int id;
                if (int.TryParse(heroId, out id))
                {
                    HeroIds.Add(id);
                }
            }
            
            if (!string.IsNullOrEmpty(Reward))
            {
                string[] rewardStr = Reward.Split(':');
                if (rewardStr.Length >= 3)
                {
                    RewardType = rewardStr[1].ToInt();
                }
            }
        }
    }
}
