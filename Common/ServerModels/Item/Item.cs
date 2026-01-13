using CommonUtility;
using DataProperty;
using EnumerateUtility;
using ServerModels;

namespace ServerModels
{
    public enum RouteType
    {
        Sex =0,
    }

    public class Item : BaseItem
    {
        private int quality;
        public int Quality
        {
            get
            {
                return quality;
            }
        }

        private int sonType;
        public int SonType
        {
            get { return sonType; }
        }

        private string sellingPrice = string.Empty;
        public string SellingPrice
        {
            get
            {
                return sellingPrice;
            }
        }

        private int durationDay = 0;
        public int DurationDay
        {
            get
            {
                return durationDay;
            }

            set
            {
                durationDay = value;
            }
        }

        private int activateState = 0;
        public int ActivateState
        {
            get
            {
                return activateState;
            }

            set
            {
                activateState = value;
            }
        }

        public Item() : base()
        { }

        public override bool Init(int ownerUid, ulong uid, int id, int count = 1)
        {
            base.Init(ownerUid, uid, id, count);

            return BindData(id);
        }

        public override bool BindData(int id)
        {
            Data data = GetItemData(id);
            if (data != null)
            {
                this.Data = data;
                this.CanSell = true;

                quality = data.GetInt("Quality");
                this.Type = (ItemType)data.GetInt("Type");
                this.sonType = data.GetInt("SonType");
                durationDay = data.GetInt("Duration");
                sellingPrice = data.GetString("SellingPrice");
                Announce = data.GetInt("announce");
                return true;
            }
            else
            {
                return false;
            }
        }


        public static Data GetItemData(int id)
        {
            return DataListManager.inst.GetData("Items", id);
        }

        public static bool CheckData(int id)
        {
            Data data = DataListManager.inst.GetData("Items", id);
            if (data == null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        #region 静态方法

        public static ItemType GetItemType(int id)
        {
            Data data = GetItemData(id);
            if (data != null)
            {
                return (ItemType)data.GetInt("Type");
            }
            return ItemType.Normal;
        }

        public static ItemType GetItemSubType(int id)
        {
            Data data = GetItemData( id);
            if (data != null)
            {
                return (ItemType)data.GetInt("SonType");
            }
            return ItemType.Normal;
        }

        public static string GetSellingPrice(int id)
        {
            Data data = GetItemData(id);
            if (data != null)
            {
                return data.GetString("SellingPrice");
            }
            return null;
        }

        public static int GetPopScore(int id)
        {
            Data data = GetItemData(id);
            if (data != null)
            {
                return data.GetInt("PopScore");
            }
            return 0;
        }


        public static int ItemIdRoute(int id ,int sex)
        {
            int itemId = id;
            if (itemId > CommonConst.ITEM_ROUTE_MIN_ID && itemId<CommonConst.ITEM_ROUTE_MAX_ID)
            {
                Data data = DataListManager.inst.GetData("ItemsRoute", id);
                if (data != null)
                {
                    try
                    {
                        RouteType routeType = (RouteType)data.GetInt("RouteType");
                        switch (routeType)
                        {
                            case RouteType.Sex:
                                if (SexType.Famale == sex)
                                {
                                    itemId = int.Parse(data.GetString("ItemFemale"));
                                }
                                else if (SexType.Male == sex)
                                {
                                    itemId = int.Parse(data.GetString("ItemMale"));
                                }
                                else
                                {
                                    //
                                }
                                return itemId;
                            default:
                                itemId = 0;
                                break;
                        }
                    }
                    catch (System.Exception e)
                    {
                        System.Console.WriteLine(e.ToString());
                        return 0;
                    }
                   
                }
                else
                {
                    return 0;
                }
            }
            return itemId;
        }

        #endregion

    }
}
