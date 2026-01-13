using System;
using System.Collections.Generic;

namespace DBUtility.Sql
{
    public class QueryUpdateBenefit : AbstractDBQuery
    {
        private int uid;
        private List<int> dungeonIds = new List<int>();

        public QueryUpdateBenefit(List<int> ids, int uid)
        {
            this.uid = uid;
            dungeonIds.AddRange(ids);
        }

        override public bool Execute()
        {
            if (dungeonIds.Count > 0)
            {
                cmd.CommandText = "UPDATE `character` SET benefitDungeon = @ids WHERE uid = @uid";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("uid", uid);
                cmd.Parameters.AddWithValue("@ids", string.Join("|", dungeonIds));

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
}
