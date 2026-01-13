using System;

namespace DBUtility
{
	internal class Query_Connector : AbstractDBQuery
	{
        //private MySqlDataReader reader;

		override public bool Execute()
		{
            cmd.CommandText = "SELECT COUNT(uid) FROM `account`;";
			cmd.CommandType = System.Data.CommandType.Text;

			try
			{
				reader = cmd.ExecuteReader();
				reader.Read();
				int count = reader.GetInt32(0);
                m_result = count;
			}
			catch(Exception e)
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
