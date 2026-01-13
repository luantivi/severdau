using StackExchange.Redis;
using System.Web.Script.Serialization;
using System;

namespace RedisUtility
{
    public delegate void RedisCallback(object msg);

    public abstract class AbstractRedisOperate
    {
        protected RedisCallback m_callback;
        protected object m_result;
        public string ErrorText;
        private ConnectionMultiplexer _conn;
        public JavaScriptSerializer JsonSerialize = new JavaScriptSerializer();
        protected ConnectionMultiplexer Conn
        {
            get { return _conn; }
        }

        internal void Init()
        {
            _conn = RedisManager.Instance.Conn;
        }

        public void OnCall(RedisCallback callback)
        {
            m_callback = callback;
        }

        public void PostUpdate()
        {
            if (m_callback!=null)
            {
                m_callback(m_result);
            }
        }

        abstract public bool Execute();

        public string ErrorLogText(Exception exception)
        {
            string logText = string.Empty;

            if (_conn == null)
            {
                logText = "Redis connect is null: ";
            }
            else if(!_conn.IsConnected)
            {
                logText = "Redis is reconnecting:";
            }
            return string.Format("{0}{1}", logText, exception.ToString()); ;
        }


        public string MakeKey(string key, string suffix)
        {
            return string.Format(key, suffix);
        }

        public string MakeKey(string key, params object[] args)
        {
            return string.Format(key, args);
        }

    }
}
