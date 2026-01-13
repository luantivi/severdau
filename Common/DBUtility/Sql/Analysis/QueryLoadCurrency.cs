using EnumerateUtility;
using System;

namespace DBUtility
{
    public class QueryLoadObtainCurrency : AbstractDBQuery
    {
        private int uid;
        string tableName;
        string way, currencyType;

        public int Count;

        public QueryLoadObtainCurrency(int uid, string tableName, string currencyType, string way)
        {
            this.uid = uid;
            this.tableName = tableName;
            this.currencyType = currencyType;
            this.way = way;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;

            cmd.CommandText = @"SELECT sum(count) as total FROM " + tableName + " WHERE `uid` = @uid  and currencyType = @currencyType and  obtainWay = @way ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@currencyType", currencyType);
            cmd.Parameters.AddWithValue("@way", way);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    if (!reader.IsDBNull(0))
                    {
                        Count = reader.GetInt32(0);
                    }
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

    public class QueryLoadConsumeCurrencyByWay : AbstractDBQuery
    {
        private int uid;
        string tableName;
        string way, currencyType;

        public int Count;
        public PlayType PlayType { get; private set; }

        public QueryLoadConsumeCurrencyByWay(int uid, string tableName, string currencyType, string way, PlayType playType)
        {
            this.uid = uid;
            this.tableName = tableName;
            this.currencyType = currencyType;
            this.way = way;
            PlayType = playType;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;

            cmd.CommandText = @"SELECT sum(count) as total FROM " + tableName + " WHERE `uid` = @uid  and currencyType = @currencyType and  consumeWay = @way ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@currencyType", currencyType);
            cmd.Parameters.AddWithValue("@way", way);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    if (!reader.IsDBNull(0))
                    {
                        Count = reader.GetInt32(0);
                    }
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

    public class QueryLoadConsumeCurrency : AbstractDBQuery
    {
        private int uid;
        string tableName;
        string currencyType;

        public int Count;

        public QueryLoadConsumeCurrency(int uid, string tableName, string currencyType)
        {
            this.uid = uid;
            this.tableName = tableName;
            this.currencyType = currencyType;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;

            cmd.CommandText = @"SELECT sum(count) FROM " + tableName + " WHERE `uid` = @uid  and currencyType = @currencyType;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@currencyType", currencyType);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    if (!reader.IsDBNull(0))
                    {
                        Count = reader.GetInt32(0);
                    }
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
