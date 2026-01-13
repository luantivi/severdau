using CommonUtility;
using EnumerateUtility;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryLoadCommonShopList : AbstractDBQuery
    {
        private int uid;
        public Dictionary<ShopType, DBShopInfo> ShopList = new Dictionary<ShopType, DBShopInfo>();       

        public QueryLoadCommonShopList(int uid)
        {
            this.uid = uid;
        }

        public static DBShopInfo GetShopInfo(ShopType shopType, int refreshCount, List<int> ids, List<int> buyCount, string[] itemInfoList, bool activityRefreshed)
        {
            DBShopInfo shopInfo = new DBShopInfo(shopType);
            shopInfo.RefreshCount = refreshCount;
            for (int i = 0; i < ids.Count; i++)
            {
                int count = buyCount.Count > i ? buyCount[i] : 0;
                string itemInfo = itemInfoList.Length > i ? itemInfoList[i] : string.Empty;

                shopInfo.AddCommonItem(new DBShopItemInfo() { Id = ids[i], ShopItemId = ids[i], BuyCount = count, ItemInfo = itemInfo });
            }
            shopInfo.ActivityRefreshed = activityRefreshed;
            return shopInfo;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT shopType, refreshCount, shopItemId, buyCount, itemInfo, activityRefreshed FROM shop_item WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ShopType shopType = (ShopType)reader.GetInt32(0);
                    int refreshCount = reader.GetInt32(1);
                    string idStr = reader.GetString(2);
                    string buyStr = reader.GetString(3);
                    string itemInfoStr = reader.GetString(4);
                    string[] itemInfo = itemInfoStr.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
                    bool activityRefreshed = reader.GetBoolean(5);

                    DBShopInfo shop = GetShopInfo(shopType, refreshCount, StringSplit.GetInts(idStr), StringSplit.GetInts(buyStr), itemInfo, activityRefreshed);
                    if (shop != null)
                    {
                        ShopList[shopType] = shop;
                    }

                    m_result = 1;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryInsertShopItems : AbstractDBQuery
    {
        private int uid;
        private int shopType;
        private bool activityRefreshed;
        private string shopItemIds, buyCounts, itemInfo;

        public QueryInsertShopItems(int uid, int shopType, string shopItemIds, string buyCounts, string shopItemInfos, bool activityRefreshed)
        {
            this.uid = uid;
            this.shopType = shopType;
            this.shopItemIds = shopItemIds;
            this.buyCounts = buyCounts;
            this.itemInfo = shopItemInfos;
            this.activityRefreshed = activityRefreshed;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `shop_item` (`uid`,`shopItemId`,`buyCount`,`shopType`, `itemInfo`, `activityRefreshed`) VALUES (@uid,@shopItemId,@buyCount,@shopType,@itemInfo,@activityRefreshed);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);     
            cmd.Parameters.AddWithValue("@shopItemId", shopItemIds);
            cmd.Parameters.AddWithValue("@buyCount", buyCounts);
            cmd.Parameters.AddWithValue("@shopType", shopType);
            cmd.Parameters.AddWithValue("@itemInfo", itemInfo);
            cmd.Parameters.AddWithValue("@activityRefreshed", activityRefreshed);     

            try
            {
                m_result = 1;
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
               //conn.Close();
            }
            return true;
        }     
    }

    public class QueryUpdateShopInfo : AbstractDBQuery
    {
        private int uid;
        private int shopType;
        private int refreshCount;
        private bool activityRefreshed;
        private string ids, buyCounts, itemInfo;
        public QueryUpdateShopInfo(int uid, int shopType, int refreshCount, string ids, string buyCounts, string itemInfo, bool activityRefreshed)
        {
            this.uid = uid;
            this.shopType = shopType;
            this.refreshCount = refreshCount;
            this.ids = ids;
            this.buyCounts = buyCounts;
            this.itemInfo = itemInfo;
            this.activityRefreshed = activityRefreshed;
        }

        public override bool Execute()
        {
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.CommandText = @"UPDATE `shop_item` SET refreshCount = @refreshCount, shopItemId = @ids, buyCount = @buyCounts, itemInfo=@itemInfo, activityRefreshed=@activityRefreshed WHERE uid=@uid and shopType=@shopType;";
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@shopType", shopType);
            cmd.Parameters.AddWithValue("@refreshCount", refreshCount);
            cmd.Parameters.AddWithValue("@ids", ids);
            cmd.Parameters.AddWithValue("@buyCounts", buyCounts);
            cmd.Parameters.AddWithValue("@itemInfo", itemInfo);
            cmd.Parameters.AddWithValue("@activityRefreshed", activityRefreshed);

            try
            {
                m_result = 1;
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
               //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateShopItemBuyCount : AbstractDBQuery
    {
        int uid, shopType;
        string buyCounts;
        public QueryUpdateShopItemBuyCount(int uid, int shopType, string buyCounts)
        {
            this.uid = uid;
            this.shopType = shopType;
            this.buyCounts = buyCounts;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `shop_item` SET buyCount = @buyCount WHERE uid=@uid and shopType=@shopType;";
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@shopType", shopType);
            cmd.Parameters.AddWithValue("@buyCount", buyCounts);

            try
            {
                m_result = 1;
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
               //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateShopItems : AbstractDBQuery
    {
        private int uid;
        private int shopType;
        private string ids, buyCounts, itemInfo;
        public QueryUpdateShopItems(int uid, int shopType, string ids, string buyCounts, string itemInfo)
        {
            this.uid = uid;
            this.shopType = shopType;
            this.ids = ids;
            this.buyCounts = buyCounts;
            this.itemInfo = itemInfo;
        }

        public override bool Execute()
        {
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.CommandText = @"UPDATE `shop_item` SET shopItemId = @ids, buyCount = @buyCounts, itemInfo=@itemInfo WHERE uid=@uid and shopType=@shopType;";
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@shopType", shopType);
            cmd.Parameters.AddWithValue("@ids", ids);
            cmd.Parameters.AddWithValue("@buyCounts", buyCounts);
            cmd.Parameters.AddWithValue("@itemInfo", itemInfo);

            try
            {
                m_result = 1;
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateActivityShopReflashFlag : AbstractDBQuery
    {
        private int shopId;
        public QueryUpdateActivityShopReflashFlag(int shopId)
        {
            this.shopId = shopId;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `shop_item` SET `activityRefreshed`=0 WHERE shopType=@shopType;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@shopType", shopId);

            try
            {
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }
}
