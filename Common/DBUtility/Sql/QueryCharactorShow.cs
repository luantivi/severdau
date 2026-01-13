using System;
using MySql.Data.MySqlClient;
using DBUtility;
using System.Collections.Generic;
using Logger;

namespace DBUtility
{
    public class QueryChangeName : AbstractDBQuery
    {
        int pcUid;
        string charName;

        public QueryChangeName(int pc_uid, string name)
        {
            pcUid = pc_uid;

            charName = name;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET charName=@charName WHERE uid=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@charName", charName);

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
               //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateCharacterName : AbstractDBQuery
    {
        string charName;
        int uid;

        public QueryUpdateCharacterName(int uid,string char_name)
        {
            charName = char_name;
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.CommandText = string.Format(@"UPDATE `character_name` SET charName=@charName WHERE uid=@pcUid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@charName", charName);
            cmd.Parameters.AddWithValue("@pcUid", uid);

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


    public class QueryGetCharacterIdByName : AbstractDBQuery
    {
        string charName;
        public int PlayUid = 0;
        public QueryGetCharacterIdByName( string char_name)
        {
            charName = char_name;
        }

        public override bool Execute()
        {
         
            cmd.CommandText = "SELECT uid FROM `character` WHERE charName=@charName;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@charName", charName);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    PlayUid = reader.GetInt32(0);
                }
                else
                {
                    m_result = 0;
                    return true;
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
            m_result = 1;
            return true;
        }
    }

    public class QuerySetFaceIcon : AbstractDBQuery
    {
        int pcUid;
        int faceIcon;

        public QuerySetFaceIcon(int pc_uid, int faceIconId)
        {
            pcUid = pc_uid;

            faceIcon = faceIconId;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET `faceIcon`=@faceIcon WHERE `uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@faceIcon", faceIcon);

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
               //conn.Close();
            }
            return true;
        }
    }

    public class QuerySetShowFaceJpg : AbstractDBQuery
    {
        int pcUid;
        bool showFaceJpg;

        public QuerySetShowFaceJpg(int pc_uid, bool show)
        {
            pcUid = pc_uid;

            showFaceJpg = show;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET `showFaceJpg`=@showFaceJpg WHERE `uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@showFaceJpg", showFaceJpg);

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
               //conn.Close();
            }
            return true;
        }
    }

    public class QueryGuideId : AbstractDBQuery
    {
        int pcUid;
        int guideId;

        public QueryGuideId(int pc_uid, int guideId)
        {
            pcUid = pc_uid;
            this.guideId = guideId;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `character` SET `guideId`=@guideId WHERE `uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@guideId", guideId);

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
               //conn.Close();
            }
            return true;
        }
    }

    public class QueryTaskId : AbstractDBQuery
    {
        int pcUid;
        int taskId;

        public QueryTaskId(int pc_uid, int taskId)
        {
            pcUid = pc_uid;
            this.taskId = taskId;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `character` SET `taskId`=@taskId WHERE `uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@taskId", taskId);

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
               //conn.Close();
            }
            return true;
        }
    }

    public class QueryBranchTaskIds : AbstractDBQuery
    {
        int pcUid;
        string branchTaskIds;

        public QueryBranchTaskIds(int pc_uid, string branchTaskIds)
        {
            pcUid = pc_uid;
            this.branchTaskIds = branchTaskIds;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `character` SET `branchTaskIds`=@branchTaskIds WHERE `uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@branchTaskIds", branchTaskIds);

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
               //conn.Close();
            }
            return true;
        }
    }

    public class QueryMainLineId : AbstractDBQuery
    {
        int pcUid;
        int id;

        public QueryMainLineId(int pc_uid, int id)
        {
            pcUid = pc_uid;
            this.id = id;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `character` SET `mainLine`=@main_line WHERE `uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@main_line", id);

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
               //conn.Close();
            }
            return true;
        }
    }
}