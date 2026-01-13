using System;
using DBUtility;
using System.Collections.Generic;

namespace DBUtility
{
    class QueryPay: AbstractDBQuery
    {
        string deviceId;
        int money;
        string now;

        internal QueryPay(string device_id, int money,string now)
        {
            deviceId = device_id;
            this.money = money;
            this.now = now;
        }

        public override bool Execute()
        {
            m_result = -1;
            cmd.CommandText = "INSERT INTO account_recharge_history (`device_id`, `time`, `money`)  VALUES('"+ deviceId + "','"+ now + "',"+ money + ") ;";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                cmd.ExecuteNonQuery();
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
               //conn.Close();
            }

            return true;
        }
    }
}
