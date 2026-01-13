using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DbGiftInfo
    {
        private Dictionary<int, DbGiftItem> itemList = new Dictionary<int, DbGiftItem>();
        public Dictionary<int, DbGiftItem> ItemList => itemList;

        private Dictionary<ulong, DbGiftItem> limitTimeItemList = new Dictionary<ulong, DbGiftItem>();
        public Dictionary<ulong, DbGiftItem> LimitTimeItemList => limitTimeItemList;
        public RechargeGiftType GiftType { get; private set; }       

        public DbGiftInfo(RechargeGiftType giftType)
        {
            GiftType = giftType;
        }    

        public void AddItem(DbGiftItem item)
        {
            itemList.Add(item.Id, item);
        }

        public void AddLimitTimeItem(DbGiftItem item)
        {
            limitTimeItemList.Add(item.Uid, item);
        }
    }

    public class DbGiftItem
    {
        public ulong Uid { get; set; }
        public int Id { get; set; }
        public int BuyCount { get; set; }
        public int CurBuyCount { get; set; }
        public int DoubleFlag { get; set; }
        public int Discount { get; set; }
        public string StartTime { get; set; } 
        public int DiamondRatio{ get; set; } 
        public bool IsSdkGift { get; set; }
        public string DataBox { get; set; }
    }

    public class DbGift2Info : BaseDbGiftInfo
    {
        public DbGift2Info(int giftType) : base(giftType)
        {
            limitTimeItemList = new Dictionary<ulong, BaseDbGiftItem>();
        }

        public override void AddItem(BaseDbGiftItem item)
        {
            limitTimeItemList.Add(item.Uid, item);
        }
    }

    public class DbRegularGiftInfo : BaseDbGiftInfo
    {      
        public DbRegularGiftInfo(int giftType) : base(giftType)
        {
            itemList = new Dictionary<int, BaseDbGiftItem>();
        }

        public override void AddItem(BaseDbGiftItem item)
        {
            itemList.Add(item.Id, item);
        }
    }

    public class DbGift2Item : BaseDbGiftItem
    {
        public DateTime CreateTime { get; set; }
    }

    public class DbPettyGiftItem : BaseDbGiftItem
    {
        //public int SubType { get; set; }
        public int CurFlag { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime RefreshTime { get; set; }
    }
}
