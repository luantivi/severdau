using CommonUtility;
using StackExchange.Redis;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class RedisErrorMark
    {
        public double ErrorStartTime = 0.0;
        public double ErrorDeltaTime = 0.0;
        public double ErrorMaxTime = 0.0;

        public void Init()
        {
            ErrorStartTime = 0.0;
            ErrorDeltaTime = 10000;
            ErrorMaxTime = 60000;
        }

        public bool CheckShutDown(DateTime now, string errLog)
        {
            if (errLog.Contains("CLUSTERDOWN"))//e.Message = "CLUSTERDOWN The cluster is down";  发现这个集群错误时候，做的处理
            {
                double dNow = Timestamp.GetUnixTimeStamp(now);
                double dDelta = dNow - ErrorStartTime;

                if (dDelta > ErrorMaxTime)
                {
                    if (dDelta < ErrorMaxTime + ErrorDeltaTime)
                    {
                        return true;
                    }
                    else
                    {
                        ErrorStartTime = dNow;
                        return false;
                    }
                }
            }
            return false;
        }
    }
    public class RedisManager
    {
        private static RedisManager _instance;
        private static readonly object Locker = new object();

        private ConnectionMultiplexer _conn;
        public ConnectionMultiplexer Conn
        {
            get {
                if (_conn == null )
                {
                    _conn = GetConnection();
                }
                else if(!_conn.IsConnected)
                {
                    ReConnection();
                }
                return _conn;
            }
        }

        /// <summary>
        /// 单例获取
        /// </summary>
        public static RedisManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (Locker)
                    {
                        if (_instance == null )
                        {
                            _instance = new RedisManager();
                        }
                    }
                }
                return _instance;
            }
        }

        private ConnectionMultiplexer GetConnection()
        {
            var connect = ConnectionMultiplexer.Connect(RedisConfigOptions.Config);

            //注册如下事件
            connect.ConnectionFailed += MuxerConnectionFailed;
            connect.ConnectionRestored += MuxerConnectionRestored;
            connect.ErrorMessage += MuxerErrorMessage;
            connect.ConfigurationChanged += MuxerConfigurationChanged;
            connect.HashSlotMoved += MuxerHashSlotMoved;
            connect.InternalError += MuxerInternalError;
            return connect;
        }

        private void ReConnection()
        {
            //Task<ConnectionMultiplexer> connectTask = ConnectionMultiplexer.ConnectAsync(RedisConfigOptions.Config);
            //connectTask.ContinueWith(task => 
            //{
            //    _conn.
            //});
        }

        #region 事件

        /// <summary>
        /// 配置更改时
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MuxerConfigurationChanged(object sender, EndPointEventArgs e)
        {
            //Console.WriteLine("Configuration changed: " + e.EndPoint);
            //Log.WarnLine("Configuration changed: {0}", e.EndPoint);
        }

        /// <summary>
        /// 发生错误时
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MuxerErrorMessage(object sender, RedisErrorEventArgs e)
        {
            //Console.WriteLine("ErrorMessage: " + e.Message);
            //Log.ErrorLine("ErrorMessage: {0}", e.Message);
        }

        /// <summary>
        /// 重新建立连接之前的错误
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MuxerConnectionRestored(object sender, ConnectionFailedEventArgs e)
        {
            //Console.WriteLine("ConnectionRestored: " + e.EndPoint);
            //Log.ErrorLine("ConnectionRestored:{0} ", e.EndPoint);
        }

        /// <summary>
        /// 连接失败 ， 如果重新连接成功你将不会收到这个通知
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MuxerConnectionFailed(object sender, ConnectionFailedEventArgs e)
        {
            //Console.WriteLine("Reconnect：Endpoint failed: " + e.EndPoint + ", " + e.FailureType + (e.Exception == null ? "" : (", " + e.Exception.Message)));
            //Log.ErrorLine("Reconnect：Endpoint failed: {0},{1}:{2}", e.EndPoint, e.FailureType, (e.Exception == null ? "" : e.Exception.Message));
        }

        /// <summary>
        /// 更改集群
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MuxerHashSlotMoved(object sender, HashSlotMovedEventArgs e)
        {
            //Console.WriteLine("HashSlotMoved:NewEndPoint" + e.NewEndPoint + ", OldEndPoint" + e.OldEndPoint);
            //Log.WarnLine("HashSlotMoved:NewEndPoint {0}, OldEndPoint {1}", e.NewEndPoint, e.OldEndPoint);
        }

        /// <summary>
        /// redis类库错误
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MuxerInternalError(object sender, InternalErrorEventArgs e)
        {
            //Console.WriteLine("InternalError:Message" + e.Exception.Message);
            //Log.ErrorLine("InternalError:Message {0}", e.Exception.Message);
        }
        #endregion 事件
    }
}
