using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryUpdateIntegralBossTime: AbstractDBQuery
    {
        private int uid;
        private DateTime time;

        public QueryUpdateIntegralBossTime(int uid, DateTime time)
        {
            this.uid = uid;
            this.time = time;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `character`  SET `integralBossLastTime`=@integralBossLastTime WHERE `uid`=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@integralBossLastTime", time);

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
