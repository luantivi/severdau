using Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class RedisOperatePool
    {
        private int poolCount = 0;
        private int index = 0;

        private List<RedisOperateQueue> redisQueryList = new List<RedisOperateQueue>();

        public List<RedisOperateQueue> RedisQueryList
        {
            get { return redisQueryList; }
        }

        private List<Thread> redisThreadList = new List<Thread>();

        public RedisOperatePool(int cout=1)
        {
            poolCount = cout;
            for (int i = 0; i < poolCount; i++)
            {
                RedisOperateQueue redis = new RedisOperateQueue();
                redis.Init();
                redisQueryList.Add(redis);
            }
        }

        //private string ip;
        //private string password;
        //private int port;
        //private int dbNum;

        public bool Init(string ip,string pw, int port,int dbNum)
        {
            //this.ip = ip;
            //password = pw;
            //this.port = port;
            //this.dbNum = dbNum;


            foreach (var redis in redisQueryList)
            {
                Thread redisThread = new Thread(redis.Run);
                redisThreadList.Add(redisThread);
                redisThread.Start();
            }
            return true;
        }

        public void Abort()
        {
            foreach (var thread in redisThreadList)
            {
                thread.Abort();
            }
            redisThreadList.Clear();
        }

        public bool Exit()
        {
            foreach (var redis in redisQueryList)
            {
                redis.Exit();
            }
            return true;
        }
        
        public int Call(AbstractRedisOperate query,RedisCallback callBack = null)
        {
            int redisIndex = GetRedisIndex();
            redisQueryList[redisIndex].Call(query, callBack);
            return redisIndex;
        }

        public int GetRedisIndex()
        {
            index++;
            if (index >= 10000)
            {
                index = 0;
            }
            return index % redisQueryList.Count;
        }


        public void Update()
        {
            foreach (var oq in RedisQueryList)
            {
                var queue = oq.GetPostUpdateQueue();
                while (queue.Count != 0)
                {
                    try
                    {
                        var oprate = queue.Dequeue();
                        oprate.PostUpdate();
                    }
                    catch (Exception e)
                    {
                        Log.Alert(e.ToString());
                    }
                }
            }
        }
    }
}
