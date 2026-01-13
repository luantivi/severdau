using EnumerateUtility;
using System.Collections.Generic;

namespace ServerModels
{
    //魂骨商店
    public class DBShopItemInfo
    {
        public int Id { get; set; }
        //商城商品表id，非道具id
        public int ShopItemId { get; set; }
        public int BuyCount { get; set; }
        public string ItemInfo { get; set; }
    }

    public class DBShopInfo
    {
        private Dictionary<int, DBShopItemInfo> itemList = new Dictionary<int, DBShopItemInfo>();
        public Dictionary<int, DBShopItemInfo> ItemList => itemList;

        private Dictionary<int, DBShopItemInfo> commonItemList = new Dictionary<int, DBShopItemInfo>();
        public Dictionary<int, DBShopItemInfo> CommonItemList => commonItemList;

        public ShopType ShopType { get; private set; }
        public int RefreshCount { get; set; }
        public bool ActivityRefreshed { get; set; }

        public DBShopInfo(ShopType shopType)
        {
            ShopType = shopType;
        }

        public void AddItem(DBShopItemInfo itemInfo)
        {
            itemList.Add(itemInfo.Id, itemInfo);
        }

        public void AddCommonItem(DBShopItemInfo itemInfo)
        {
            commonItemList.Add(itemInfo.ShopItemId, itemInfo);
        }
    }
}
