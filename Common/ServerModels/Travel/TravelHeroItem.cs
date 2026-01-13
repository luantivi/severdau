using CommonUtility;
using EnumerateUtility.Tarvel;
using System.Collections.Generic;

namespace ServerModels.Travel
{
    public class TravelHeroItem
    {
        public int Id { get; set; }

        public int Level { get; set; }
        public int Affinity { get; set; }

        public int Slot { get; set; }
        public int StartTime { get; set; }

        public List<TravelEventItem> TravelEvents = new List<TravelEventItem>();

        public Dictionary<int, TravelCardItem> CardList = new Dictionary<int, TravelCardItem>();

        public List<int> ShopItemList = new List<int>();
        public List<int> BuyList = new List<int>();
        public Dictionary<int, ItemBasicInfo> SoulBoneList = new Dictionary<int, ItemBasicInfo>();

        public TravelCardItem GetCardItem(int cardId)
        {
            TravelCardItem item;
            CardList.TryGetValue(cardId, out item);
            return item;
        }

        public void AddCardItem(TravelCardItem card)
        {
            CardList[card.Id] = card;
        }

        public void AddBuyedShop(int id)
        {
            if (!BuyList.Contains(id))
            {
                BuyList.Add(id);
            }
        }

        public string GetSoulBoneStr()
        {
            if (SoulBoneList == null || SoulBoneList.Count <= 0) return string.Empty;

            List<string> strList = new List<string>();
            foreach (var item in SoulBoneList)
            {
                strList.Add(item.Value == null ? string.Empty : item.Value.ToString());
            }
            return string.Join("|", strList);
        }

        public string GetTravelEventString()
        {
            string travelEventString = string.Empty;
            foreach (var item in TravelEvents)
            {
                travelEventString += string.Format("{0}:{1}|", (int)item.Type, item.EndTime);
            }
            return travelEventString;
        }

        public void InitTravelEvent(string travelEventString)
        {
            if (!string.IsNullOrEmpty(travelEventString))
            {
                string[] eventString = StringSplit.GetArray("|", travelEventString);
                foreach (var events in eventString)
                {
                    string[] eventItem = StringSplit.GetArray(":", events);

                    TravelEventItem item = new TravelEventItem();
                    item.Type = (TravelEventType)int.Parse(eventItem[0]);
                    item.EndTime = int.Parse(eventItem[1]);
                    TravelEvents.Add(item);
                }
            }
        }

        public void InitSoulBoneList(string soulBoneStr)
        {
            if (!string.IsNullOrEmpty(soulBoneStr))
            {
                string[] soulBoneItems = soulBoneStr.Split('|');
                for (int i = 0; i < soulBoneItems.Length; i++)
                {
                    ItemBasicInfo basicInfo = ItemBasicInfo.Parse(soulBoneItems[i]);
                    if (basicInfo != null)
                    {
                        SoulBoneList[basicInfo.Id] = basicInfo;
                    }
                }
            }
        }
    }


    public class TravelEventItem
    {
        public TravelEventType Type { get; set; }
        public int EndTime { get; set; }
    }

    public class TravelCardItem
    {
        public int Id { get; set; }
        public int Level { get; set; }
        public int Exp { get; set; }
    }
}
