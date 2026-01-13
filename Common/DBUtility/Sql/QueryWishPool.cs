using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{

    public class QueryUpdateWishPoolInfo : AbstractDBQuery
    {
        int uid;

        public int diamond;
        public int updateTime;
        public int stage;
        public int level;
        public QueryUpdateWishPoolInfo(int uid,int diamond,int updateTime,int stage,int level)
        {
            this.uid = uid;
            this.updateTime = updateTime;
            this.stage = stage;
            this.level = level;
            this.diamond = diamond;
        }
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `wish_pool` SET updateTime=@updateTime,stage=@stage,level=@level,diamond=@diamond WHERE uid=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@updateTime", updateTime);
            cmd.Parameters.AddWithValue("@stage", stage);
            cmd.Parameters.AddWithValue("@level", level);
            cmd.Parameters.AddWithValue("@diamond", diamond);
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

    public class QueryLoadWishPoolInfo : AbstractDBQuery
    {
        int uid;

        public int diamond;
        public int updateTime;
        public int stage;
        public int level;

        public QueryLoadWishPoolInfo(int uid)
        {
            this.uid = uid;
        }
        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;

            cmd.CommandText = @"SELECT diamond,updateTime,stage,level FROM `wish_pool` WHERE `uid` = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    diamond = reader.GetInt32(0);
                    updateTime = reader.GetInt32(1);
                    stage = reader.GetInt32(2);
                    level = reader.GetInt32(3);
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

    public class QueryInsertWishPoolInfo : AbstractDBQuery
    {
        private int uid;

        public QueryInsertWishPoolInfo(int uid)
        {
            this.uid = uid;
        }


        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"INSERT INTO `wish_pool` (`uid`) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            return true;
        }
    }
}
