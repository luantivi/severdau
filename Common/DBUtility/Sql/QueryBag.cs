using System;

namespace DBUtility.Sql
{
    public class QueryUpdateBagSpace : AbstractDBQuery
    {
        int uid;
        int BagSpace;

        public QueryUpdateBagSpace(int uid, int bagSpace)
        {
            this.uid = uid;
            this.BagSpace = bagSpace;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `character` SET bagSpace=@bagSpace WHERE uid=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@bagSpace", BagSpace);
            try
            {
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
               //conn.Close();
            }
            return true;
        }
    }
}
