using MySql.Data.MySqlClient;
using System;

namespace DBUtility
{
    public delegate void DBCallback(object msg);

	public abstract class AbstractDBQuery
	{
        protected DBManager dbManager;
        protected MySqlConnection conn;
        public MySqlCommand cmd;
        protected DBCallback m_callback;
        protected object m_result;
        public string ErrorText;
        protected MySqlDataReader reader;
        public bool IsSelect = false;

        public string GetName()
        {
            return this.GetType().Name;
        }
        internal void Init(DBManager db_manager)
		{
            dbManager = db_manager;
            //conn = new MySqlConnection(dbManager.ConnStr);
            conn = db_manager.Conn;
            //cmd = conn.CreateCommand();
            cmd = db_manager.Cmd;
            cmd.Connection = conn;
            cmd.CommandTimeout = 0;

            //try
            //{
            //    conn.Open();
            //}
            //catch (Exception e)
            //{
            //    dbManager.AddExceptionLog(e.ToString());
            //    lock (dbManager.ReconnectInfo)
            //    {
            //        dbManager.ReconnectInfo.NeedReconnect = true;
            //    }
            //}
        }

        internal void Init(DBManager dbManager, MySqlConnection conn, MySqlCommand cmd)
        {
            this.dbManager = dbManager;
            this.conn = conn;
            this.cmd = cmd;
            this.cmd.Parameters.Clear();
        }

        public void OnCall(DBCallback callback)
        {
            m_callback = callback;
        }

        public void PostUpdate()
        {
            if (m_callback != null)
                m_callback(m_result);
        }

        abstract public bool Execute();

        //public virtual bool Execute(MySqlCommand cmd, ref string errorText)
        //{
        //    return true;
        //}

        //public virtual bool Execute(ref string errorText)
        //{
        //    return true;
        //}

        public string ErrorLogText(Exception exception)
        {
            string logText = string.Empty;

            if (cmd !=null)
            {
                logText = "CommandText: " + cmd.CommandText + "\r\n";
                for (int i = 0; i < cmd.Parameters.Count; i++)
                {
                    var item = cmd.Parameters[i];
                    if (item.Value == null)
                    {
                        logText += string.Format("{0}: null; ", item.ParameterName);
                    }
                    else
                    {
                        logText += string.Format("{0}: {1}; ", item.ParameterName, item.Value);
                    }
            
                }        
            }
            else
            {
                logText = "MySqlCommand is null \r\n";
            }
            logText += "\r\n";
            logText += "ERROR" + exception.ToString() + "\r\n";
            return logText;
        }

        public string GetCmd()
        {
            return cmd.ToString();
        }

        public void Open()
        {
            try
            {
                conn.Open();
                dbManager.ReconnectInfo.Reset();
            }
            catch (Exception e)
            {
                dbManager.AddExceptionLog(e.ToString());
                dbManager.ReconnectInfo.NeedReconnect = true;
            }
        }

        public void Close()
        {
            try
            {
                conn.Close();
            }
            catch (Exception e)
            {
                dbManager.AddExceptionLog(e.ToString());
            }
        }
    }
        
}