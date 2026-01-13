using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryUpdateCurrencies : AbstractDBQuery
    {
        private string sqlString;

        public QueryUpdateCurrencies(string sql_string)
        {
            sqlString = sql_string;

        }
        override public bool Execute()
        {
            if (!string.IsNullOrEmpty(sqlString))
            {
                cmd.CommandText = sqlString;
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

    public class QueryLoadServerResource : AbstractDBQuery
    {
        public ulong Gold;
        public ulong Diamond;
        public ulong FriendlyHeart;
        public ulong SotoCoin;
        public ulong ResonanceCrystal;
        public ulong ShellCoin;

        //public QueryLoadServerResource()
        //{
        //}

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;

            cmd.CommandText = @"SELECT sum(gold),sum(diamond),sum(friendlyHeart),sum(sotoCoin),sum(resonanceCrystal),sum(shellCoin)  FROM `character_resource`;";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Gold = reader.GetUInt64(0);
                    Diamond = reader.GetUInt64(1);
                    FriendlyHeart = reader.GetUInt64(2);
                    SotoCoin = reader.GetUInt64(3);
                    ResonanceCrystal = reader.GetUInt64(4);
                    ShellCoin = reader.GetUInt64(5);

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
