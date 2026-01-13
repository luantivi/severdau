using StackExchange.Redis;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RedisUtility
{
    public partial class RedisOperateQueue
    {
        public class ReconnectRecord
        {
            public double TryConnectTime = 0.0;
            public double MaxConnectTime;
            public bool NeedReconnect = false;
            public void Init(double max_connect_time)
            {
                TryConnectTime = 0.0;
                MaxConnectTime = max_connect_time;
                NeedReconnect = false;
            }

            public void Reset()
            {
                TryConnectTime = 0.0;
                NeedReconnect = false;
            }
        }

        public ReconnectRecord ReconnectInfo;


        private Queue<AbstractRedisOperate> saveQueue;
        private Queue<AbstractRedisOperate> executionQueue = new Queue<AbstractRedisOperate>();
        private Queue<AbstractRedisOperate> postUpdateQueue = new Queue<AbstractRedisOperate>();

        private Queue<string> exceptionLogQueue = new Queue<string>();

        public bool Opened = false;

        public bool Init()
        {
            // 重连等待时间 60s
            ReconnectInfo = new ReconnectRecord();
            ReconnectInfo.Init(60 * 1000);
            saveQueue = new Queue<AbstractRedisOperate>();
            postUpdateQueue = new Queue<AbstractRedisOperate>();

            Opened = true;

            return true;
        }

        public bool Exit()
        {
            Opened = false;
            return true;
        }

        public void Add(AbstractRedisOperate query)
        {
            query.Init();
            lock (saveQueue)
            {
                saveQueue.Enqueue(query);
            }
        }

        public void Call(AbstractRedisOperate query, RedisCallback callback = null)
        {
            query.OnCall(callback);
            Add(query);
        }


        // Asynchronous
        public double lasttime;
        double totaltime;

        public void Run()
        {
            var tempPostUpdateQueue = new Queue<AbstractRedisOperate>();
            var time = new CommonUtility.Time();
            time.Init();
            while (Opened)
            {
                var dt = time.Update();
                lasttime = dt.TotalMilliseconds;

                if (lasttime > 1)
                {
                    Thread.Sleep(0);
                }
                else
                {
                    Thread.Sleep(1);
                }

                if (totaltime > 10000)
                {
                    totaltime = 0;
                }
                else
                {
                    totaltime += lasttime;
                }
                if (!RedisManager.Instance.Conn.IsConnected)
                {
                    ReconnectInfo.NeedReconnect = true;
                }
                lock (ReconnectInfo)
                {
                    if (ReconnectInfo.NeedReconnect)
                    {
                        string log = String.Format("disconnect from redis {0}, esplased {1} ms", RedisManager.Instance.Conn, ReconnectInfo.TryConnectTime);
                        AddExceptionLog(log);

                        ReconnectInfo.TryConnectTime += lasttime;
                        if (RedisManager.Instance.Conn.IsConnected)
                        {
                            ReconnectInfo.Reset();
                        }
                        else
                        {
                            AddExceptionLog();
                        }
                    }
                    else
                    {
                        try
                        {
                            lock (saveQueue)
                            {
                                if (saveQueue.Count == 0)
                                {
                                    continue;
                                }
                                while (saveQueue.Count > 0)
                                {
                                    AbstractRedisOperate query = saveQueue.Dequeue();
                                    executionQueue.Enqueue(query);
                                }
                            }


                            while (executionQueue.Count != 0)
                            {
                                var query = executionQueue.Dequeue();
                                bool success = query.Execute();
                                if (!success)
                                {
                                    if (query.ErrorText!=null)
                                    {
                                        AddExceptionLog(query.ErrorText);
                                    }
                                }
                                tempPostUpdateQueue.Enqueue(query);
                            }

                            lock (postUpdateQueue)
                            {
                                while (tempPostUpdateQueue.Count != 0)
                                {
                                    postUpdateQueue.Enqueue(tempPostUpdateQueue.Dequeue());
                                }
                            }
                            tempPostUpdateQueue.Clear();
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.ToString());
                        }
                    }
                }
            }
        }


        public Queue<AbstractRedisOperate> GetPostUpdateQueue()
        {
            Queue<AbstractRedisOperate> ret = new Queue<AbstractRedisOperate>();
            lock (postUpdateQueue)
            {
                while (postUpdateQueue.Count > 0)
                {
                    AbstractRedisOperate query = postUpdateQueue.Dequeue();
                    ret.Enqueue(query);
                }
            }
            return ret;
        }

        public Queue<string> GetExceptionLogQueue()
        {
            Queue<string> ret = new Queue<string>();
            lock (exceptionLogQueue)
            {
                if (exceptionLogQueue.Count != 0)
                {
                    ret = exceptionLogQueue;
                    exceptionLogQueue = new Queue<string>();
                }
            }
            return ret;
        }

        public void AddExceptionLog(string log="")
        {
            lock (exceptionLogQueue)
            {
                exceptionLogQueue.Enqueue(log);
            }
        }


    }
}
