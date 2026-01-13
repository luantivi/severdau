using CommonUtility;
using EnumerateUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryLoadShopList : AbstractDBQuery
    {
        private int uid;
        public Dictionary<ShopType, DBShopInfo> ShopList = new Dictionary<ShopType, DBShopInfo>();
        private DBShopItemInfo Model;

        public QueryLoadShopList(int uid)
        {
            this.uid = uid;
        }
        
        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = "SELECT shopType, freshCount, itemId, buyCount, itemInfo FROM shop WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ShopType shopType = (ShopType)reader.GetInt32(0);
                    int freshCount = reader.GetInt32(1);
                    string idStr = reader.GetString(2);
                    string buyStr = reader.GetString(3);
                    string itemInfoStr = reader.GetString(4);
                    string[] itemInfo = itemInfoStr.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);

                    DBShopInfo shop = GetShopInfo(shopType, freshCount, StringSplit.GetInts(idStr), StringSplit.GetInts(buyStr), itemInfo);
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
            }
            return true;
        }

        public static DBShopInfo GetShopInfo(ShopType shopType, int freshCount, List<int> ids, List<int> buyCount, string[] itemInfoList)
        {
            DBShopInfo shopInfo = new DBShopInfo(shopType);
            shopInfo.RefreshCount = freshCount;
            for (int i = 0; i < ids.Count; ++i)
            {
                string itemInfo = itemInfoList.Length >= i ? itemInfoList[i] : string.Empty;
                int count = buyCount.Count >= i ? buyCount[i] : 0;
                shopInfo.AddItem(new DBShopItemInfo() { Id = ids[i], BuyCount = count, ItemInfo = itemInfo });
            }
            return shopInfo;
        }

        private void BindShopItem(string listString, Dictionary<int, DBShopItemInfo> addList)
        {
            try
            {
                string[] list = StringSplit.GetArray("|", listString);
                foreach (var infos in list)
                {
                    string[] info = StringSplit.GetArray(":", infos);
                    Model = new DBShopItemInfo();
                    Model.Id = int.Parse(info[0]);
                    Model.BuyCount = int.Parse(info[1]);
                    //Model.Max = int.Parse(info[2]);
                    //Model.CostType = int.Parse(info[3]);
                    //Model.CostNum = int.Parse(info[4]);
                    //Model.MaxCostNum = int.Parse(info[5]);
                    addList.Add(Model.Id, Model);
                }
            }
            catch (Exception ex)
            {
                ErrorText = ErrorLogText(ex);
            }
        }

        private void BindCardItem(string listString, Dictionary<int, int> addList)
        {
            try
            {
                string[] list = StringSplit.GetArray("|", listString);
                foreach (var infos in list)
                {
                    string[] info = StringSplit.GetArray(":", infos);
                    int id = int.Parse(info[0]);
                    int num = int.Parse(info[1]);
                    addList.Add(id, num);
                }
            }
            catch (Exception ex)
            {
                ErrorText = ErrorLogText(ex);
            }
        }
    }

    public class QueryInsertShop : AbstractDBQuery
    {
        int uid;
        int shopType;
        int freshCount;
        string ids, buyCounts, itemInfos;

        public QueryInsertShop(int uid, int shopType, int freshCount, string ids, string buyCounts, string itemInfos)
        {
            this.uid = uid;
            this.shopType = shopType;
            this.freshCount = freshCount;
            this.ids = ids;
            this.buyCounts = buyCounts;
            this.itemInfos = itemInfos;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `shop` (`uid`,`shopType`,`freshCount`,`itemId`,`buyCount`,`itemInfo`) VALUES (@uid,@shopType,@freshCount,@itemId,@buyCount,@itemInfo);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@shopType", shopType);
            cmd.Parameters.AddWithValue("@freshCount", freshCount);
            cmd.Parameters.AddWithValue("@itemId", ids);
            cmd.Parameters.AddWithValue("@buyCount", buyCounts);
            cmd.Parameters.AddWithValue("@itemInfo", itemInfos);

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

    public class QueryUpdateShopList : AbstractDBQuery
    {
        int uid;
        int shopType;
        int freshCount;
        string ids, buyCounts, itemInfos;
        public QueryUpdateShopList(int uid, int shopType, int freshCount, string ids, string buyCounts, string itemInfos)
        {
            this.uid = uid;
            this.shopType = shopType;
            this.freshCount = freshCount;
            this.ids = ids;
            this.buyCounts = buyCounts;
            this.itemInfos = itemInfos;
        }

        public override bool Execute()
        {
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.CommandText = @"UPDATE `shop` SET freshCount=@freshCount, itemId = @ids, buyCount = @buyCount, itemInfo=@itemInfo WHERE uid=@uid and shopType=@shopType;";
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@shopType", shopType);
            cmd.Parameters.AddWithValue("@freshCount", freshCount);
            cmd.Parameters.AddWithValue("@ids", ids);
            cmd.Parameters.AddWithValue("@buyCount", buyCounts);
            cmd.Parameters.AddWithValue("@itemInfo", itemInfos);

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

    public class QueryUpdateShopBuyCount: AbstractDBQuery
    {
        int uid, shopType;
        string buyCounts;
        public QueryUpdateShopBuyCount(int uid, int shopType, string buyCounts)
        {
            this.uid = uid;
            this.shopType = shopType;
            this.buyCounts = buyCounts;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `shop` SET buyCount = @buyCount WHERE uid=@uid and shopType=@shopType;";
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
}
