using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryMaxCharUid : AbstractDBQuery
	{
		public int MaxUid { get; private set; }

		override public bool Execute()
		{
            cmd.CommandText = "SELECT Max(uid) FROM `character`; ";
            cmd.CommandType = System.Data.CommandType.Text;
			try
			{
				reader = cmd.ExecuteReader();
				reader.Read();
                if (!reader.IsDBNull(0))
                {
                    MaxUid = reader.GetInt32(0);
                }
			}
            catch (Exception e)
            {
                m_result = 0;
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

			m_result = MaxUid;
			return true;
		}
	}

    internal class QueryMainUidCount : AbstractDBQuery
	{
        public Dictionary<int, int> MainUidCount = new Dictionary<int, int>();
		//internal QueryMainUidCount()
		//{
		//}

		override public bool Execute()
		{
            cmd.CommandText = "select main, count(uid) from `character` GROUP BY main ;";
			cmd.CommandType = System.Data.CommandType.Text;
			try
			{
				reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int main = reader.GetInt32(0);
                    int count = reader.GetInt32(1);
                    MainUidCount.Add(main, count);
                }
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

    public class QueryUidCount : AbstractDBQuery
    {
        public int CharacterCount { get; private set; }

        override public bool Execute()
        {
            cmd.CommandText = "select count(*) from `character`;";
            cmd.CommandType = System.Data.CommandType.Text;
            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    if (!reader.IsDBNull(0))
                    {
                        CharacterCount = reader.GetInt32(0);
                    }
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