using CommonUtility;
using EnumerateUtility;
using System.Collections.Generic;

namespace ServerModels
{
    public class Knapsack
    {
        KnapsackType type = KnapsackType.Normal;
        Dictionary<int, Item> itemList;

        public KnapsackType Type
        {
            get
            {
                return type;
            }
        }

        public Knapsack(KnapsackType type)
        {
            this.type = type;
            itemList = new Dictionary<int, Item>();
        }

        public void Clear()
        {
            itemList.Clear();
        }

        public Item GetItem(int id)
        {
            Item item = null;
            itemList.TryGetValue(id, out item);
            return item;
        }

        public Dictionary<int, Item> GetAllItems()
        {
            return itemList;
        }

        public Item AddItem(Item item)
        {
            if (item == null)
            {
                return null;
            }

            Item temp;
            if (itemList.TryGetValue(item.Id, out temp))
            {
                return null;
            }
            itemList.Add(item.Id, item);
            return item;
        }

        public Item NewItem(int id, int count, int ownerUid, int generateTime ,int sex) {
            Item item = new Item();
            if (item.Init(ownerUid, id, count, sex))
            {
                if (item.DurationDay > 0)
                {
                    item.GenerateTime = generateTime;
                }
            }
            else
            {
                return null;
            }
            return item;
        }

        public bool RemoveItem(Item item)
        {
            if (item == null)
            {
                return false;
            }

            Item temp;
            if (itemList.TryGetValue(item.Id, out temp))
            {
                itemList.Remove(item.Id);
            }
            return true;
        }

        public void UpdateItem(Item item)
        {
            if (item == null)
            {
                return;
            }
            itemList[item.Id] = item;
        }

    }
}
