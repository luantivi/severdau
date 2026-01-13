using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{

    public class QueryUpdateCounters : AbstractDBQuery
    {
        private string resourceSqlString;

        public QueryUpdateCounters(string resoure_sql)
        {
            resourceSqlString = resoure_sql;

        }
        override public bool Execute()
        {
            if (!string.IsNullOrEmpty(resourceSqlString))
            {
                cmd.CommandText = resourceSqlString;
                cmd.CommandType = System.Data.CommandType.Text;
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
                   //conn.Close();
                }
            }
            return true;
        }
    }


    public class QueryUpdateCounterTime : AbstractDBQuery
    {
        int uid;
        string time;
        public QueryUpdateCounterTime(int uid, string time)
        {
            this.uid = uid;
            this.time = time;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `game_counter_time` SET `CounterTimeList`=@time WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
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
            finally
            {
               //conn.Close();
            }
            return true;
        }
    }
}
