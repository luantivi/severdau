using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility.Sql
{
    public class QueryUpdatePlayerLevel : AbstractDBQuery
    {
        int uid;
        int level;
        DateTime time;
        public QueryUpdatePlayerLevel(int uid, int level, DateTime time)
        {
            this.uid = uid;
            this.level = level;
            this.time = time;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `character` SET level=@level,`lastLevelUpTime`=@time WHERE uid=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@level", level);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@time", time.ToString());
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

    public class QueryUpdateResonanceLevel : AbstractDBQuery
    {
        int uid;
        int level;

        public QueryUpdateResonanceLevel(int uid, int level)
        {
            this.uid = uid;
            this.level = level;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `character` SET resonanceLevel=@level WHERE uid=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@level", level);
            cmd.Parameters.AddWithValue("@uid", uid);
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

    public class QueryUpdatePlayerLadderLevel : AbstractDBQuery
    {
        string tableName;
        int uid;
        int level;

        public QueryUpdatePlayerLadderLevel(string table_name, int uid, int level)
        {
            tableName = table_name;
            this.uid = uid;
            this.level = level;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE {0} SET ladderLevel=@level WHERE uid=@uid;", tableName);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@level", level);
            cmd.Parameters.AddWithValue("@uid", uid);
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

    public class QueryUpdatePlayerPVELevel : AbstractDBQuery
    {
        string tableName;
        int uid;
        int pveLevel;

        public QueryUpdatePlayerPVELevel(string table_name, int uid, int pveLevel)
        {
            tableName = table_name;
            this.uid = uid;
            this.pveLevel = pveLevel;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE {0} SET pve_level=@pveLevel WHERE uid=@uid;", tableName);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pveLevel", pveLevel);
            cmd.Parameters.AddWithValue("@uid", uid);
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
