using Logger;
using System;
using System.Collections.Generic;

namespace PressureTestToolLib
{
    public partial class Client
    {
        HandlerPool handlerList = new HandlerPool();
        LogicManager logicManager = new LogicManager();
        public DateTime lastLoopExecTime = DateTime.MinValue;
        public int loopExecInterval = 200; //ms

        public void AddHandler(LogicType type, List<string> paramList)
        {
            AbstractHandler handler = logicManager.GetHandler(type);
            if (handler != null)
            {
                handler.SetOwner(this);
                handler.SetParams(paramList);
                handlerList.AddHandler(type, handler);
            }
            else
            {
                Log.ErrorLine("add requst fail:requst type {0} params {1}", type,paramList.ToString());
            }
        }

        public void ClearHandler()
        {
            handlerList.Clear();
        }

        public void DoRequest()
        {
            handlerList.DoHandler();
        }

        public void SetLoopExecIntervalSec(int millionsec)
        {
            lock (this)
            {
                loopExecInterval = millionsec;
            }
        }
    }


 
}
