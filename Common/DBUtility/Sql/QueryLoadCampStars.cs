using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadCampStars : AbstractDBQuery
    {
        private int Uid;    
        public int DragonLevel;
        public int TigerLevel;
        public int PhoenixLevel;
        public int TortoiseLevel;

        public QueryLoadCampStars(int pc_uid)
        {
            this.Uid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = "SELECT dragon_level, tiger_level, phoenix_level, tortoise_level FROM camp_stars WHERE pc_uid = @Uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@Uid", Uid);       

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DragonLevel = reader.GetInt32(0);
                    TigerLevel = reader.GetInt32(1);
                    PhoenixLevel = reader.GetInt32(2);
                    TortoiseLevel = reader.GetInt32(3);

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
            }
            return true;
        }
    }

    public class QueryUpdateStarLevel : AbstractDBQuery
    {
        private int Uid;
        public int DragonLevel;
        public int TigerLevel;
        public int PhoenixLevel;
        public int TortoiseLevel;
        public QueryUpdateStarLevel(int pcUid, int dragonLevel, int tigerLevel, int phoenixLevel, int tortoiseLevel)
        {
            Uid = pcUid;
            DragonLevel = dragonLevel;
            TigerLevel = tigerLevel;
            PhoenixLevel = phoenixLevel;
            TortoiseLevel = tortoiseLevel;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE camp_stars SET dragon_level = @dragonLevel, tiger_level = @tigerLevel, phoenix_level = @phoenixLevel, tortoise_level = @tortoiseLevel WHERE pc_uid = @pcUid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@dragonLevel", DragonLevel);
            cmd.Parameters.AddWithValue("@tigerLevel", TigerLevel);
            cmd.Parameters.AddWithValue("@phoenixLevel", PhoenixLevel);
            cmd.Parameters.AddWithValue("@tortoiseLevel", TortoiseLevel);
            cmd.Parameters.AddWithValue("@pcUid", Uid);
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

    public class QueryInsertCampStars : AbstractDBQuery
    {
        private int Uid;

        public QueryInsertCampStars(int pcUid)
        {
            Uid = pcUid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO camp_stars (pc_uid) VALUES (@pcUid);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", Uid);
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
            return true;
        }
    }
}
