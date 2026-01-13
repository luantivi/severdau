using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Logger;
using System;
using System.Threading;
using ServerShared;


namespace DBUtility
{
                       
    public class DBManagerPool
    {                  
        private int poolCount = 0;
        private int index = 0;
        private DBManager readDbManager = new DBManager();
        public DBManager ReadDbManager
        { get { return readDbManager; } }

        private List<DBManager> dbManagerList = new List<DBManager>();
        public List<DBManager> DBManagerList
        { get { return dbManagerList; } }

        private List<Thread> dbThreadList = new List<Thread>();
        public Dictionary<int, int> DBCallCountList = new Dictionary<int,int>();
        public Dictionary<string, int> DBCallNameList = new Dictionary<string, int>();

        private string ip;
        private string dbName;
        private string dbAccount;
        private string password;
        private string port;
        public DBManagerPool(int count)
        {
            poolCount = count;
            for (int i = 0; i < poolCount; i++)
            {
                DBManager db = new DBManager();
                dbManagerList.Add(db);
                DBCallCountList.Add(i, 0);
            }
            readDbManager = new DBManager();
        }

        public bool Init(string ip, string database, string id, string pw, string port)
        {
            this.ip = ip;
            dbName = database;
            dbAccount = id;
            password = pw;
            this.port = port;
            foreach(var db in dbManagerList)
            {
                if (db.Init(ip, database, id, pw, port) == false)
                {
                    return false;
                }
                Thread dbThread = new System.Threading.Thread(db.Run);
                dbThreadList.Add(dbThread);
                dbThread.Start();
            }

            if (readDbManager.Init(ip, database, id, pw, port))
            {
                Thread dbThread = new System.Threading.Thread(readDbManager.Run);
                dbThreadList.Add(dbThread);
                dbThread.Start();
            }
            
            return true;
        }

        public void Update()
        {
            foreach (var dbManager in DBManagerList)
            {
                try
                {
                    var queue = dbManager.GetPostUpdateQueue();
                    while (queue.Count != 0)
                    {
                        var query = queue.Dequeue();
                        query.PostUpdate();
                    }
                }
                catch (Exception e)
                {
                    Log.Alert(e.ToString());
                }
            }

            try
            {
                var queue = readDbManager.GetPostUpdateQueue();
                while (queue.Count != 0)
                {
                    var query = queue.Dequeue();
                    query.PostUpdate();
                }
            }
            catch (Exception e)
            {
                Log.Alert(e.ToString());
            }
        }

        public int Call(AbstractDBQuery query, DBCallback callback = null)
        {
            int dbIndex = 0;
            if (callback == null)
            {
                dbIndex = GetDBIndex();
                dbManagerList[dbIndex].Call(query, callback);
            }
            else
            {
                dbIndex = -1;
                readDbManager.Call(query, callback);
            }
            return dbIndex;
        }

        public int Call(AbstractDBQuery query, int force_index, DBCallback callback = null)
        {
            int dbIndex = 0;
            if (force_index > 0 && force_index < dbManagerList.Count)
            {
                dbManagerList[force_index].Call(query, callback);
                DBCallCountList[force_index]++;
            }
            else
            {
                dbManagerList[0].Call(query, callback);
                DBCallCountList[0]++;
            }
            if (DBCallNameList.ContainsKey(query.ToString()) == false)
            {
                DBCallNameList.Add(query.ToString(), 1);
            }
            else
            {
                DBCallNameList[query.ToString()]++;
            }
            return dbIndex;
        }

        public int GetNextDBIndex()
        {
            return ((index + 1 )% DBManagerList.Count);
        }

        public int GetDBIndex()
        {
            index++;
			if(index >= 10000)
			{
				index = 0;
			}
			return index % dbManagerList.Count;
        }

        public void Abort()
        {
            foreach (var thread in dbThreadList)
            {
                thread.Abort();
            }
            dbThreadList.Clear();
        }

