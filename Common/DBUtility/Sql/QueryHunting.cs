using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryLoadHunting : AbstractDBQuery
    {
        private int uid;
        public int Research { get; private set; }
        public string HuntingInfo { get; private set; }
        public string ActivityUnlock { get; private set; }
        public string ActivityPassed { get; private set; }
        public string IntrudeHeroPos { get; private set; }

        public QueryLoadHunting(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT research, info, activityUnlock, activityPassed, intrudeHeroPos FROM `hunting` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Research = reader.GetInt32(0);
                    HuntingInfo = reader.GetString(1);
                    ActivityUnlock = reader.GetString(2);
                    ActivityPassed = reader.GetString(3);
                    IntrudeHeroPos = reader.GetString(4);
                }

                m_result = 1;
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

    public class QueryUpdateHuntingInfo : AbstractDBQuery
    {
        private int uid, research;
        private string info;

        public QueryUpdateHuntingInfo(int uid, int research, string info)
        {
            this.uid = uid;
            this.research = research;
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"update `hunting` set research=@research, info=@info where uid=@uid";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@research", research);
            cmd.Parameters.AddWithValue("@info", info);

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

    public class QueryUpdateHuntingActivityUnlockInfo : AbstractDBQuery
    {
        private int uid;
        private string activityUnlock;

        public QueryUpdateHuntingActivityUnlockInfo(int uid, string activityUnlock)
        {
            this.uid = uid;
            this.activityUnlock = activityUnlock;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"update `hunting` set activityUnlock=@activityUnlock where uid=@uid";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@activityUnlock", activityUnlock);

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

    public class QueryUpdateHuntingActivityPassedInfo : AbstractDBQuery
    {
        private int uid, research;
        private string activityPassed;

        public QueryUpdateHuntingActivityPassedInfo(int uid, int research, string activityPassed)
        {
            this.uid = uid;
            this.research = research;
            this.activityPassed = activityPassed;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"update `hunting` set research=@research, activityPassed=@activityPassed where uid=@uid";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@research", research);
            cmd.Parameters.AddWithValue("@activityPassed", activityPassed);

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

    public class QueryUpdateHuntingResearch : AbstractDBQuery
    {
        int uid;
        int research;

        public QueryUpdateHuntingResearch(int uid, int research)
        {
            this.uid = uid;
            this.research = research;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `hunting` SET `research`=@research WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@research", research);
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

    public class QueryUpdateAddHuntingResearch : AbstractDBQuery
    {
        int uid;
        int addValue;

        public QueryUpdateAddHuntingResearch(int uid, int addValue)
        {
            this.uid = uid;
            this.addValue = addValue;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `hunting` SET `research`=`research` + @value WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@value", addValue);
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

    public class QueryLoadHuntingResearch : AbstractDBQuery
    {
        private int uid;
        public int Research { get; private set; }

        public QueryLoadHuntingResearch(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT research FROM `hunting` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Research = reader.GetInt32(0);
                }

                m_result = 1;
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

}
