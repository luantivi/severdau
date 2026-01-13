using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryInsertHeroPos : AbstractDBQuery
    {
        int uid;
        int hero;
        int posId;
        public QueryInsertHeroPos(int uid,int hero,int posId)
        {
            this.uid = uid;
            this.hero = hero;
            this.posId = posId;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `hero_pos` (uid,hero,posId) Values(@uid,@hero,@posId)";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@hero", hero);
            cmd.Parameters.AddWithValue("@posId", posId);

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

    public class QueryLoadHeroPos : AbstractDBQuery
    {
        private int uid;

        public List<Tuple<int, int, int>> List = new List<Tuple<int, int, int>>();

        public QueryLoadHeroPos(int pc_uid)
        {
            this.uid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT uid,hero,posId from `hero_pos` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int uid = (int)reader.GetUInt32(0);
                    int heroId = reader.GetInt32(1);
                    int posId = reader.GetInt32(2);


                    List.Add(Tuple.Create(uid,heroId,posId));

                    m_result = 1;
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

    public class QueryUpdateHeroPosIndex : AbstractDBQuery
    {
        int uid;
        int hero;
        int posId;

        public QueryUpdateHeroPosIndex(int uid, int hero, int posId)
        {
            this.uid = uid;
            this.hero = hero;
            this.posId = posId;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `hero_pos` SET posId=@posId WHERE uid=@uid and hero = @hero;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@hero", hero);
            cmd.Parameters.AddWithValue("@posId", posId);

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

    public class QueryDeleteHeroPos : AbstractDBQuery
    {
        int uid;
        int hero;

        public QueryDeleteHeroPos(int uid, int hero)
        {
            this.uid = uid;
            this.hero = hero;
        }
        public override bool Execute()
        {
            cmd.CommandText = @"DELETE FROM `hero_pos` WHERE uid=@uid AND hero=@hero;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@hero", hero);
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
               //conn.Close();
            }
            m_result = null;
            return true;
        }
    }
}