        public bool Exit()
		{
            foreach (var db in dbManagerList)
            {
                try
                {
                    db.Exit();
                }
                catch (MySqlException e)
                {
                    Console.WriteLine(e.ToString());
                    return false;
                }
            }
            try
            {
                readDbManager.Exit();
            }
            catch (MySqlException e)
            {
                Console.WriteLine(e.ToString());
                return false;
            }
            return true;
        }

        public DBManager GetOneDBManager()
        {
            int curIndex = GetDBIndex();
            return dbManagerList[curIndex];
        }
    }

    public class DBManager
    {
        private Queue<AbstractDBQuery> saveQueue;
        private Queue<AbstractDBQuery> callQueuene = new Queue<AbstractDBQuery>();
        private Queue<AbstractDBQuery> executionQueue = new Queue<AbstractDBQuery>();
        private Queue<AbstractDBQuery> postUpdateQueue = new Queue<AbstractDBQuery>();
        private Queue<string> exceptionLogQueue = new Queue<string>();
        public bool Opened = false;
        public string ConnStr = string.Empty;

        private string ip;
        private string database;
        private string userId;
        private string password;
        private string port;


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
        public MySqlConnection Conn;
        public MySqlCommand Cmd;
        public bool Init(string ip, string database, string id, string pw, string port)
        {
            // 重连等待时间 60s
            ReconnectInfo = new ReconnectRecord();
            ReconnectInfo.Init(60 * 1000);
            saveQueue = new Queue<AbstractDBQuery>();
            postUpdateQueue = new Queue<AbstractDBQuery>();
            this.ip = ip;
            this.database = database;
            this.userId = id;
            this.password = pw;
            this.port = port;
            ConnStr = string.Format("data source={0}; database={1}; user id={2}; password={3}; port={4};max pool size=256;Charset=utf8;SslMode=None;",
                ip, database, id, pw, port);
            Conn = new MySqlConnection(ConnStr);
            Cmd = Conn.CreateCommand();
            Opened = true;
            return true;
        }

        //public bool IsDisconneted()
        //{
        //    return (conn.State == System.Data.ConnectionState.Closed || conn.State == System.Data.ConnectionState.Broken);
        //}

        public bool Exit()
        {
            Opened = false;
            return true;
        }

        public void Add(AbstractDBQuery query)
        {
            //if (query.GetName() == "DBQueryTransaction")
            //{
            //    query.Init(this);
            //}
            query.Init(this);
            lock (saveQueue)
            {
                saveQueue.Enqueue(query);
            }
        }

		public void Call(AbstractDBQuery query, DBCallback callback = null)
		{
            query.OnCall(callback);

            if (query.GetName() == "DBQueryTransaction" || callback != null)
            {
                query.Init(this);

                lock (callQueuene)
                {
                    callQueuene.Enqueue(query);
                }
            }
            else
            {
                Add(query);
            }
        }
        DBQueryTransaction addQuery; // = new DBQueryTransaction(transactionQueues);

