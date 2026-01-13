using System;
using DBUtility;
using System.Collections.Generic;

namespace DBUtility
{
    internal class QueryBlackList : AbstractDBQuery
    {
        HashSet<string> blackList;
        internal QueryBlackList()
        {
            blackList = new HashSet<string>();
        }
        override public bool Execute()
        {
            cmd.CommandText = "SELECT `ip` FROM `black_list`;";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    blackList.Add(reader.GetString(0));
                }
            }
            catch (Exception e)
            {
                m_result = blackList;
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
            m_result = blackList;
            return true;
        }
    }

  
}