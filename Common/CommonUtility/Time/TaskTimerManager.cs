using System.Collections.Generic;
using System.Timers;

namespace CommonUtility
{
    public class TaskTimerManager
    {
        private int uid = 0;
        private Queue<int> executionQueue = new Queue<int>();
        private Queue<string> exceptionLogQueue = new Queue<string>();
        private Dictionary<int, TaskTimerQuery> writeQueue = new Dictionary<int, TaskTimerQuery>();
        public void Call(TaskTimerQuery query, TaskTimerCallback callback = null)
        {
            query.QueryId = GetNewQueryId();

            query.OnCall(callback);

            query.TaskTimer = new Timer();
            query.TaskTimer.Elapsed += (obj, e) => Add(query.QueryId);
            query.TaskTimer.AutoReset = false; //TODO: 循环执行暂不支持
            query.TaskTimer.Interval = query.Interval > 0 ? query.Interval : 100;
            query.TaskTimer.Enabled = true;

            lock (writeQueue)
            {
                AddTaskTimerQuery(query);
            }
        }

        public void AddTaskTimerQuery(TaskTimerQuery query)
        {
            TaskTimerQuery tempQiery;
            if (writeQueue.TryGetValue(query.QueryId, out tempQiery))
            {
                //重复
                tempQiery.TaskTimer.Stop();
                tempQiery.TaskTimer.Close();
                AddExceptionLog(string.Format("TaskTimerManager add task error: same id {0} temp {1}  mew {2}",
                                query.QueryId, tempQiery.Interval, query.Interval));
            }
            writeQueue[query.QueryId] = query;
        }

        private TaskTimerQuery GetTaskTimerQuery(int id)
        {
            TaskTimerQuery query;
            writeQueue.TryGetValue(id, out query);
            return query;
        }

        public bool RemoveTaskTimerQuery(int id)
        {
            TaskTimerQuery tempQiery;
            if (writeQueue.TryGetValue(id, out tempQiery))
            {
                tempQiery.TaskTimer.Stop();
                tempQiery.TaskTimer.Close();
            }
            return writeQueue.Remove(id);
        }
        private int GetNewQueryId()
        {
            if (uid == int.MaxValue)
            {
                uid = 0;
            }
            return ++uid;
        }
        public void Stop()
        {
            lock (writeQueue)
            {
                foreach (var item in writeQueue)
                {
                    TaskTimerQuery query = item.Value;
                    query.TaskTimer.Stop();
                    query.TaskTimer.Close();
                }
                writeQueue.Clear();
            }
        }
        private void Add(int query)
        {
            lock (executionQueue)
            {
                executionQueue.Enqueue(query);
            }
        }

        public Queue<TaskTimerQuery> GetPostUpdateQueue()
        {
            Queue<TaskTimerQuery> ret = new Queue<TaskTimerQuery>();
            lock (executionQueue)
            {
                while (executionQueue.Count > 0)
                {
                    int queryId = executionQueue.Dequeue();
                    TaskTimerQuery query = GetTaskTimerQuery(queryId);
                    if (query != null)
                    {
                        ret.Enqueue(query);

                        query.TaskTimer.Stop();
                        query.TaskTimer.Close();
                        writeQueue.Remove(queryId);
                    }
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
    }
}
