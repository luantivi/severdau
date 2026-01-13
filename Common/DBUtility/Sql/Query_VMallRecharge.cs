using CommonUtility;
using ServerModels.Recharge;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryInsertVMallOrderId : AbstractDBQuery
    {
        long orderId { get; set; }
        int uid { get; set; }
        int productId { get; set; }
        float money { get; set; }
        int way { get; set; }
        int num { get; set; }
        string comment { get; set; }
        string createTime { get; set; }
        public QueryInsertVMallOrderId(long orderId, int uid, int productId, float money, int way, int num, string comment, DateTime time)
        {
            this.uid = uid;
            this.orderId = orderId;
            this.productId = productId;
            this.money = money;
            this.way = way;
            this.num = num;
            this.comment = comment;
            this.createTime = time.ToString(CommonConst.DATETIME_F_TO_STRING);
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.CommandText = @"INSERT INTO `vmail_recharge_order` (`orderId`,`uid`,`productId`,`money`,`way`,`createTime`,`num`,`comment`,`makeTime`) 
                                 VALUES (@orderId,@uid,@productId,@money,@way,@createTime,@num,@comment,@createTime);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@orderId", orderId);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@productId", productId);
            cmd.Parameters.AddWithValue("@money", money);
            cmd.Parameters.AddWithValue("@way", way);
            cmd.Parameters.AddWithValue("@createTime", createTime);
            cmd.Parameters.AddWithValue("@num", num);
            cmd.Parameters.AddWithValue("@comment", comment);
            try
            {
                m_result = cmd.ExecuteNonQuery();
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = 0;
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

    public class QueryUpdateVMallOrder : AbstractDBQuery
    {
        long orderId { get; set; }
        string makeTime { get; set; }
        public QueryUpdateVMallOrder(long orderId, DateTime time)
        {
            this.orderId = orderId;
            this.makeTime = time.ToString(CommonConst.DATETIME_F_TO_STRING);
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `vmail_recharge_order` SET `makeState`=1,`makeTime`=@makeTime WHERE `orderId`=@orderId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@orderId", orderId);
            cmd.Parameters.AddWithValue("@makeTime", makeTime);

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

    public class QueryGetVMallUserOrderHistory : AbstractDBQuery
    {
        public bool FindOrder { get; set; }
        int uid { get; set; }

        public QueryGetVMallUserOrderHistory(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = -1;
            cmd.CommandText = "SELECT orderId FROM `vmail_recharge_order` WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    if (reader.Read())
                    {
                        FindOrder = true;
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
}
