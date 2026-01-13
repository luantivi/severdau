using System;
using MySql.Data.MySqlClient;
using DBUtility;
using System.Collections.Generic;
using Logger;

namespace DBUtility
{
    public class QueryAlarm : AbstractDBQuery
    {
        private int type;
        private int main;
        private int sub;
        private string time;
        private string content;

        public QueryAlarm(int type, int main, int sub, string time, string content)
        {
            this.type = type;
            this.main = main;
            this.sub = sub;
            this.time = time;
            this.content = content;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"INSERT INTO alarm (`type`, `main`, `sub`, `time`, `content`)
                                       VALUES (@type, @main, @sub, @time, @content);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@main", main);
            cmd.Parameters.AddWithValue("@sub", sub);
            cmd.Parameters.AddWithValue("@time", time);
            cmd.Parameters.AddWithValue("@content", content);
            try
            {
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                m_result = null;
                //ErrorText = ErrorLogText(e);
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
