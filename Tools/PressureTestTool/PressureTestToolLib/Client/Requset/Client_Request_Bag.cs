using Message.Client.Protocol.CGate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    public partial class Client
    {
        public void Request_UseItem(int itemId)
        {
            Dictionary<ulong, Item> dic;
            itemList.TryGetValue(itemId, out dic);
            if (dic == null)
            {
                return;
            }
            Item item = dic.Values.FirstOrDefault();
            if (item == null)
            {
                return;
            }
            MSG_CG_ITEM_USE msg = new MSG_CG_ITEM_USE();
            msg.UidHigh = item.UidHigh;
            msg.UidLow = item.UidLow;
            msg.Num = 1;
            Net.Send(msg);
        }
    }
}
