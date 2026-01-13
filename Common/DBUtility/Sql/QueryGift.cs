using CommonUtility;
using EnumerateUtility;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadGiftCodeUse : AbstractDBQuery
    {
        private int uid;
        private GiftCodeItem Model;
        public List<GiftCodeItem> List = new List<GiftCodeItem>();

        public QueryLoadGiftCodeUse(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT code_id, code_mode, sub_code FROM `gift_code_use` WHERE pc_uid = @pc_uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pc_uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new GiftCodeItem();
                    Model.Id = reader.GetInt32(0);
                    Model.CodeMode = reader.GetInt32(1);
                    Model.SubCode = reader.GetString(2);
                    List.Add(Model);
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

    public class QueryLoadGiftCodeList : AbstractDBQuery
    {
        private string codeStr;
        public int PcUid;

        public QueryLoadGiftCodeList(string code_string)
        {
            codeStr = code_string;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT use_pc FROM `gift_code_list` WHERE code_string = @code_string ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@code_string", codeStr);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    PcUid = reader.GetInt32(0);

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

    public class QueryInsertGiftCodeUse : AbstractDBQuery
    {
        int pcUid;
        int codeId;
        int codeMode;
        string subCode;

        public QueryInsertGiftCodeUse(int pcUid, int codeId, int codeMode, string subCode)
        {
            this.pcUid = pcUid;
            this.codeId = codeId;
            this.codeMode = codeMode;
            this.subCode = subCode;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `gift_code_use` (pc_uid, code_id, code_mode, sub_code) VALUES (@pcUid,@codeId,@codeMode,@subCode);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@codeId", codeId);
            cmd.Parameters.AddWithValue("@codeMode", codeMode);
            cmd.Parameters.AddWithValue("@subCode", subCode);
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

            return true;
        }
    }

    public class QueryInsertGiftCodeList : AbstractDBQuery
    {
        int pcUid;
        string code;

        public QueryInsertGiftCodeList(int pcUid, string code)
        {
            this.pcUid = pcUid;
            this.code = code;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `gift_code_list` (code_string, use_pc) VALUES (@codeString,@usePc);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@codeString", code);
            cmd.Parameters.AddWithValue("@usePc", pcUid);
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

            return true;
        }
    }

    public class QueryLoadGiftList : AbstractDBQuery
    {
        private int uid;
        public Dictionary<RechargeGiftType, DbGiftInfo> GiftList = new Dictionary<RechargeGiftType, DbGiftInfo>();

        public QueryLoadGiftList(int uid)
        {
            this.uid = uid;
        }

        public static DbGiftInfo GetGiftInfo(RechargeGiftType giftType, List<int> ids, List<int> buyCounts, List<int> curBuyCounts, List<int> doubleFlag, List<int> discounts, List<int> diamondRatios)
        {
            DbGiftInfo giftInfo = new DbGiftInfo(giftType);
            for (int i = 0; i < ids.Count; ++i)
            {
                //string itemInfo = itemInfoList.Length >= i ? itemInfoList[i] : string.Empty;
                int buyCount = buyCounts.Count > i ? buyCounts[i] : 0;
                int curBuyCount = curBuyCounts.Count > i ? curBuyCounts[i] : 0;
                int flag = doubleFlag.Count > i ? doubleFlag[i] : -1;
                int discount = discounts.Count > i ? discounts[i] : -1;
                int diamondRatio = diamondRatios.Count > i ? diamondRatios[i] : 1;
                giftInfo.AddItem(new DbGiftItem() { Uid = 0, Id = ids[i], BuyCount = buyCount, CurBuyCount = curBuyCount, DoubleFlag = flag, Discount = discount, DiamondRatio = diamondRatio});
            }
            return giftInfo;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT giftType, giftItemId, buyCount, curBuyCount, doubleFlag, discount, rewardRatio FROM recharge_gift WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int giftType = reader.GetInt32(0);
                    string idStr = reader.GetString(1);
                    string buyStr = reader.GetString(2);
                    string curBuyStr = reader.GetString(3);
                    string doubleFlagStr = reader.GetString(4);
                    string discountStr = reader.GetString(5);
                    string rewardRatioStr = reader.GetString(6);
                    //string[] itemInfo = itemInfoStr.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);

                    DbGiftInfo gift = GetGiftInfo((RechargeGiftType)giftType, StringSplit.GetInts(idStr), StringSplit.GetInts(buyStr), StringSplit.GetInts(curBuyStr), StringSplit.GetInts(doubleFlagStr), StringSplit.GetInts(discountStr), StringSplit.GetInts(rewardRatioStr));
                    if (gift != null)
                    {
                        GiftList[(RechargeGiftType)giftType] = gift;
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

    public class QueryInsertGiftItem : AbstractDBQuery
    {
        private int uid;
        private int giftType;
        private string giftItemIds, buyCounts, curBuyCounts, doubleFlags, discounts, diamondRatios;

        public QueryInsertGiftItem(int uid, RechargeGiftType giftType, string giftItemIds, string buyCounts, string curBuyCounts, string doubleFlags, string discounts, string diamondRatios)
        {
            this.uid = uid;
            this.giftType = (int)giftType;
            this.giftItemIds = giftItemIds;
            this.buyCounts = buyCounts;
            this.curBuyCounts = curBuyCounts;
            this.doubleFlags = doubleFlags;
            this.discounts = discounts;
            this.diamondRatios = diamondRatios;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `recharge_gift` (`uid`,`giftType`,`giftItemId`,`buyCount`,`curBuyCount`,`doubleFlag`, `discount`, `rewardRatio`) VALUES (@uid,@giftType,@giftItemId,@buyCount,@curBuyCount,@doubleFlag,@discount,@rewardRatio);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@giftType", giftType);
            cmd.Parameters.AddWithValue("@giftItemId", giftItemIds);
            cmd.Parameters.AddWithValue("@buyCount", buyCounts);
            cmd.Parameters.AddWithValue("@curBuyCount", curBuyCounts);
            cmd.Parameters.AddWithValue("@doubleFlag", doubleFlags);
            cmd.Parameters.AddWithValue("@discount", discounts);
            cmd.Parameters.AddWithValue("@rewardRatio", diamondRatios);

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

    public class QueryUpdateGiftItemBuyCount : AbstractDBQuery
    {
        int uid, giftType;
        string giftItemIds, buyCounts, curBuyCounts, doubleFlags, discounts, diamondRatios;
        public QueryUpdateGiftItemBuyCount(int uid, RechargeGiftType giftType, string giftItemIds, string buyCounts, string curBuyCounts, string doubleFlags, string discounts, string diamondRatios)
        {
            this.uid = uid;
            this.giftType = (int)giftType;
            this.giftItemIds = giftItemIds;
            this.buyCounts = buyCounts;
            this.curBuyCounts = curBuyCounts;
            this.doubleFlags = doubleFlags;
            this.discounts = discounts;
            this.diamondRatios = diamondRatios;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `recharge_gift` SET giftItemId = @giftItemId, buyCount = @buyCount, curBuyCount = @curBuyCount, doubleFlag = @doubleFlag, discount = @discount, rewardRatio = @diamondRatios WHERE uid=@uid and giftType=@giftType;";
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@giftType", giftType);
            cmd.Parameters.AddWithValue("@giftItemId", giftItemIds);
            cmd.Parameters.AddWithValue("@buyCount", buyCounts);
            cmd.Parameters.AddWithValue("@curBuyCount", curBuyCounts);
            cmd.Parameters.AddWithValue("@doubleFlag", doubleFlags);
            cmd.Parameters.AddWithValue("@discount", discounts);
            cmd.Parameters.AddWithValue("@diamondRatios", diamondRatios);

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

    public class QueryInsertGiftStartTime : AbstractDBQuery
    {
        private ulong uid;
        private int pcUid, giftItemId, buyCount;
        private string startTime,dataBox;
        private bool isSdkGift;

        public QueryInsertGiftStartTime(ulong uid, int pcUid, int giftItemId, int buyCount, string startTime, bool isSdkGift, string dataBox)
        {
            this.uid = uid;
            this.pcUid = pcUid;
            this.giftItemId = giftItemId;
            this.buyCount = buyCount;
            this.startTime = startTime;
            this.isSdkGift = isSdkGift;
            this.dataBox = dataBox;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `limit_time_gift` (`uid`,`pcUid`,`giftItemId`,`buyCount`,`startTime`, `isSdkGift`, `dataBox`) VALUES (@uid,@pcUid,@giftItemId,@buyCount,@startTime,@isSdkGift, @dataBox);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@giftItemId", giftItemId);
            cmd.Parameters.AddWithValue("@buyCount", buyCount);
            cmd.Parameters.AddWithValue("@startTime", startTime);         
            cmd.Parameters.AddWithValue("@isSdkGift", isSdkGift);
            cmd.Parameters.AddWithValue("@dataBox", dataBox);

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

    public class QueryLoadLimitTimeGiftList : AbstractDBQuery
    {
        private int pcUid;
        public DbGiftInfo Gift = new DbGiftInfo(RechargeGiftType.LimitTime);         

        public QueryLoadLimitTimeGiftList(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT uid, giftItemId, buyCount,startTime,isSdkGift,dataBox  FROM limit_time_gift WHERE pcUid = @pcUid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ulong uid = (ulong)reader.GetUInt64(0);
                    int id = reader.GetInt32(1);
                    int buyCount = reader.GetInt32(2);
                    string startTime = reader.GetString(3);
                    bool isSdkGift = reader.GetBoolean(4);
                    string dataBox = reader.GetString(5);

                    Gift.AddLimitTimeItem(new DbGiftItem()
                    {
                        Uid = uid, 
                        Id = id, 
                        BuyCount = buyCount, 
                        StartTime = startTime, 
                        IsSdkGift = isSdkGift, 
                        DataBox = dataBox
                    });
                   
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

    public class QueryUpdateLimitTimeGift : AbstractDBQuery
    {
        ulong uid;
        int buyCount;
        string rewards;
        public QueryUpdateLimitTimeGift(ulong uid, int buyCount, string rewards)
        {
            this.uid = uid;
            this.buyCount = buyCount;
            this.rewards = rewards;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `limit_time_gift` SET buyCount = @buyCount, rewards = @rewards WHERE uid=@uid;";
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@buyCount", buyCount);
            cmd.Parameters.AddWithValue("@rewards", rewards);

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

    public class QueryClearNewRechargeGift : AbstractDBQuery
    {
        //int giftType;
        //public QueryClearNewRechargeGift(RechargeGiftType giftType)
        //{
        //    this.giftType = (int)giftType;
        //}

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `recharge` SET newGiftScore = 0, newGiftRewards = '';";
            //cmd.Parameters.AddWithValue("@giftType", giftType);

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

    public class QueryClearGiftItem : AbstractDBQuery
    {
        int giftType;
        public QueryClearGiftItem(RechargeGiftType giftType)
        {
            this.giftType = (int)giftType;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"DELETE FROM `recharge_gift`  WHERE giftType=@giftType;";
            //cmd.CommandText = @"UPDATE `recharge_gift` SET giftItemId = '', buyCount = '', curBuyCount = '', doubleFlag = '', discount = ''  WHERE giftType=@giftType;";
            cmd.Parameters.AddWithValue("@giftType", giftType);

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

    public class QueryUpdateGiftItemDoubleFlag : AbstractDBQuery
    {
        int uid, giftType;
        string doubleFlags, diamondRatios;
        public QueryUpdateGiftItemDoubleFlag(int uid, RechargeGiftType giftType, string doubleFlags, string diamondRatios)
        {
            this.uid = uid;
            this.giftType = (int)giftType;
            this.doubleFlags = doubleFlags;
            this.diamondRatios = diamondRatios;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `recharge_gift` SET doubleFlag = @doubleFlag, rewardRatio = @diamondRatios WHERE uid=@uid and giftType=@giftType;";
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@giftType", giftType);
            cmd.Parameters.AddWithValue("@doubleFlag", doubleFlags);
            cmd.Parameters.AddWithValue("@diamondRatios", diamondRatios);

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

    public class QueryUpdateGiftItemDiscount : AbstractDBQuery
    {
        int uid, giftType;
        string discounts;
        public QueryUpdateGiftItemDiscount(int uid, RechargeGiftType giftType, string discounts)
        {
            this.uid = uid;
            this.giftType = (int)giftType;
            this.discounts = discounts;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `recharge_gift` SET discount = @discount WHERE uid=@uid and giftType=@giftType;";
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@giftType", giftType);
            cmd.Parameters.AddWithValue("@discount", discounts);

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

    public class QueryUpdateGiftItemCurBuyCount : AbstractDBQuery
    {
        int uid, giftType;
        string curBuyCounts;
        public QueryUpdateGiftItemCurBuyCount(int uid, RechargeGiftType giftType, string curBuyCounts)
        {
            this.uid = uid;
            this.giftType = (int)giftType;
            this.curBuyCounts = curBuyCounts;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `recharge_gift` SET curBuyCount = @curBuyCount WHERE uid=@uid and giftType=@giftType;";
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@giftType", giftType);
            cmd.Parameters.AddWithValue("@curBuyCount", curBuyCounts);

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

    public class QueryLoadGiftCodeUseCount : AbstractDBQuery
    {
        private int codeId;
        public int UseCount { get; private set; }

        public QueryLoadGiftCodeUseCount(int codeId)
        {
            this.codeId = codeId;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT totalUseCount FROM `gift_code_use_count` WHERE codeId = @codeId ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@codeId", codeId);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    UseCount = reader.GetInt32(0);                   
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

    public class QueryInsertGiftCodeUseCount : AbstractDBQuery
    {       
        int codeId;
        int useCount;

        public QueryInsertGiftCodeUseCount(int codeId, int useCount)
        {         
            this.codeId = codeId;
            this.useCount = useCount;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `gift_code_use_count` (codeId, totalUseCount) VALUES (@codeId,@totalUseCount);";

            cmd.CommandType = System.Data.CommandType.Text;         
            cmd.Parameters.AddWithValue("@codeId", codeId);
            cmd.Parameters.AddWithValue("@totalUseCount", useCount);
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

            return true;
        }
    }

    public class QueryUpdateGiftCodeUseCount : AbstractDBQuery
    {
        int codeId, useCount;       
        public QueryUpdateGiftCodeUseCount(int codeId, int useCount)
        {
            this.codeId = codeId;
            this.useCount = useCount;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `gift_code_use_count` SET totalUseCount = @totalUseCount WHERE codeId=@codeId;";
            cmd.Parameters.AddWithValue("@codeId", codeId);
            cmd.Parameters.AddWithValue("@totalUseCount", useCount);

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

    public class QueryInsertSameModeGiftCode : AbstractDBQuery
    {
        string code;
        int pcUid, codeMode;        

        public QueryInsertSameModeGiftCode(string code, int pcUid, int codeMode)
        {
            this.code = code;
            this.pcUid = pcUid;
            this.codeMode = codeMode;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `gift_code_same_mode` (codeString, pcUid, codeMode) VALUES (@codeString,@pcUid,@codeMode);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@codeString", code);
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@codeMode", codeMode);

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

            return true;
        }
    }

    public class QueryLoadGiftCodeInSameMode : AbstractDBQuery
    {
        private string codeStr;
        public int PcUid;

        public QueryLoadGiftCodeInSameMode(string codeStr)
        {
            this.codeStr = codeStr;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT pcUid FROM `gift_code_same_mode` WHERE codeString = @codeString;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@codeString", codeStr);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    PcUid = reader.GetInt32(0);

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

    public class QueryLoadCultivateGiftList : AbstractDBQuery
    {
        private int pcUid;       
        public Dictionary<int, DbGift2Info> GiftList = new Dictionary<int, DbGift2Info>();      

        public QueryLoadCultivateGiftList(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 0;
            cmd.CommandText = "SELECT uid, giftType, giftId, buyState, createTime FROM cultivate_gift WHERE pcUid = @pcUid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ulong uid = (ulong)reader.GetUInt64(0);
                    int type = reader.GetInt32(1);
                    int id = reader.GetInt32(2);
                    int buyState = reader.GetInt32(3);
                    DateTime createTime = reader.GetDateTime(4);
          
                    DbGift2Info gift;
                    if (GiftList.TryGetValue(type, out gift))
                    {
                        gift.AddItem(new DbGift2Item() { Uid = uid, Id = id, Type = type, BuyState = buyState, CreateTime = createTime });
                    }
                    else
                    {
                        gift = new DbGift2Info(type);
                        gift.AddItem(new DbGift2Item() { Uid = uid, Id = id, Type = type, BuyState = buyState, CreateTime = createTime });
                        GiftList.Add(type, gift);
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

    public class QueryInsertCultivateGift : AbstractDBQuery
    {
        private ulong uid;
        private int pcUid, giftType, giftId;
        private DateTime createTime;

        public QueryInsertCultivateGift(ulong uid, int pcUid, int giftType, int giftId, DateTime createTime)
        {
            this.uid = uid;
            this.pcUid = pcUid;
            this.giftType = giftType;
            this.giftId = giftId;        
            this.createTime = createTime;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `cultivate_gift` (`uid`,`pcUid`,`giftType`,`giftId`,`createTime`) VALUES (@uid,@pcUid,@giftType,@giftId,@createTime);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@giftType", giftType);
            cmd.Parameters.AddWithValue("@giftId", giftId);
            cmd.Parameters.AddWithValue("@createTime", createTime);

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

    public class QueryBatchInsertCultivateGift : AbstractDBQuery
    {
        private int pcUid;
        List<DbGift2Item> giftItems = new List<DbGift2Item>();

        public QueryBatchInsertCultivateGift(int pcUid, List<DbGift2Item> giftItems)
        {
            this.pcUid = pcUid;
            if (giftItems != null)
            {
                this.giftItems = giftItems;
            }
        }

        public override bool Execute()
        {
            string itemString = "INSERT INTO `cultivate_gift` (`uid`,`pcUid`,`giftType`,`giftId`,`createTime`) VALUES";
            for (int i = 0; i < giftItems.Count; i++)
            {
                if (i == giftItems.Count - 1)
                {
                    itemString += String.Format("({0},{1},{2},{3},{4});", giftItems[i].Uid, pcUid, giftItems[i].Type, giftItems[i].Id, "Now()");
                }
                else
                {
                    itemString += String.Format("({0},{1},{2},{3},{4}),", giftItems[i].Uid, pcUid, giftItems[i].Type, giftItems[i].Id, "Now()");
                }
                //if (i == giftItems.Count - 1)
                //{
                //    itemString += String.Format("({0},{1},{2},{3},{4},{5});", giftItems[i].Uid, pcUid, giftItems[i].Type, giftItems[i].Id, giftItems[i].BuyState, "str_to_date(" + giftItems[i].CreateTime + ",'%Y-%m-%d %h:%i:%s')");
                //}
                //else
                //{
                //    itemString += String.Format("({0},{1},{2},{3},{4},{5}),", giftItems[i].Uid, pcUid, giftItems[i].Type, giftItems[i].Id, giftItems[i].BuyState, "str_to_date(" + giftItems[i].CreateTime + ",'%Y-%m-%d %h:%i:%s')");
                //}            
            }

            cmd.CommandText = itemString;
            cmd.CommandType = System.Data.CommandType.Text;             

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

    public class QueryUpdateCultivateGift : AbstractDBQuery
    {
        ulong uid;
        int buyState;
        string rewards;
        public QueryUpdateCultivateGift(ulong uid, int buyState, string rewards)
        {
            this.uid = uid;
            this.buyState = buyState;
            this.rewards = rewards;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `cultivate_gift` SET buyState = @buyState, rewards = @rewards WHERE uid=@uid;";
            cmd.Parameters.AddWithValue("@buyState", buyState);
            cmd.Parameters.AddWithValue("@rewards", rewards);
            cmd.Parameters.AddWithValue("@uid", uid);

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

    public class QueryLoadpettyGiftItems : AbstractDBQuery
    {
        private int pcUid;
        public DbRegularGiftInfo Gift = new DbRegularGiftInfo((int)RechargeGiftType.PettyMoney);

        public QueryLoadpettyGiftItems(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();
          
            cmd.CommandText = "SELECT giftId, type, buyState, createTime, refreshTime, curFlag FROM petty_gift WHERE pcUid = @pcUid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    int type = reader.GetInt32(1);
                    int buyState = reader.GetInt32(2);
                    DateTime createTime = reader.GetDateTime(3);
                    DateTime refreshTime = reader.GetDateTime(4);
                    int curFlag = reader.GetInt32(5);             

                    Gift.AddItem(new DbPettyGiftItem(){Id = id, Type = type, BuyState = buyState, CreateTime = createTime, RefreshTime = refreshTime, CurFlag = curFlag });         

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

    public class QueryUpdatePettyGiftBuyInfo : AbstractDBQuery
    {       
        int pcUid, giftId, buyState;
        string rewards;
        public QueryUpdatePettyGiftBuyInfo(int pcUid, int giftId, int buyState, string rewards)
        {
            this.pcUid = pcUid;
            this.giftId = giftId;
            this.buyState = buyState;
            this.rewards = rewards;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `petty_gift` SET buyState = @buyState, rewards = @rewards WHERE pcUid=@pcUid AND giftId=@giftId;";

            cmd.Parameters.AddWithValue("@buyState", buyState);          
            cmd.Parameters.AddWithValue("@rewards", rewards);
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@giftId", giftId);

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

    public class QueryUpdateSixRmbPettyGiftInfo : AbstractDBQuery
    {
        int pcUid, giftId, buyState,curFlag;
        DateTime createTime;
        string rewards;
        public QueryUpdateSixRmbPettyGiftInfo(int pcUid, int giftId, int buyState, DateTime createTime, string rewards, int curFlag)
        {
            this.pcUid = pcUid;
            this.giftId = giftId;
            this.buyState = buyState;
            this.createTime = createTime;
            this.rewards = rewards;
            this.curFlag = curFlag;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `petty_gift` SET buyState = @buyState, createTime = @createTime, rewards = @rewards, curFlag = @curFlag WHERE pcUid=@pcUid AND giftId=@giftId;";

            cmd.Parameters.AddWithValue("@buyState", buyState);
            cmd.Parameters.AddWithValue("@createTime", createTime);
            cmd.Parameters.AddWithValue("@rewards", rewards);
            cmd.Parameters.AddWithValue("@curFlag", curFlag);
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@giftId", giftId);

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

    public class QueryInsertPettyGift : AbstractDBQuery
    {    
        private int pcUid, giftId, type, curFlag;
        private DateTime createTime, refreshTime;    

        public QueryInsertPettyGift(int pcUid, int giftId, int type, DateTime createTime, DateTime refreshTime, int curFlag)
        {
            this.pcUid = pcUid;
            this.giftId = giftId;
            this.type = type;
            this.createTime = createTime;
            this.refreshTime = refreshTime;
            this.curFlag = curFlag;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `petty_gift` (`pcUid`, `giftId`, `type`,`createTime`,`refreshTime`,`curFlag`) VALUES (@pcUid,@giftId,@type,@createTime,@refreshTime,@curFlag);";
            cmd.CommandType = System.Data.CommandType.Text;         
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@giftId", giftId);
            cmd.Parameters.AddWithValue("@type", type);      
            cmd.Parameters.AddWithValue("@createTime", createTime);
            cmd.Parameters.AddWithValue("@refreshTime", refreshTime);
            cmd.Parameters.AddWithValue("@curFlag", curFlag);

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

    public class QueryUpdatePettyGiftRefershTime : AbstractDBQuery
    {
        int pcUid, giftId, buyState, curFlag;
        DateTime refreshTime;

        public QueryUpdatePettyGiftRefershTime(int pcUid, int giftId, int buyState, DateTime refreshTime, int curFlag)
        {
            this.pcUid = pcUid;
            this.giftId = giftId;
            this.buyState = buyState;
            this.refreshTime = refreshTime;
            this.curFlag = curFlag;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `petty_gift` SET buyState = @buyState, refreshTime = @refreshTime, curFlag = @curFlag WHERE pcUid=@pcUid AND giftId=@giftId;";

            cmd.Parameters.AddWithValue("@buyState", buyState);
            cmd.Parameters.AddWithValue("@refreshTime", refreshTime);
            cmd.Parameters.AddWithValue("@curFlag", curFlag);
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@giftId", giftId);          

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

    public class QueryUpdateRefreshNewPettyGift : AbstractDBQuery
    {
        int pcUid, giftId, buyState, curFlag;
        DateTime refreshTime;
        string rewards;

        public QueryUpdateRefreshNewPettyGift(int pcUid, int giftId, int buyState, DateTime refreshTime, string rewards, int curFlag)
        {
            this.pcUid = pcUid;
            this.giftId = giftId;
            this.buyState = buyState;
            this.refreshTime = refreshTime;
            this.rewards = rewards;
            this.curFlag = curFlag;         
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `petty_gift` SET buyState = @buyState, refreshTime = @refreshTime, rewards = @rewards, curFlag = @curFlag WHERE pcUid=@pcUid AND giftId=@giftId;";

            cmd.Parameters.AddWithValue("@buyState", buyState);
            cmd.Parameters.AddWithValue("@refreshTime", refreshTime);
            cmd.Parameters.AddWithValue("@rewards", rewards);
            cmd.Parameters.AddWithValue("@curFlag", curFlag);
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@giftId", giftId);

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

    #region 角色七日奖励
    public class QueryLoadHeroDaysRewards : AbstractDBQuery
    {
        private int uid;
        public Dictionary<int, HeroDaysRewardsInfo> List = new Dictionary<int, HeroDaysRewardsInfo>();

        public QueryLoadHeroDaysRewards(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 0;
            cmd.CommandText = "SELECT period, rewards, heroGetTime FROM hero_days_rewards WHERE uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    HeroDaysRewardsInfo info = new HeroDaysRewardsInfo()
                    {
                        Period = reader.GetInt32(0),
                        Rewards = reader.GetString(1),
                        HeroGetTime = reader.GetDateTime(2)
                    };
                    List.Add(info.Period, info);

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

    public class QueryInsertHeroDaysRewardsInfo : AbstractDBQuery
    {
        private int uid, period;
        private DateTime heroGetTime;

        public QueryInsertHeroDaysRewardsInfo(int uid, int period, DateTime heroGetTime)
        {
            this.uid = uid;
            this.period = period;
            this.heroGetTime = heroGetTime;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `hero_days_rewards` (`uid`, `period`, `heroGetTime`) VALUES (@uid,@period,@heroGetTime);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@heroGetTime", heroGetTime);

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

    public class QueryUpdateHeroDaysRewardsGotRewardsInfo : AbstractDBQuery
    {
        private int uid, period;
        private string gotRewards;
        public QueryUpdateHeroDaysRewardsGotRewardsInfo(int uid, int period, string gotRewards)
        {
            this.uid = uid;
            this.period = period;
            this.gotRewards = gotRewards;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `hero_days_rewards` SET rewards = @rewards WHERE uid=@uid AND period=@period;";

            cmd.Parameters.AddWithValue("@rewards", gotRewards);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);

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
    #endregion

    #region 每日充值
    public class QueryLoadDailyRecharge : AbstractDBQuery
    {
        private int uid;
        public Dictionary<int, DailyRechargeInfo> List = new Dictionary<int, DailyRechargeInfo>();

        public QueryLoadDailyRecharge(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 0;
            cmd.CommandText = "SELECT period, ids, getStates FROM daily_recharge WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DailyRechargeInfo info = new DailyRechargeInfo()
                    {
                        Period = reader.GetInt32(0),
                        Ids = reader.GetString(1),
                        GetStates = reader.GetString(2)
                    };
                    List.Add(info.Period, info);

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
   
    public class QueryInsertDailyRechargeInfo : AbstractDBQuery
    {
        private int uid, period;
        private string ids;

        public QueryInsertDailyRechargeInfo(int uid, int period, string ids)
        {
            this.uid = uid;
            this.period = period;
            this.ids = ids;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `daily_recharge` (`uid`, `period`, `ids`) VALUES (@uid,@period,@ids);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@ids", ids);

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

    public class QueryUpdateDailyRechargeBuyInfo : AbstractDBQuery
    {
        private int uid, period;
        private string ids;
        public QueryUpdateDailyRechargeBuyInfo(int uid, int period, string ids)
        {
            this.uid = uid;
            this.period = period;
            this.ids = ids;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `daily_recharge` SET ids = @ids WHERE uid=@uid AND period=@period;";

            cmd.Parameters.AddWithValue("@ids", ids);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);     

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

    public class QueryUpdateDailyRechargeGetRewardInfo : AbstractDBQuery
    {
        private int uid, period;
        private string getStates;
        public QueryUpdateDailyRechargeGetRewardInfo(int uid, int period, string getStates)
        {
            this.uid = uid;
            this.period = period;
            this.getStates = getStates;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `daily_recharge` SET getStates = @getStates WHERE uid=@uid AND period=@period;";

            cmd.Parameters.AddWithValue("@getStates", getStates);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);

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
    #endregion

    #region 新服促销
    public class QueryLoadNewServerPromotion : AbstractDBQuery
    {
        private int uid;
        public Dictionary<int, NewServerPromotionInfo> List = new Dictionary<int, NewServerPromotionInfo>();

        public QueryLoadNewServerPromotion(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 0;
            cmd.CommandText = "SELECT period, ids, getStates FROM new_server_promotion WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    NewServerPromotionInfo info = new NewServerPromotionInfo()
                    {
                        Period = reader.GetInt32(0),
                        Ids = reader.GetString(1),
                        GetStates = reader.GetString(2)
                    };
                    List.Add(info.Period, info);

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

    public class QueryInsertNewServerPromotionInfo : AbstractDBQuery
    {
        private int uid, period;
        private string ids;

        public QueryInsertNewServerPromotionInfo(int uid, int period, string ids)
        {
            this.uid = uid;
            this.period = period;
            this.ids = ids;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `new_server_promotion` (`uid`, `period`, `ids`) VALUES (@uid,@period,@ids);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@ids", ids);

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

    public class QueryUpdateNewServerPromotionBuyInfo : AbstractDBQuery
    {
        private int uid, period;
        private string ids;
        public QueryUpdateNewServerPromotionBuyInfo(int uid, int period, string ids)
        {
            this.uid = uid;
            this.period = period;
            this.ids = ids;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `new_server_promotion` SET ids = @ids WHERE uid=@uid AND period=@period;";

            cmd.Parameters.AddWithValue("@ids", ids);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);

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

    public class QueryUpdateNewServerPromotionGetRewardInfo : AbstractDBQuery
    {
        private int uid, period;
        private string getStates;
        public QueryUpdateNewServerPromotionGetRewardInfo(int uid, int period, string getStates)
        {
            this.uid = uid;
            this.period = period;
            this.getStates = getStates;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `new_server_promotion` SET getStates = @getStates WHERE uid=@uid AND period=@period;";

            cmd.Parameters.AddWithValue("@getStates", getStates);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);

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
    #endregion

    #region 幸运翻翻乐
    public class QueryLoadLuckyFlipCard : AbstractDBQuery
    {
        private int uid;
        public Dictionary<int, LuckyFlipCardInfo> List = new Dictionary<int, LuckyFlipCardInfo>();

        public QueryLoadLuckyFlipCard(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 0;
            cmd.CommandText = "SELECT period, rechargeIds, randRewards, cumulateRewards, round FROM lucky_flip_card WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    LuckyFlipCardInfo info = new LuckyFlipCardInfo();
                    info.Period = reader.GetInt32(0);
                    string rechargeIds = reader.GetString(1);
                    string[] rechargeIdList = StringSplit.GetArray("|", rechargeIds);
                    foreach (var item in rechargeIdList)
                    {
                        info.RechargeIdList.Add(int.Parse(item));
                    }              
                    string randRewards = reader.GetString(2);
                    string[] randRewardList = StringSplit.GetArray("|", randRewards);
                    foreach (var item in randRewardList)
                    {
                        info.RandRewardList.Add(int.Parse(item));
                    }
                    string cumulateRewards = reader.GetString(3);
                    string[] cumulateRewardList = StringSplit.GetArray("|", cumulateRewards);
                    foreach (var item in cumulateRewardList)
                    {
                        info.CumulateRewardList.Add(int.Parse(item));
                    }
                    info.Round = reader.GetInt32(4);
                    List.Add(info.Period, info);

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

    public class QueryInsertLuckyFlipCardInfo : AbstractDBQuery
    {
        private int uid, period;
        private List<int> rechargeIdList = new List<int>();

        public QueryInsertLuckyFlipCardInfo(int uid, int period, List<int> rechargeIdList)
        {
            this.uid = uid;
            this.period = period;
            if (rechargeIdList != null)
            {
                this.rechargeIdList = rechargeIdList;
            }
        }

        public override bool Execute()
        {
            string rechargeIds = string.Empty;
            if (rechargeIdList.Count > 0)
            {
                rechargeIds = string.Join("|", rechargeIdList);
            }
            cmd.CommandText = "INSERT INTO `lucky_flip_card` (`uid`, `period`, `rechargeIds`) VALUES (@uid,@period,@rechargeIds);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@rechargeIds", rechargeIds);          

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

    public class QueryUpdatLuckyFlipCardRechargeInfo : AbstractDBQuery
    {
        private int uid, period;
        private List<int> rechargeIdList = new List<int>();
        public QueryUpdatLuckyFlipCardRechargeInfo(int uid, int period, List<int> rechargeIdList)
        {
            this.uid = uid;
            this.period = period;
            if (rechargeIdList != null)
            {
                this.rechargeIdList = rechargeIdList;
            }
        }

        public override bool Execute()
        {
            string rechargeIds = string.Empty;
            if (rechargeIdList.Count > 0)
            {
                rechargeIds = string.Join("|", rechargeIdList);
            }
            cmd.CommandText = @"UPDATE `lucky_flip_card` SET rechargeIds = @rechargeIds WHERE uid=@uid AND period=@period;";

            cmd.Parameters.AddWithValue("@rechargeIds", rechargeIds);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);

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

    public class QueryUpdatLuckyFlipCardGetRewardInfo : AbstractDBQuery
    {
        private int uid, period, round;
        private List<int> rechargeIdList = new List<int>();
        private List<int> randRewardList = new List<int>();
        public QueryUpdatLuckyFlipCardGetRewardInfo(int uid, int period, List<int> rechargeIdList, List<int> randRewardList, int round)
        {
            this.uid = uid;
            this.period = period;
            if (rechargeIdList != null)
            {
                this.rechargeIdList = rechargeIdList;
            }
            if (randRewardList != null)
            {
                this.randRewardList = randRewardList;
            }
            this.round = round;
        }

        public override bool Execute()
        {
            string rechargeIds = string.Empty;
            if (rechargeIdList.Count > 0)
            {
                rechargeIds = string.Join("|", rechargeIdList);
            }
            string randRewards = string.Empty;
            if (randRewardList.Count > 0)
            {
                randRewards = string.Join("|", randRewardList);
            }
            cmd.CommandText = @"UPDATE `lucky_flip_card` SET rechargeIds = @rechargeIds, randRewards = @randRewards, round = @round WHERE uid=@uid AND period=@period;";

            cmd.Parameters.AddWithValue("@rechargeIds", rechargeIds);
            cmd.Parameters.AddWithValue("@randRewards", randRewards);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@round", round);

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

    public class QueryUpdatLuckyFlipCardCumulateReward : AbstractDBQuery
    {
        private int uid, period;
        private List<int> cumulateRewardList = new List<int>();
        public QueryUpdatLuckyFlipCardCumulateReward(int uid, int period, List<int> cumulateRewardList)
        {
            this.uid = uid;
            this.period = period;
            if (cumulateRewardList != null)
            {
                this.cumulateRewardList = cumulateRewardList;
            }         
        }

        public override bool Execute()
        {          
            string cumulateRewards = string.Empty;
            if (cumulateRewardList.Count > 0)
            {
                cumulateRewards = string.Join("|", cumulateRewardList);
            }
            cmd.CommandText = @"UPDATE `lucky_flip_card` SET cumulateRewards = @cumulateRewards WHERE uid=@uid AND period=@period;";

            cmd.Parameters.AddWithValue("@cumulateRewards", cumulateRewards);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);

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
    #endregion

    #region 海岛登高礼包
    public class QueryLoadIslandHighGiftInfo : AbstractDBQuery
    {
        private int uid;
        public List<IslandHighGiftInfo> InfoList = new List<IslandHighGiftInfo>();
        private IslandHighGiftInfo info;

        public QueryLoadIslandHighGiftInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 0;
            cmd.CommandText = "SELECT subType, rechargeIds FROM island_high_gift WHERE uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    info = new IslandHighGiftInfo();
                    info.SubType = reader.GetInt32(0);
                    string rechargeIds = reader.GetString(1);
                    string[] rechargeIdList = StringSplit.GetArray("|", rechargeIds);
                    foreach (var item in rechargeIdList)
                    {
                        info.RechargeIdList.Add(int.Parse(item));
                    }
                    InfoList.Add(info);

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

    public class QueryUpdateIslandHighGiftInfo : AbstractDBQuery
    {
        private int uid, subType;
        private List<int> rechargeIdList = new List<int>();
        public QueryUpdateIslandHighGiftInfo(int uid, int subType, List<int> rechargeIdList)
        {
            this.uid = uid;
            this.subType = subType;
            if (rechargeIdList != null)
            {
                this.rechargeIdList = rechargeIdList;
            }
        }

        public override bool Execute()
        {
            string rechargeIds = string.Empty;
            if (rechargeIdList.Count > 0)
            {
                rechargeIds = string.Join("|", rechargeIdList);
            }
            else
            {
                rechargeIds = "";
            }
            cmd.CommandText = @"UPDATE `island_high_gift` SET rechargeIds = @rechargeIds WHERE uid=@uid AND subType=@subType;";

            cmd.Parameters.AddWithValue("@rechargeIds", rechargeIds);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@subType", subType);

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

    public class QueryClearIslandHighGiftInfo : AbstractDBQuery
    {
        private int subType;
        public QueryClearIslandHighGiftInfo(int subType)
        {
            this.subType = subType;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `island_high_gift` SET `rechargeIds`='' WHERE `uid`>0 AND subType=@subType;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@subType", subType);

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

    public class QueryInsertIslandHighGiftInfo : AbstractDBQuery
    {
        private int uid, subType;
        private List<int> rechargeIdList = new List<int>();

        public QueryInsertIslandHighGiftInfo(int uid, int subType, List<int> rechargeIdList)
        {
            this.uid = uid;
            this.subType = subType;
            if (rechargeIdList != null)
            {
                this.rechargeIdList = rechargeIdList;
            }
        }

        public override bool Execute()
        {
            string rechargeIds = string.Empty;
            if (rechargeIdList.Count > 0)
            {
                rechargeIds = string.Join("|", rechargeIdList);
            }
            cmd.CommandText = "INSERT INTO `island_high_gift` (`uid`, `subType`, `rechargeIds`) VALUES (@uid,@subType,@rechargeIds);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@subType", subType);
            cmd.Parameters.AddWithValue("@rechargeIds", rechargeIds);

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
    #endregion

    #region 夺宝翻翻乐
    public class QueryLoadTreasureFlipCard : AbstractDBQuery
    {
        private int uid;
        public Dictionary<int, TreasureFlipCardInfo> List = new Dictionary<int, TreasureFlipCardInfo>();

        public QueryLoadTreasureFlipCard(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 0;
            cmd.CommandText = "SELECT period, rechargeIds, randRewards, cumulateRewards, round, flipCardNum FROM treasure_flip_card WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    TreasureFlipCardInfo info = new TreasureFlipCardInfo();
                    info.Period = reader.GetInt32(0);
                    string rechargeIds = reader.GetString(1);
                    string[] rechargeIdList = StringSplit.GetArray("|", rechargeIds);
                    foreach (var item in rechargeIdList)
                    {
                        info.RechargeIdList.Add(int.Parse(item));
                    }
                    string randRewards = reader.GetString(2);
                    string[] randRewardList = StringSplit.GetArray("|", randRewards);
                    foreach (var item in randRewardList)
                    {
                        info.RandRewardList.Add(int.Parse(item));
                    }
                    string cumulateRewards = reader.GetString(3);
                    string[] cumulateRewardList = StringSplit.GetArray("|", cumulateRewards);
                    foreach (var item in cumulateRewardList)
                    {
                        info.CumulateRewardList.Add(int.Parse(item));
                    }
                    info.Round = reader.GetInt32(4);
                    info.FlipCardNum = reader.GetInt32(5);
                    List.Add(info.Period, info);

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

    public class QueryInsertTreasureFlipCardInfo : AbstractDBQuery
    {
        private int uid, period, round;
        private List<int> rechargeIdList = new List<int>();

        public QueryInsertTreasureFlipCardInfo(int uid, int period, List<int> rechargeIdList, int round)
        {
            this.uid = uid;
            this.period = period;
            if (rechargeIdList != null)
            {
                this.rechargeIdList = rechargeIdList;
            }
            this.round = round;
        }

        public override bool Execute()
        {
            string rechargeIds = string.Empty;
            if (rechargeIdList.Count > 0)
            {
                rechargeIds = string.Join("|", rechargeIdList);
            }
            cmd.CommandText = "INSERT INTO `treasure_flip_card` (`uid`, `period`, `rechargeIds`, `round`) VALUES (@uid,@period,@rechargeIds,@round);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@rechargeIds", rechargeIds);
            cmd.Parameters.AddWithValue("@round", round);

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

    public class QueryUpdateTreasureFlipCardRechargeInfo : AbstractDBQuery
    {
        private int uid, period;
        private List<int> rechargeIdList = new List<int>();
        public QueryUpdateTreasureFlipCardRechargeInfo(int uid, int period, List<int> rechargeIdList)
        {
            this.uid = uid;
            this.period = period;
            if (rechargeIdList != null)
            {
                this.rechargeIdList = rechargeIdList;
            }
        }

        public override bool Execute()
        {
            string rechargeIds = string.Empty;
            if (rechargeIdList.Count > 0)
            {
                rechargeIds = string.Join("|", rechargeIdList);
            }
            cmd.CommandText = @"UPDATE `treasure_flip_card` SET rechargeIds = @rechargeIds WHERE uid=@uid AND period=@period;";

            cmd.Parameters.AddWithValue("@rechargeIds", rechargeIds);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);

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

    public class QueryUpdateTreasureFlipCardGetRewardInfo : AbstractDBQuery
    {
        private int uid, period, round, flipCardNum;
        private List<int> rechargeIdList = new List<int>();
        private List<int> randRewardList = new List<int>();
        public QueryUpdateTreasureFlipCardGetRewardInfo(int uid, int period, List<int> rechargeIdList, List<int> randRewardList, int round, int flipCardNum)
        {
            this.uid = uid;
            this.period = period;
            if (rechargeIdList != null)
            {
                this.rechargeIdList = rechargeIdList;
            }
            if (randRewardList != null)
            {
                this.randRewardList = randRewardList;
            }
            this.round = round;
            this.flipCardNum = flipCardNum;
        }

        public override bool Execute()
        {
            string rechargeIds = string.Empty;
            if (rechargeIdList.Count > 0)
            {
                rechargeIds = string.Join("|", rechargeIdList);
            }
            string randRewards = string.Empty;
            if (randRewardList.Count > 0)
            {
                randRewards = string.Join("|", randRewardList);
            }
            cmd.CommandText = @"UPDATE `treasure_flip_card` SET rechargeIds = @rechargeIds, randRewards = @randRewards, round = @round, flipCardNum = @flipCardNum WHERE uid=@uid AND period=@period;";

            cmd.Parameters.AddWithValue("@rechargeIds", rechargeIds);
            cmd.Parameters.AddWithValue("@randRewards", randRewards);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@round", round);
            cmd.Parameters.AddWithValue("@flipCardNum", flipCardNum);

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

    public class QueryUpdateTreasureFlipCardCumulateReward : AbstractDBQuery
    {
        private int uid, period;
        private List<int> cumulateRewardList = new List<int>();
        public QueryUpdateTreasureFlipCardCumulateReward(int uid, int period, List<int> cumulateRewardList)
        {
            this.uid = uid;
            this.period = period;
            if (cumulateRewardList != null)
            {
                this.cumulateRewardList = cumulateRewardList;
            }
        }

        public override bool Execute()
        {
            string cumulateRewards = string.Empty;
            if (cumulateRewardList.Count > 0)
            {
                cumulateRewards = string.Join("|", cumulateRewardList);
            }
            cmd.CommandText = @"UPDATE `treasure_flip_card` SET cumulateRewards = @cumulateRewards WHERE uid=@uid AND period=@period;";

            cmd.Parameters.AddWithValue("@cumulateRewards", cumulateRewards);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);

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
    #endregion
}
