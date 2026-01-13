using System;
using DBUtility;
using System.Collections.Generic;

namespace DBUtility
{
    internal class QueryMainRouter : AbstractDBQuery
    {
        Dictionary<int, int> MainRouterList;
        internal QueryMainRouter()
        {
            MainRouterList = new Dictionary<int, int>();
        }
        override public bool Execute()
        {
            cmd.CommandText = "SELECT `source_main`,`dest_main` FROM `main_router`;";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int sourceMainId = reader.GetInt32(0);
                    int destMainId = reader.GetInt32(1);
                    if (MainRouterList.ContainsKey(sourceMainId) == false)
                    {
                        MainRouterList.Add(sourceMainId, destMainId);
                    }
                }
            }
            catch (Exception e)
            {
                m_result = MainRouterList;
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
            m_result = MainRouterList;
            return true;
        }
    }
}