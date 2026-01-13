using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryLoadAccount : AbstractDBQuery
    {
        private string account;
        private string channelName;
        public string LoginServers = string.Empty;
        public bool IsTestAccount = false;
        public bool IsRebated = false;
        public string Password = string.Empty;

        public QueryLoadAccount(string account, string channel_name)
        {
            this.account = account;
            channelName = channel_name;
            if (string.IsNullOrEmpty(channel_name))
            {
                channelName = "default";
            }
        }

        public override bool Execute()
        {
            m_result = -1;
            cmd.CommandText = "SELECT loginServers,isTestAccount,rebated,password FROM account WHERE id=@accountName and channelName=@channelName;";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@accountName", account);
            cmd.Parameters.AddWithValue("@channelName", channelName);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    LoginServers = reader.IsDBNull(0) ? "" : reader.GetString(0);
                    IsTestAccount = !reader.IsDBNull(1) && reader.GetBoolean(1);
                    IsRebated = !reader.IsDBNull(2) && reader.GetBoolean(2);
                    Password = reader.IsDBNull(3) ? "" : reader.GetString(3);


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

    public class QueryLoadAllAccount : AbstractDBQuery
    {
        private string account;
        public List<string> LoginServers = new List<string>();

        public QueryLoadAllAccount(string account)
        {
            this.account = account;
        }

        public override bool Execute()
        {
            m_result = -1;
            cmd.CommandText = "SELECT  loginServers FROM account WHERE id=@accountName;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@accountName", account);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    LoginServers.Add(reader.GetString(0));
                }
                if (LoginServers.Count >= 0)
                {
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

    public class QueryCreateAccount : AbstractDBQuery
    {
        private string accountName;
        private string channelName;
        private string sdkId;
        private string deviceId;
        private string password;
        private string timeCreated;
        private string uuid;

        //注册信息也要把register_id加进去
        public QueryCreateAccount(string account_name, string channel_name, string sdk_id, string device_id, string password, string createTime,string sdkUuid)
        {
            this.accountName = account_name;
            this.channelName = channel_name;
            if (string.IsNullOrEmpty(channel_name))
            {
                channelName = "default";
            }
            this.deviceId = device_id;
            this.sdkId = sdk_id;
            this.uuid = sdkUuid;
            if (password != null)
            {
                this.password = password;
            }
            else
            {
                this.password = string.Empty;
            }
            this.timeCreated = createTime;
        }

        public override bool Execute()
        {
            m_result = 0;

            cmd.CommandText =
    "INSERT `account` (`id`,`channelName`,`sdkId`,`sdkUuid`,`deviceId`,`password`,`timecreated`) " +
    "VALUES(@accountName,@channelName,@sdkId,@sdkUuid,@deviceId,@password,@timecreated);";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@accountName", accountName);
            cmd.Parameters.AddWithValue("@channelName", channelName);
            cmd.Parameters.AddWithValue("@sdkId", sdkId);
            cmd.Parameters.AddWithValue("@sdkUuid", uuid);
            cmd.Parameters.AddWithValue("@deviceId", deviceId);
            cmd.Parameters.AddWithValue("@password", password);
            cmd.Parameters.AddWithValue("@timecreated", timeCreated);
            cmd.CommandType = System.Data.CommandType.Text;


            try
            {
                cmd.ExecuteNonQuery();
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = 0;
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

    public class QueryUpdateAccountLoginTimeAndServer : AbstractDBQuery
    {
        private string accountName;
        private string channelName;
        private string loginTime;
        private string loginServers;

        public QueryUpdateAccountLoginTimeAndServer(string account_name, string channel_name, string login_time, string login_servers)
        {
            this.accountName = account_name;
            this.channelName = channel_name;
            this.loginTime = login_time;
            this.loginServers = login_servers;
            if (string.IsNullOrEmpty(channel_name))
            {
                channelName = "default";
            }
        }

        public override bool Execute()
        {
            m_result = 0;

            if (string.IsNullOrEmpty(loginServers))
            {
                // DÙNG GIỜ CỦA MYSQL, KHÔNG TRUYỀN loginTime TỪ C#
                cmd.CommandText =
                    "UPDATE `account` SET `lastLoginTime` = NOW() " +
                    "WHERE id = @accountName AND channelName = @channelName;";
            }
            else
            {
                cmd.CommandText =
                    "UPDATE `account` SET `lastLoginTime` = NOW(), `loginServers` = @loginServers " +
                    "WHERE id = @accountName AND channelName = @channelName;";
            }

            cmd.CommandType = System.Data.CommandType.Text;

            // RẤT QUAN TRỌNG: xóa param cũ
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@accountName", accountName);
            cmd.Parameters.AddWithValue("@channelName", channelName);


            if (!string.IsNullOrEmpty(loginServers))
            {
                cmd.Parameters.AddWithValue("@loginServers", loginServers);
            }

            try
            {
                cmd.ExecuteNonQuery();
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = 0;
                ErrorText = ErrorLogText(e);
                return false;
            }

            return true;
        }
    }

    public class QueryUpdateAccountInfo : AbstractDBQuery
    {
        private string account;
        private string channelName;
        private string info = string.Empty;

        public QueryUpdateAccountInfo(string account, string channel_name, string info)
        {
            this.account = account;
            channelName = channel_name;

            if (string.IsNullOrEmpty(channel_name))
            {
                channelName = "default";
            }

            this.info = info;
        }

        public override bool Execute()
        {
            m_result = -1;
            cmd.CommandText = "Update  account SET loginServers = @info WHERE id=@accountName and channelName=@channelName;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@info", info);
            cmd.Parameters.AddWithValue("@accountName", account);
            cmd.Parameters.AddWithValue("@channelName", channelName);

            try
            {
                m_result = 0;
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

    public class QueryLoadRebate : AbstractDBQuery
    {
        private string account;
        private string channelName;
        public bool IsRebated = false;

        public QueryLoadRebate(string account, string channel_name)
        {
            this.account = account;
            channelName = channel_name;
            if (string.IsNullOrEmpty(channel_name))
            {
                channelName = "default";
            }
        }

        public override bool Execute()
        {
            m_result = -1;
            cmd.CommandText = "SELECT  rebated FROM account WHERE id=@accountName ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@accountName", account);
            //cmd.Parameters.AddWithValue("@channelName", channelName);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    IsRebated = reader.GetBoolean(0);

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

    public class QueryUpdateRebateInfo : AbstractDBQuery
    {
        private string account;
        private string channelName;
        private DateTime time;

        public QueryUpdateRebateInfo(string account, string channel_name, DateTime time)
        {
            this.account = account;
            channelName = channel_name;

            if (string.IsNullOrEmpty(channel_name))
            {
                channelName = "default";
            }

            this.time = time;
        }

        public override bool Execute()
        {
            m_result = -1;
            cmd.CommandText = "Update  account SET rebated = 1, rebateTime=@rebateTime WHERE id=@accountName;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@rebateTime", time);
            cmd.Parameters.AddWithValue("@accountName", account);

            try
            {
                m_result = 0;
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

}

