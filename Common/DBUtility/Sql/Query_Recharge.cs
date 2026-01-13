using CommonUtility;
using ServerModels.Recharge;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryGetMaxRechargeHistoryId : AbstractDBQuery
    {
        public long HistoryId { get; set; }
        private int mainId { get; set; }
        public QueryGetMaxRechargeHistoryId(int mainId)
        {
            this.mainId = mainId;
        }
        public override bool Execute()
        {
            m_result = -1;
            cmd.CommandText = $"SELECT Max(orderId) FROM `recharge_history` WHERE orderId LIKE '{mainId}%';";
            cmd.CommandType = System.Data.CommandType.Text;
            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    if (!reader.IsDBNull(0))
                    {
                        HistoryId = reader.GetInt64(0);
                    }
                }
            }
            catch (Exception e)
            {
                m_result = -2;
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
    //public class QueryGetMaxVWallHistoryId : AbstractDBQuery
    //{
    //    public long HistoryId { get; set; }

    //    public override bool Execute()
    //    {
    //        m_result = -1;
    //        cmd.CommandText = "SELECT Max(orderId) FROM `vmail_recharge_order`;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        try
    //        {
    //            reader = cmd.ExecuteReader();
    //            if (reader.Read())
    //            {
    //                if (!reader.IsDBNull(0))
    //                {
    //                    HistoryId = reader.GetInt64(0);
    //                }
    //            }
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = -2;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //            if (reader != null)
    //            {
    //                reader.Close();
    //            }
    //            //conn.Close();
    //        }
    //        return true;
    //    }
    //}
    public class QueryInsterNewOrderId : AbstractDBQuery
    {
        long orderId { get; set; }
        int pcUid { get; set; }
        string time { get; set; }
        int giftId { get; set; }
        int payMode { get; set; }
        public QueryInsterNewOrderId(long orderId, int pcUid, int giftId, DateTime time, int payMode)
        {
            this.pcUid = pcUid;
            this.orderId = orderId;
            this.giftId = giftId;
            this.time = time.ToString(CommonConst.DATETIME_F_TO_STRING);
            this.payMode = payMode;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `recharge_history` (`orderId`,`uid`,`productId`,`createTime`,`payMode`) VALUES (@orderId,@pcUid,@giftId,@time,@payMode);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@orderId", orderId);
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@giftId", giftId);
            cmd.Parameters.AddWithValue("@time", time);
            cmd.Parameters.AddWithValue("@payMode", payMode);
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

    public class QueryMakeOrderInfo : AbstractDBQuery
    {
        long orderId { get; set; }
    
        float money { get; set; }
        int way { get; set; }

        string orderInfo = string.Empty;

        string time = string.Empty;
        int payMode { get; set; }
        public QueryMakeOrderInfo(long orderId, string orderInfo, DateTime time, float money, int way, int payMode)
        {
            this.orderId = orderId;
            this.orderInfo = orderInfo;
            this.money = money;
            this.time = time.ToString(CommonConst.DATETIME_F_TO_STRING);
            this.way = way;
            this.payMode = payMode;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `recharge_history` SET `orderInfo`= @orderInfo,`money`= @money,`makeTime`= @time,`way`= @way,`payMode`= @payMode,`makeState`=1 WHERE `orderId`=@orderId AND `makeState`=0;";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@orderId", orderId);
            cmd.Parameters.AddWithValue("@orderInfo", orderInfo);
            cmd.Parameters.AddWithValue("@money", money);
            cmd.Parameters.AddWithValue("@time", time);
            cmd.Parameters.AddWithValue("@way", way);
            cmd.Parameters.AddWithValue("@payMode", payMode);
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
            //finally
            //{
            //   //conn.Close();
            //}
            return true;
        }
    }

    public class QueryChangeRechargeGetRewardState : AbstractDBQuery
    {
        long orderId { get; set; }
        string time = string.Empty;
        public QueryChangeRechargeGetRewardState(long orderId, DateTime time)
        {
            this.orderId = orderId;
            this.time = time.ToString(CommonConst.DATETIME_F_TO_STRING);
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `recharge_history` SET `getTime`= @time,`getState`=1 WHERE `orderId`=@orderId AND `getState`=0;";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@orderId", orderId);
            cmd.Parameters.AddWithValue("@time", time);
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
            //finally
            //{
            //   //conn.Close();
            //}
            return true;
        }
    }

    public class QueryGetRechargeManager : AbstractDBQuery
    {
        public List<RechargeHistoryItem> historys = new List<RechargeHistoryItem>();
        public int Total { get; set; }
        public int Current { get; set; }
        public int Daily { get; set; }
        public float Money { get; set; }
        public float Pice { get; set; }
        public int First { get; set; }

        public int MonthCardTime { get; set; }
        public int MonthCardState { get; set; }
        public int SuperMonthCardTime { get; set; }
        public int SuperMonthCardState { get; set; }
        public int SeasonCardTime { get; set; }
        public int SeasonCardState { get; set; }
        public int WeekCardStart { get; set; }
        public int WeekCardEnd { get; set; }

        public int GrowthFund { get; set; }
        public int AccumulateOnceMaxMoney { get; set; }
        public int LastCommonRechargeTime { get; set; }

        public string AccumulateRechargeRewards { get; set; }
        public int PayCount { get; set; }

        public int NewRechargeGiftScore { get; set; }
        public string NewRechargeGiftRewards { get; set; }

        int pcUid;
        public QueryGetRechargeManager(int pcUid)
        {
            this.pcUid = pcUid;
        }
        public override bool Execute()
        {

            cmd.CommandText = @"SELECT first,accumulate_total,accumulate_current,accumulate_daily,
                                        monthCardTime,monthCardState,superMonthCardTime,superMonthCardState,seasonCardTime,
                                        seasonCardState,weekCardStart,weekCardEnd,growthFund,accumulateOnceMaxMoney,lastCommonRechargeTime,accumulate_price,accumulateRechargeRewards,accumulate_money,payCount
                                        accumulateRechargeRewards,newGiftScore,newGiftRewards
                                        FROM recharge WHERE pc_uid = @pcUid;
                                 SELECT orderId,productId,money,makeTime,way,orderInfo,payCurrency,payMode FROM recharge_history 
                                        WHERE uid = @pcUid AND makeState = 1 AND getState = 0 AND isDelete = 0 ORDER BY `makeTime`;
                                 SELECT orderId,productId,money,makeTime,way,`num`,payCurrency FROM vmail_recharge_order 
                                        WHERE uid = @pcUid AND makeState = 0 ORDER BY `makeTime`;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            try
            {
                reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    First = reader.GetInt32(0);
                    Total = reader.GetInt32(1);
                    Current = reader.GetInt32(2);
                    Daily = reader.GetInt32(3);
                    MonthCardTime = reader.GetInt32(4);
                    MonthCardState = reader.GetInt32(5);
                    SuperMonthCardTime = reader.GetInt32(6);
                    SuperMonthCardState = reader.GetInt32(7);
                    SeasonCardTime = reader.GetInt32(8);
                    SeasonCardState = reader.GetInt32(9);
                    WeekCardStart = reader.GetInt32(10);
                    WeekCardEnd = reader.GetInt32(11);
                    GrowthFund = reader.GetInt16(12);
                    AccumulateOnceMaxMoney = reader.GetInt32(13);
                    LastCommonRechargeTime = reader.GetInt32(14);
                    Pice = reader.GetFloat(15);
                    AccumulateRechargeRewards = reader.GetString(16);
                    Money = reader.GetFloat(17);
                    PayCount = reader.GetInt32(18);
                    NewRechargeGiftScore = reader.GetInt32(19);
                    NewRechargeGiftRewards = reader.GetString(20);
                }

                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        RechargeHistoryItem info = new RechargeHistoryItem();
                        info.OrderId = reader.GetInt64(0);
                        info.ProductId = reader.GetInt32(1);
                        info.Money = reader.GetFloat(2);
                        info.Time = reader.GetString(3);
                        info.Way = reader.GetInt32(4);
                        info.OrderInfo = reader.GetString(5);
                        info.PayCurrency = reader.GetString(6);
                        info.Num = 1;
                        info.PayMode = reader.GetInt32(7);
                        historys.Add(info);
                    }
                }

                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        RechargeHistoryItem info = new RechargeHistoryItem();
                        info.OrderId = reader.GetInt64(0);
                        info.ProductId = reader.GetInt32(1);
                        info.Money = reader.GetFloat(2);
                        info.Time = reader.GetString(3);
                        info.Way = reader.GetInt32(4);
                        info.OrderInfo = info.OrderId.ToString();
                        info.Num = reader.GetInt32(5);
                        info.PayCurrency = reader.GetString(6);
                        historys.Add(info);
                    }
                }
            }
            catch (Exception e)
            {
                m_result = null;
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

    }

    public class QueryGetMakeRechargeList : AbstractDBQuery
    {
        public Dictionary<long, RepairOrderInfo> historys = new Dictionary<long, RepairOrderInfo>();

        //int pcUid;
        //int num;
        //public QueryGetMakeRechargeList(int pcUid, int page, int num)
        //{
        //    this.pcUid = pcUid;
        //    this.Page = page;
        //    this.num = num;
        //}
        public override bool Execute()
        {
            cmd.CommandText = @"SELECT orderId, uid, productId FROM `recharge_history` WHERE makeState = 0 AND getState = 0 ;";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    RepairOrderInfo info = new RepairOrderInfo();
                    long OrderId = reader.GetInt64(0);
                    info.Uid = reader.GetInt32(1);
                    info.Gift = reader.GetInt32(2);
                    historys.Add(OrderId, info);
                }
            }
            catch (Exception e)
            {
                m_result = null;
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
    }


    public class QueryMakeOrderId : AbstractDBQuery
    {
        int pcUid { get; set; }
        int productId { get; set; }
        string orderId { get; set; }
        string time { get; set; }
        float money { get; set; }
        int way { get; set; }
        public QueryMakeOrderId(int pcUid, string orderId, DateTime time, int productId, float money, int way)
        {
            this.pcUid = pcUid;
            this.orderId = orderId;
            this.productId = productId;
            this.money = money;
            this.time = time.ToString(CommonConst.DATETIME_F_TO_STRING);
            this.way = way;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `recharge_history` (`pc_uid`, `order_id`,`product_id`,`make_state`,`make_time`,`money`,`way`) VALUES (@pcUid, @orderId,@productId, 1, @time,@money,@way) ON DUPLICATE KEY UPDATE `make_state` = 1, `make_time` = @time,`product_id`=@productId,`money`=@money,`way`=@way;";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@orderId", orderId);
            cmd.Parameters.AddWithValue("@productId", productId);
            cmd.Parameters.AddWithValue("@time", time);
            cmd.Parameters.AddWithValue("@money", money);
            cmd.Parameters.AddWithValue("@way", way);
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
            //finally
            //{
            //   //conn.Close();
            //}
            return true;
        }

    }

    public class QueryGetRechargeHistory : AbstractDBQuery
    {
        public List<RechargeHistoryItem> historys = new List<RechargeHistoryItem>();
        public int TotalCount { get; set; }
        public int Page { get; set; }

        int pcUid;
        int num;
        public QueryGetRechargeHistory(int pcUid, int page, int num)
        {
            this.pcUid = pcUid;
            this.Page = page;
            this.num = num;
        }
        public override bool Execute()
        {
            int start = Page * num;

            cmd.CommandText = @"SELECT COUNT(orderId) FROM `recharge_history` WHERE uid = @pcUid AND isDelete = 0 AND (orderInfo NOT LIKE 'rechargeToken%' AND orderInfo NOT LIKE 'activateItem%') ;
                                    SELECT orderId, money, makeState, makeTime, orderInfo FROM `recharge_history` WHERE uid = @pcUid AND isDelete = 0 AND (orderInfo NOT LIKE 'rechargeToken%' AND orderInfo NOT LIKE 'activateItem%') ORDER BY `makeTime` DESC LIMIT @start,@num;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@start", start);
            cmd.Parameters.AddWithValue("@num", num);

            try
            {
                reader = cmd.ExecuteReader();

                if (reader.Read() == true)
                {
                    TotalCount = reader.GetInt32(0);
                }

                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        RechargeHistoryItem info = new RechargeHistoryItem();
                        info.OrderId = reader.GetInt64(0);
                        info.Money = reader.GetFloat(1);
                        info.State = reader.GetInt32(2);
                        info.Time = reader.GetString(3);
                        info.OrderInfo = reader.GetString(4);
                        historys.Add(info);
                    }
                }
            }
            catch (Exception e)
            {
                m_result = null;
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
    }

    public class QueryUpdateRechargeProducts : AbstractDBQuery
    {
        int pcUid { get; set; }
        int total { get; set; }
        int current { get; set; }
        int daily { get; set; }
        int accumulateOnceMaxMoney { get; set; }
        float accumulatePrice { get; set; }
        float accumulateMoney { get; set; }
        int payCount { get; set; }

        int newGiftScore { get; set; }
        public QueryUpdateRechargeProducts(int pcUid, int total, int current, int daily, int accumulateOnceMaxMoney, float accumulatePrice, float accumulateMoney, int payCount, int newGiftScore)
        {
            this.pcUid = pcUid;
            this.total = total;
            this.current = current;
            this.daily = daily;
            this.accumulateOnceMaxMoney = accumulateOnceMaxMoney;
            this.accumulatePrice = accumulatePrice;
            this.accumulateMoney = accumulateMoney;
            this.payCount = payCount;
            this.newGiftScore = newGiftScore;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `recharge` SET `accumulate_total`= @total,`accumulate_current`= @current,`accumulate_daily`= @daily,`accumulateOnceMaxMoney`=@accumulateOnceMaxMoney,`accumulate_price`=@accumulatePrice,`accumulate_money`=@accumulateMoney,`payCount`=@payCount,
                `newGiftScore`=@newGiftScore  WHERE `pc_uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@total", total);
            cmd.Parameters.AddWithValue("@current", current);
            cmd.Parameters.AddWithValue("@daily", daily);
            cmd.Parameters.AddWithValue("@accumulateOnceMaxMoney", accumulateOnceMaxMoney);
            cmd.Parameters.AddWithValue("@accumulatePrice", accumulatePrice);
            cmd.Parameters.AddWithValue("@accumulateMoney", accumulateMoney);
            cmd.Parameters.AddWithValue("@payCount", payCount);

            cmd.Parameters.AddWithValue("@newGiftScore", newGiftScore);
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
            //finally
            //{
            //   //conn.Close();
            //}
            return true;
        }

    }

    public class QueryUpdateFirstReward : AbstractDBQuery
    {
        int pcUid { get; set; }
        int first { get; set; }
        public QueryUpdateFirstReward(int pcUid, int first)
        {
            this.pcUid = pcUid;
            this.first = first;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `recharge` SET `first`= @first WHERE `pc_uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@first", first);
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


    public class QueryUpdateRechargeAccumulateOnceMaxMoney : AbstractDBQuery
    {
        int pcUid { get; set; }
        int accumulateOnceMaxMoney { get; set; }
        public QueryUpdateRechargeAccumulateOnceMaxMoney(int pcUid, int accumulateOnceMaxMoney)
        {
            this.pcUid = pcUid;
            this.accumulateOnceMaxMoney = accumulateOnceMaxMoney;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `recharge` SET `accumulateOnceMaxMoney`=@accumulateOnceMaxMoney WHERE `pc_uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@accumulateOnceMaxMoney", accumulateOnceMaxMoney);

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
            //finally
            //{
            //   //conn.Close();
            //}
            return true;
        }
    }

    public class QueryUpdateLastCommonRechargeTime : AbstractDBQuery
    {
        int pcUid { get; set; }
        int lastCommonRechargeTime { get; set; }
        public QueryUpdateLastCommonRechargeTime(int pcUid, int lastCommonRechargeTime)
        {
            this.pcUid = pcUid;
            this.lastCommonRechargeTime = lastCommonRechargeTime;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `recharge` SET `lastCommonRechargeTime`=@lastCommonRechargeTime WHERE `pc_uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@lastCommonRechargeTime", lastCommonRechargeTime);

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

    public class QueryDeleteRechargeHistory : AbstractDBQuery
    {
        int pcUid { get; set; }
        long orderId { get; set; }
        public QueryDeleteRechargeHistory(int pcUid, long orderId)
        {
            this.pcUid = pcUid;
            this.orderId = orderId;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `recharge_history` SET `isDelete`= 1 WHERE `uid`=@pcUid AND `orderId` = @orderId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@orderId", orderId);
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
            //finally
            //{
            //    conn.Close();
            //}
            return true;
        }
    }

    public class QueryLoadFirstOrderInfo : AbstractDBQuery
    {
        private int pcUid;
        public RechargeHistoryItem Info;

        public QueryLoadFirstOrderInfo(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"SELECT orderId,productId,money,createTime,orderInfo FROM recharge_history WHERE uid = @pcUid AND isDelete = 0 AND (orderInfo NOT LIKE 'rechargeToken%' AND orderInfo NOT LIKE 'activateItem%') ORDER BY `createTime` LIMIT 0,1;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);

            try
            {
                reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Info = new RechargeHistoryItem();
                    Info.OrderId = reader.GetInt64(0);
                    Info.ProductId = reader.GetInt32(1);
                    Info.Money = reader.GetFloat(2);
                    Info.Time = reader.GetString(3);                
                    Info.OrderInfo = reader.GetString(4);
                    m_result = 1;
                }
            }
            catch (Exception e)
            {
                m_result = null;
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
    }
}
