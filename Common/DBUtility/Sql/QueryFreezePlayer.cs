using System;
using DBUtility;

namespace DBUtility
{
    public class QueryUpdateFreezePlayer: AbstractDBQuery
    {
        int uid;
        int freezeType;
        string freezeTime;
        string reason="";
        public QueryUpdateFreezePlayer(int uid, int freeze_type, string freeze_time, string reason)
        {
            this.uid = uid;
            freezeType = freeze_type;
            freezeTime = freeze_time;
            this.reason = reason;
        }

        override public bool Execute()
        {
            cmd.CommandText = "UPDATE `character` SET `freezeState`=@freezeState, `freezeTime`=@freezeTime ,`freezeReason`=@freezeReason WHERE `uid`=@uid;";
            //cmd.CommandText = String.Format("UPDATE `character` SET freezeState={0}, freezeTime={1} WHERE uid={2}",freezeType, 1,uid);
            //cmd.CommandText = String.Format("UPDATE `character` SET freezeState={0} WHERE uid={1}",freezeType, uid);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@freezeState", freezeType);
            cmd.Parameters.AddWithValue("@freezeTime", freezeTime.ToString());
            cmd.Parameters.AddWithValue("@freezeReason", reason);
            cmd.Parameters.AddWithValue("@uid", uid);
            try
            {
                cmd.ExecuteNonQuery();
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