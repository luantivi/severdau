using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryLoadTimingRecommendGift : AbstractDBQuery
    {
        private int uid;
        private DateTime queryStartTime;
        private List<TimingGiftInfo> infos = new List<TimingGiftInfo>();
        public List<TimingGiftInfo> TimingGiftInfos => infos;

        public QueryLoadTimingRecommendGift(int uid, DateTime time)
        {
            this.uid = uid;
            queryStartTime = time;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT id, productId, actionId, timingGiftType, buyed, createTime, buyedTime FROM `timing_gift` WHERE uid = @uid ORDER BY createTime DESC LIMIT 10;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    TimingGiftInfo info = new TimingGiftInfo()
                    {
                        Id = reader.GetUInt64(0),
                        ProductId = reader.GetInt32(1),
                        ActionId = reader.GetInt32(2),
                        TimingGiftType = reader.GetInt32(3),
                        Buyed = reader.GetBoolean(4),
                        CreateTime = reader.GetDateTime(5),
                        BuyedTime = reader.GetDateTime(6),
                    };

                    infos.Add(info);
                }
                m_result = 1;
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

    }

    public class QueryInsertTimingGift : AbstractDBQuery
    {
        private int uid;
        private TimingGiftInfo giftInfo;

        public QueryInsertTimingGift(int uid, TimingGiftInfo info)
        {
            this.uid = uid;
            giftInfo = info;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"Insert into `timing_gift`(`uid`, `id`, `productId`,`actionId`, `timingGiftType`, `buyed`, `createTime`) VALUES (@uid, @id, @productId, @actionId,@timingGiftType,@buyed,@createTime);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@id", giftInfo.Id);
            cmd.Parameters.AddWithValue("@productId", giftInfo.ProductId);
            cmd.Parameters.AddWithValue("@actionId", giftInfo.ActionId);
            cmd.Parameters.AddWithValue("@timingGiftType", giftInfo.TimingGiftType);
            cmd.Parameters.AddWithValue("@buyed", giftInfo.Buyed);
            cmd.Parameters.AddWithValue("@createTime", giftInfo.CreateTime);

            try
            {
                m_result = cmd.ExecuteNonQuery();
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
    }

    public class QueryUpdateTimingGiftOnBuy : AbstractDBQuery
    {
        private int uid;
        private ulong id;

        public QueryUpdateTimingGiftOnBuy(int uid, ulong id)
        {
            this.uid = uid;
            this.id = id;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"update `timing_gift` set `buyed`=@buyed, `buyedTime`=@buyedTime WHERE uid=@uid and id=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@buyed", 1);
            cmd.Parameters.AddWithValue("@buyedTime", DateTime.Now);

            try
            {
                m_result = cmd.ExecuteNonQuery();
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

    }
}

