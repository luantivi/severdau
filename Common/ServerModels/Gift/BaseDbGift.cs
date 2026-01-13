using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class BaseDbGiftInfo
    {
        public int GiftType { get; private set; }

        protected Dictionary<ulong, BaseDbGiftItem> limitTimeItemList;
        public Dictionary<ulong, BaseDbGiftItem> LimitTimeItemList => limitTimeItemList;

        protected Dictionary<int, BaseDbGiftItem> itemList;
        public Dictionary<int, BaseDbGiftItem> ItemList => itemList;

        public BaseDbGiftInfo(int giftType)
        {
            GiftType = giftType;
        }

        public virtual void AddItem(BaseDbGiftItem item)
        {         
        }
    }

    public class BaseDbGiftItem
    {
        public ulong Uid { get; set; }     
        public int Id { get; set; }
        public int Type { get; set; }
        public int BuyState { get; set; }     
    }
}
