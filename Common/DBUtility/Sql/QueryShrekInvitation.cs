using EnumerateUtility;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadShrekInvitation : AbstractDBQuery
    {
        public List<ShrekInvitationInfo> List = new List<ShrekInvitationInfo>();
        private ShrekInvitationInfo info;
        private int uid;

        public QueryLoadShrekInvitation(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT id, getState, getTime FROM shrek_invitation WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    info = new ShrekInvitationInfo()
                    {
                        Id = reader.GetInt32(0),
                        GetState = (RewardGetState)reader.GetInt32(1),
                        GetTime = reader.GetInt32(2)
                    };
                    List.Add(info);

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

    public class QueryInsertShrekInvitationInfo : AbstractDBQuery
    {
        private int uid, id, getState, getTime;

        public QueryInsertShrekInvitationInfo(int uid, int id, int getState, int getTime)
        {
            this.uid = uid;
            this.id = id;
            this.getState = getState;
            this.getTime = getTime;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `shrek_invitation` (`uid`,`id`,`getState`,`getTime`) VALUES (@uid,@id,@getState,@getTime);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@getState", getState);
            cmd.Parameters.AddWithValue("@getTime", getTime);

            try
            {
                m_result = 1;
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

    public class QueryUpdateShrekInvitationInfo : AbstractDBQuery
    {
        private int uid, id, getState, getTime;
        public QueryUpdateShrekInvitationInfo(int uid, int id, int getState, int getTime)
        {
            this.uid = uid;
            this.id = id;
            this.getState = getState;
            this.getTime = getTime;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "UPDATE `shrek_invitation` SET `getState`=@getState, `getTime`=@getTime WHERE `uid`=@uid AND id=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@getState", getState);
            cmd.Parameters.AddWithValue("@getTime", getTime);

            try
            {
                m_result = 1;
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

    public class QueryClearShrekInvitationInfo : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `shrek_invitation` SET `getState`=0, `getTime`=0 WHERE `uid`>0;");
            cmd.CommandType = System.Data.CommandType.Text;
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
