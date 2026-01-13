using DBUtility;
using System;
using System.Collections.Generic;
using CommonUtility;
using ServerModels;
using MySql.Data.MySqlClient;
using EnumerateUtility;

namespace DBUtility
{
    public class QueryInsertEmail : AbstractDBQuery
    {
        int pcUid;

        public QueryInsertEmail(int pc_uid)
        {
            pcUid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "INSERT INTO email (pc_uid) VALUES (@pcUid);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);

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


    public class QueryLoadEmailItem : AbstractDBQuery
    {
        private int uid;
        //private string tableName;
        public List<EmailItem> List = new List<EmailItem>();
        private EmailItem Model;

        public QueryLoadEmailItem(int pc_uid)
        {
            this.uid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT uid, email_id, is_read, is_get, send_time, title, from_name, body, reward, delete_time, param FROM `email_items` WHERE owner_uid = @pc_uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pc_uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new EmailItem();
                    Model.DataBase = EmailDbTable.Item;
                    Model.Uid = reader.GetUInt64(0);
                    Model.Id = reader.GetInt32(1);
                    Model.IsRead = (EmailReadType)reader.GetInt32(2);
                    Model.IsGet = reader.GetInt32(3);
                    Model.SendTime = reader.GetInt32(4);
                    Model.Title = reader.GetString(5);
                    Model.FromName = reader.GetString(6);
                    Model.Body = reader.GetString(7);
                    Model.Rewards = reader.GetString(8);
                    Model.DeleteTime = reader.GetInt32(9);
                    Model.Param = reader.GetString(10);
                    List.Add(Model);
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

    public class QueryLoadEmail : AbstractDBQuery
    {
        private int uid;
        //private string tableName;
        public string Ids;

        public QueryLoadEmail(int pc_uid)
        {
            this.uid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT system_email_ids FROM email WHERE pc_uid = @pc_uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pc_uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Ids = reader.GetString(0);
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

    public class QueryUpdateSystemEmail : AbstractDBQuery
    {
        private int pcUid = 0;
        private string emailIds = string.Empty;
        public QueryUpdateSystemEmail(int pcUid, string emailIds)
        {
            this.pcUid = pcUid;
            this.emailIds = emailIds;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `email` SET  `system_email_ids` = @emailIds   WHERE `pc_uid` = @pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@emailIds", emailIds);
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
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
                if (reader != null)
                {
                    reader.Close();
                }
               //conn.Close();
            }
            //m_result = msg;
            return true;
        }
    }

    public class QueryReadEmailItem : AbstractDBQuery
    {
        int pcUid;
        ulong emailUid;
        public QueryReadEmailItem(int pc_uid, ulong emailUid)
        {
            pcUid = pc_uid;
            this.emailUid = emailUid;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `email_items` SET is_read = 1 WHERE uid = @emailUid AND owner_uid = @pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@emailUid", emailUid);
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

    public class QueryRunEmailItem : AbstractDBQuery
    {
        int pcUid;
        ulong emailUid;
        public QueryRunEmailItem(int pc_uid, ulong emailUid)
        {
            pcUid = pc_uid;
            this.emailUid = emailUid;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `email_items` SET is_read = 2 WHERE uid = @emailUid AND owner_uid = @pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@emailUid", emailUid);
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

    public class QueryGetEmailItem : AbstractDBQuery
    {
        int pcUid;
        ulong emailUid;
        public QueryGetEmailItem(int pc_uid, ulong emailUid)
        {
            pcUid = pc_uid;
            this.emailUid = emailUid;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `email_items` SET is_get = 1 WHERE uid = @emailUid AND owner_uid = @pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@emailUid", emailUid);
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

    public class QueryDeleteEmailItem : AbstractDBQuery
    {
        int pcUid;
        ulong emailUid;
        public QueryDeleteEmailItem(int pc_uid, ulong emailUid)
        {
            pcUid = pc_uid;
            this.emailUid = emailUid;
        }

        public override bool Execute()
        {
            cmd.CommandText = "DELETE FROM `email_items` WHERE uid = @emailUid AND owner_uid = @pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@emailUid", emailUid);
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

    public class QuerySendSystemEmail : AbstractDBQuery
    {
        int emailId = 0;
        int sendTime = 0;
        int deleteTime = 0;
        int isGet = 0;
        public QuerySendSystemEmail(int emailId, int sendTime, int deleteTime, int isGet)
        {
            this.emailId = emailId;
            this.sendTime = sendTime;
            this.deleteTime = deleteTime;
            this.isGet = isGet;
        }

        public override bool Execute()
        {
            string email = string.Format("0:{0}:{1}:{2}:{3}|", emailId, sendTime, deleteTime, isGet);

            cmd.CommandText = "UPDATE `email` SET `system_email_ids` = CONCAT(`system_email_ids`, @email);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@email", email);
            //cmd.Parameters.AddWithValue("@sendTime", sendTime);
            //cmd.Parameters.AddWithValue("@isGet", isGet);
            //cmd.Parameters.AddWithValue("@deleteTime", deleteTime);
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
               //conn.Close();
            }
            return true;
        }
    }

    public class QueryGetSendEmailUids : AbstractDBQuery
    {
        private List<int> pcUids = new List<int>();

        public List<int> PcUids
        {
            get { return pcUids; }
            set { pcUids = value; }
        }
        string sqlConditions = string.Empty;
        public QueryGetSendEmailUids(string sqlConditions)
        {
            this.sqlConditions = sqlConditions;
        }

        public override bool Execute()
        {

            cmd.CommandText = "SELECT `uid` FROM `character` " + sqlConditions + ";";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    pcUids.Add(reader.GetInt32(0));
                }
            }
            catch (Exception e)
            {
                ErrorText = ErrorLogText(e);
                this.m_result = 0;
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

    public class QueryGmSqlEmailSend : AbstractDBQuery
    {
        string uids = string.Empty;
        int emailId = 0;
        int sendTime = 0;
        int deleteTime = 0;
        int isGet = 0;
        public QueryGmSqlEmailSend(string uids, int emailId, int sendTime, int deleteTime, int isGet)
        {
            this.uids = uids;
            this.emailId = emailId;
            this.sendTime = sendTime;
            this.deleteTime = deleteTime;
            this.isGet = isGet;
        }

        public override bool Execute()
        {
            string email = string.Format("0:{0}:{1}:{2}:{3}|", emailId, sendTime, deleteTime, isGet);

            cmd.CommandText = "UPDATE `email` SET `system_email_ids` = CONCAT(`system_email_ids`, @email) where pc_uid in (" + uids + ");";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@email", email);

            //cmd.Parameters.AddWithValue("@emailId", emailId);
            //cmd.Parameters.AddWithValue("@sendTime", sendTime);
            //cmd.Parameters.AddWithValue("@isGet", isGet);
            //cmd.Parameters.AddWithValue("@deleteTime", deleteTime);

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
               //conn.Close();
            }
            return true;
        }
    }

    public class QueryInsertEmailItem : AbstractDBQuery
    {
        int pcUid;

        ulong emailUid;
        int emailId;
        int isGet;
        int sendTime;
        int deleteTime;
        string title;
        string fromName;
        string body;
        string reward;
        string param;
        public QueryInsertEmailItem(int pcUid, ulong emailUid, int emailId, int isGet, int sendTime, int deleteTime, string title, string fromName, string body, string reward, string param = "")
        {
            this.pcUid = pcUid;
            this.emailUid = emailUid;
            this.emailId = emailId;
            this.isGet = isGet;
            this.sendTime = sendTime;
            this.deleteTime = deleteTime;
            this.title = title;
            this.fromName = fromName;
            this.body = body;
            this.reward = reward;
            this.param = param;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `email_items` (uid,owner_uid,email_id, is_get, send_time,delete_time,title,from_name,body,reward,param) VALUES (@emailUid,@pcUid,@emailId,@isGet,@sendTime,@deleteTime,@title,@fromName,@body,@reward,@param);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@emailUid", emailUid);
            cmd.Parameters.AddWithValue("@emailId", emailId);
            cmd.Parameters.AddWithValue("@isGet", isGet);
            cmd.Parameters.AddWithValue("@sendTime", sendTime);
            cmd.Parameters.AddWithValue("@deleteTime", deleteTime);
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@fromName", fromName);
            cmd.Parameters.AddWithValue("@body", body);
            cmd.Parameters.AddWithValue("@reward", reward);
            cmd.Parameters.AddWithValue("@param", param);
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

    public class QueryDeleteAllSystemEmail : AbstractDBQuery
    {
        private int emailId = 0;
        private int sendTime = 0;
        private int deleteTime = 0;
        public QueryDeleteAllSystemEmail(int emailId, int sendTime, int deleteTime)
        {
            this.emailId = emailId;
            this.sendTime = sendTime;
            this.deleteTime = deleteTime;
        }

        public override bool Execute()
        {
            string state1 = string.Format("'0:{0}:{1}:{2}:1|'", emailId, sendTime, deleteTime);
            string state2 = string.Format("'0:{0}:{1}:{2}:0|'", emailId, sendTime, deleteTime);
            string state3 = string.Format("'1:{0}:{1}:{2}:1|'", emailId, sendTime, deleteTime);
            string state4 = string.Format("'1:{0}:{1}:{2}:0|'", emailId, sendTime, deleteTime);
            string state5 = string.Format("'2:{0}:{1}:{2}:1|'", emailId, sendTime, deleteTime);
            string state6 = string.Format("'2:{0}:{1}:{2}:0|'", emailId, sendTime, deleteTime);
            string state7 = string.Format("'%:{0}:{1}:{2}:%'", emailId, sendTime, deleteTime);

            cmd.CommandText = @"UPDATE `email` SET  `system_email_ids` = replace (`system_email_ids`, " + state1 + ",''),"
                                                            + "`system_email_ids` = replace(`system_email_ids`," + state2 + ", ''),"
                                                            + "`system_email_ids` = replace(`system_email_ids`, " + state3 + ", ''),"
                                                            + "`system_email_ids` = replace(`system_email_ids`, " + state4 + ", ''),"
                                                            + "`system_email_ids` = replace(`system_email_ids`," + state5 + ", ''),"
                                                            + "`system_email_ids` = replace(`system_email_ids`, " + state6 + ", '')"
                                                            + "WHERE  `system_email_ids` LIKE" + state7 + "; ";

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
                if (reader != null)
                {
                    reader.Close();
                }
               //conn.Close();
            }
            //m_result = msg;
            return true;
        }
    }
}
