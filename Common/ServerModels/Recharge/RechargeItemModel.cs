using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class RechargeItemModel
    {
        public int Id { get; private set; }
        public RechargeGiftType GiftType { get; private set; }
        public int SubType { get; private set; }
        public int Day { get; private set; }
        public int BuyLimit { get; private set; }
        public int RechargeId { get; private set; }
        public LimitType LimitType { get; private set; }
        public int AccumulateDiamond { get; private set; }
        public string Reward { get; private set; }
        public string ExtraReward { get; private set; }
        public int DiscountRechargeId { get; private set; }
        public int EmailId { get; private set; }
        public string ProductId { get; private set; }
        public bool IsSdkGift { get; set; }
        public List<TimingGiftType> TimingGiftTypes { get; private set; }

        public RechargeItemModel(Data data)
        {
            Id = data.ID;
            GiftType = (RechargeGiftType)data.GetInt("GiftType");
            SubType = data.GetInt("SubType");
            Day = data.GetInt("Day");
            BuyLimit = data.GetInt("BuyLimit");
            RechargeId = data.GetInt("RechargeId");
            LimitType = (LimitType)data.GetInt("LimitId");
            AccumulateDiamond = data.GetInt("AccumulateDiamond");
            Reward = data.GetString("Reward");
            ExtraReward = data.GetString("ExtraReward");
            DiscountRechargeId = data.GetInt("DiscountRechargeId");
            EmailId = data.GetInt("EmailId");
            ProductId = data.GetString("ProductId");
            TimingGiftTypes = new List<TimingGiftType>();
            string giftTypeStr = data.GetString("TimingGiftType");
            if (!string.IsNullOrEmpty(giftTypeStr))
            {
                TimingGiftTypes = giftTypeStr.Split('|').ToList().ConvertAll(x => (TimingGiftType)int.Parse(x));
            }
        }
    }
}
