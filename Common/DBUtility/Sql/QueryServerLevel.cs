using System;

namespace DBUtility.Sql
{
    //public class QueryUpdateServerLevel : AbstractDBQuery
    //{
    //    private int id = 1;
    //    private int level = 1;
    //    private int days = 1;

    //    public QueryUpdateServerLevel(int level, int days)
    //    {
    //        this.level = level;
    //        this.days = days;
    //    }

    //    public override bool Execute()
    //    {
    //        m_result = -1;
    //        cmd.CommandText = "INSERT INTO server_level (`id`, `level`, `days`)VALUES(@id, @level, @days) ON DUPLICATE KEY UPDATE `level` = @level,`days` = @days;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@id", id);
    //        cmd.Parameters.AddWithValue("@level", level);
    //        cmd.Parameters.AddWithValue("@days", days);

    //        try
    //        {
    //            cmd.ExecuteNonQuery();
    //            m_result = 1;
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //            if (reader != null)
    //            {
    //                reader.Close();
    //            }
    //           //conn.Close();
    //        }

    //        return true;
    //    }
    //}

    public class QueryLoadServerLevel : AbstractDBQuery
    {
        public int serverLevel = 1;
        public int days = 1;
        private int id = 1;

        public QueryLoadServerLevel()
        {
        }

        public override bool Execute()
        {
            m_result = -1;
            cmd.CommandText = "SELECT  level,days FROM server_level WHERE id=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    serverLevel = reader.GetInt32(0);
                    days = reader.GetInt32(1);

                    m_result = 1;
                }
                else
                {
                    m_result = 0;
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
}
