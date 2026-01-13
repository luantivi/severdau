using EnumerateUtility;
using Logger;
using Message.Gate.Protocol.GateC;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    public partial class Client
    {
        Dictionary<int, Dictionary<ulong, Item>> itemList = new Dictionary<int, Dictionary<ulong, Item>>();
        public void OnResponse_BagUpdate(MemoryStream stream)
        {
            MSG_ZGC_BAG_UPDATE msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BAG_UPDATE>(stream);
            if (msg.Items.Count > 0)
            {
                foreach (var item in msg.Items)
                {
                    Item temp = new Item()
                    {
                        UidHigh = item.UidHigh,
                        UidLow = item.UidLow,
                        Id = item.Id,
                        Num = item.PileNum
                    };
                    ulong uid = ((((ulong)item.UidHigh) << 32) | item.UidLow);

                    AddItem(temp, uid);
                }
            }
            if (msg.SoulRings.Count > 0)
            {
                foreach (var item in msg.SoulRings)
                {
                    Item temp = new Item()
                    {
                        UidHigh = item.UidHigh,
                        UidLow = item.UidLow,
                        Id = item.Id,
                        Num = item.PileNum
                    };
                    ulong uid = ((((ulong)item.UidHigh) << 32) | item.UidLow);

                    AddItem(temp, uid);
                }
            }
            if (msg.Equips.Count > 0)
            {
                foreach (var item in msg.Equips)
                {
                    Item temp = new Item()
                    {
                        UidHigh = item.UidHigh,
                        UidLow = item.UidLow,
                        Id = item.Id,
                        Num = item.PileNum
                    };
                    ulong uid = ((((ulong)item.UidHigh) << 32) | item.UidLow);

                    AddItem(temp, uid);
                }
            }
        }

        private void AddItem(Item item, ulong uid)
        {
            Dictionary<ulong, Item> dic;
            if (itemList.TryGetValue(item.Id, out dic))
            {
                if (!dic.ContainsKey(uid))
                {
                    dic.Add(uid, item);
                }
               
            }
            else
            {
                dic = new Dictionary<ulong, Item>();
                dic.Add(uid, item);
                itemList.Add(item.Id, dic);
            }
        }

        public void OnResponse_ItemUse(MemoryStream stream)
        {         
            MSG_ZGC_ITEM_USE msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_USE>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client uid {Player.CharInfo.Uid} name {GetAccountName()} use item {msg.ItemId} failed");
                return;
            }
            if (inTask)
            {
                Request_TaskComplete();
            }
        }

        public void OnResponse_ItemResolve(MemoryStream stream)
        {
            MSG_ZGC_ITEM_RESOLVE msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_RESOLVE>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client uid {Player.CharInfo.Uid} name {GetAccountName()} item resolve failed");
                return;
            }
            resolveCount++;
            if (inTask)
            {
                int num = curTask.GetParamIntValue(TaskParamType.NUM);
                if (resolveCount < num)
                {
                    RequestItemResolve();
                }
                else
                {
                    Request_TaskComplete();
                }
            }
        }
    }

    public class Item
    {
        public uint UidHigh { get; set; }
        public uint UidLow { get; set; }
        public int Id { get; set; }
        public int Num { get; set; }
    }
}
