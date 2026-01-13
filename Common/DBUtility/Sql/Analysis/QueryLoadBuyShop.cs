using EnumerateUtility;
using System;

namespace DBUtility
{
    public class QueryLoadBuyShop : AbstractDBQuery
    {
        private int uid;
        string tableName;
        string timingGiftType;

        public int Count { get; set; }
        public TimingGiftType TimingGiftType { get; set; }

        public QueryLoadBuyShop(int uid, string tableName, TimingGiftType timingGiftType)
        {
            this.uid = uid;
            this.tableName = tableName;
            this.timingGiftType = timingGiftType.ToString();
            TimingGiftType = timingGiftType;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;

            cmd.CommandText = @"SELECT sum(buyCount) FROM " + tableName + " WHERE `uid` = @uid and `shopType` in ('Refresh', 'Normal') and timingGiftType = @timingGiftType;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@timingGiftType", timingGiftType);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read() && !reader.IsDBNull(0))
                {
                    Count = reader.GetInt32(0);
                    m_result = 1;
                }
                else
                {
                    m_result = 0;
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

    public class QueryLoadLogin : AbstractDBQuery
    {
        private int uid;
        string tableName;

        public int Count { get; set; }

        public QueryLoadLogin(int uid, string tableName)
        {
            this.uid = uid;
            this.tableName = tableName;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;

            cmd.CommandText = @"SELECT 1 FROM " + tableName + " WHERE `uid` = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Count = 1;
                    m_result = 1;
                }
                else
                {
                    m_result = 0;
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