        // Asynchronous
        public double lasttime;
        double totaltime;
		public void Run()
        {
            var tempPostUpdateQueue = new Queue<AbstractDBQuery>();
            var time = new CommonUtility.Time();
            time.Init();
            while (true)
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
                lock (ReconnectInfo)
                {
                    if ( ReconnectInfo.NeedReconnect)
                    {
                        Opened = false;
                        string log = String.Format("disconnect from db {0}, esplased {1} ms", database, ReconnectInfo.TryConnectTime);
                        AddExceptionLog(log);
                        //Console.WriteLine(log);
                        //ConnStr = string.Format("data source={0}; database={1}; user id={2}; password={3}; port={4}",
                        //    ip, database, userId, password, port);
                        ReconnectInfo.TryConnectTime += lasttime;
                        MySqlConnection conn = new MySqlConnection(ConnStr);
                        try
                        {
                            conn.Open();
                            Opened = true;
                            ReconnectInfo.Reset();
                        }
                        catch (MySqlException e)
                        {
                            Console.WriteLine(e.ToString());
                            AddExceptionLog(e.ToString());
                        }
                        finally
                        {
                           conn.Close();
                        }
                    }
                    else
                    {
                        try
                        {
                            lock (saveQueue)
                            {
                                if (saveQueue.Count >= GameConfig.DbQueueCount)
                                {
                                    addQuery = new DBQueryTransaction();
                                    addQuery.Init(this);
                                    while (saveQueue.Count > 0)
                                    {
                                        AbstractDBQuery query = saveQueue.Dequeue();
                                        addQuery.AddQuery(query);

                                        if (addQuery.QuerysCount  == GameConfig.DbTransactionCount)
                                        {
                                            //Console.WriteLine($"addQuery.QuerysCount {addQuery.QuerysCount} .........");
                                            executionQueue.Enqueue(addQuery);
                                            addQuery = new DBQueryTransaction();
                                            addQuery.Init(this);
                                        }
                                    }
                                    if (addQuery.QuerysCount > 0)
                                    {
                                        //Console.WriteLine($"addQuery.QuerysCount {addQuery.QuerysCount} .........");
                                        executionQueue.Enqueue(addQuery);
                                    }
                                }
                                else
                                {
                                    while (saveQueue.Count > 0)
                                    {
                                        AbstractDBQuery query = saveQueue.Dequeue();
                                        executionQueue.Enqueue(query);
                                    }
                                }
                            }

                            lock (callQueuene)
                            {
                                while (callQueuene.Count > 0)
                                {
                                    AbstractDBQuery query = callQueuene.Dequeue();
                                    executionQueue.Enqueue(query);
                                }
                            }

                            if (executionQueue.Count > 0)
                            {
                                if (Conn.State == System.Data.ConnectionState.Closed)
                                {
                                    Conn.Open();
                                }
                                ExecutionQueueExecute(tempPostUpdateQueue);
                            }
                            else
                            {
                                if (Conn.State == System.Data.ConnectionState.Open)
                                {
                                    Conn.Close();
                                }
                                continue;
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

        private void ExecutionQueueExecute(Queue<AbstractDBQuery> tempPostUpdateQueue)
        {
            //Console.WriteLine($"executionQueue {executionQueue.Count} start");
            while (executionQueue.Count != 0)
            {
                var query = executionQueue.Dequeue();
                try
                {
                    //query.Open();
                    query.cmd.Parameters.Clear();
                    bool success = query.Execute();
                    //Console.WriteLine($"executionQueue name {query.GetName()}");
                    if (!success)
                    {
                        if (!string.IsNullOrEmpty(query.ErrorText))
                        {
                            AddExceptionLog(query.ErrorText);
                        }
                        tempPostUpdateQueue.Enqueue(query);
                    }
                    else
                    {
                        tempPostUpdateQueue.Enqueue(query);
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                    AddExceptionLog(e.ToString());
                }
                //finally
                //{
                //    query.Close();
                //}
            }
            //Console.WriteLine($"executionQueue {executionQueue.Count} END");
        }

        public Queue<AbstractDBQuery> GetPostUpdateQueue()
		{
			Queue<AbstractDBQuery> ret = new Queue<AbstractDBQuery>();
			lock(postUpdateQueue)
			{
                while (postUpdateQueue.Count > 0)
                {
                    AbstractDBQuery query = postUpdateQueue.Dequeue();
                    ret.Enqueue(query);
                }
			}
			return ret;
		}

        public Queue<string> GetExceptionLogQueue()
        {
            Queue<string> ret;
            lock (exceptionLogQueue)
            {
                if (exceptionLogQueue.Count != 0)
                {
                    ret = exceptionLogQueue;
                    exceptionLogQueue = new Queue<string>();
                }
                else
                {
                    return null;
                }
            }
            return ret;
        }

        public void AddExceptionLog(string log)
        {
            lock (exceptionLogQueue)
            {
                exceptionLogQueue.Enqueue(log);
            }
        }

        public MySqlConnection GetOneConnection()
        {
            MySqlConnection conn = new MySqlConnection(ConnStr);
            return conn;
        }

    }
}
