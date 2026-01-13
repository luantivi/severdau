using EnumerateUtility;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    //查询日/周/月礼包购买数量
    public class QueryLoadRechargeTypeCount : AbstractDBQuery
    {
        private int uid;
        public string rechargeGiftType, rechargeSubType, tableName;
        public CommonGiftType commonGiftType;

        public List<int> ProductIds { get; private set; }

        public QueryLoadRechargeTypeCount(int uid, string rechargeGiftType, CommonGiftType rechargeSubType, string tableName)
        {
            this.uid = uid;
            commonGiftType = rechargeSubType;
            this.rechargeGiftType = rechargeGiftType;
            this.rechargeSubType = rechargeSubType.ToString();
            this.tableName = tableName;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;

            cmd.CommandText = @"SELECT productId FROM " + tableName + " WHERE `uid`=@uid  and `rechargeGiftType` = @rechargeGiftType and  `rechargeSubType` = @rechargeSubType;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@rechargeGiftType", rechargeGiftType);
            cmd.Parameters.AddWithValue("@rechargeSubType", (int)commonGiftType);

            try
            {
                m_result = 0;
                ProductIds = new List<int>();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ProductIds.Add(reader.GetInt32(0));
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

}
