 using System;

namespace DBUtility
{
    public class QueryConnector : AbstractDBQuery
    {
        //private MySqlDataReader reader;

        override public bool Execute()
        {
            cmd.CommandText = "SELECT NOW();";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                m_result = 1;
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
