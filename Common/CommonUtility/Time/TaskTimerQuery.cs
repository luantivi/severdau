using System;
using System.Timers;

namespace CommonUtility
{
    public delegate void TaskTimerCallback(object msg);

	public abstract class TaskTimerQuery
    {
        protected TaskTimerCallback m_callback;
        protected object m_result;
        public string ErrorText;
        public double Interval;
        public Timer TaskTimer;
        public int QueryId;
        public void SetInterval(double interval)
        {
            Interval = interval;
        }

        public void OnCall(TaskTimerCallback callback)
        {
            m_callback = callback;
        }

        public void PostUpdate()
        {
            if (m_callback != null)
                m_callback(m_result);
        }

        //abstract public bool Execute();


        public string ErrorLogText(Exception exception)
        {
            string logText = string.Empty;
            logText += "\r\n";
            logText += "TaskTimer ERROR" + exception.ToString() + "\r\n";
            return logText;
        }

        //public void Open()
        //{
        //    //try
        //    //{
        //    //    conn.Open();
        //    //    dbManager.ReconnectInfo.Reset();
        //    //}
        //    //catch (Exception e)
        //    //{
        //    //    dbManager.AddExceptionLog(e.ToString());
        //    //    dbManager.ReconnectInfo.NeedReconnect = true;
        //    //}
        //}

        //public void Close()
        //{
        //    //try
        //    //{
        //    //    conn.Close();
        //    //}
        //    //catch (Exception e)
        //    //{
        //    //    dbManager.AddExceptionLog(e.ToString());
        //    //}
        //}
    }
        
}