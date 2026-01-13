using System;
using System.Collections.Generic;

namespace PressureTestToolLib
{
    class HandlerPool
    {
        private List<LogicType> removeList = new List<LogicType>();
        private Dictionary<LogicType, AbstractHandler> handlers = new Dictionary<LogicType, AbstractHandler>();
        private Dictionary<LogicType, AbstractHandler> deal_handlers = new Dictionary<LogicType, AbstractHandler>();

        public void AddHandler(LogicType type, AbstractHandler request)
        {
            lock (handlers)
            {
                if (!handlers.ContainsKey(type))
                {
                    handlers.Add(type, request);
                }
            }
        }

        public void DoHandler()
        {
            lock (handlers)
            {
                foreach (var it in handlers)
                {
                    deal_handlers.Add(it.Key,it.Value);
                }
                handlers.Clear();
            }
            foreach (var it in deal_handlers)
            {
                it.Value.Run();
                if (it.Value.IsLoop)
                {
                }
                else
                {
                    removeList.Add(it.Key);
                }
            }
            foreach (var r in removeList)
            {
                deal_handlers.Remove(r);
            }
            removeList.Clear();
        }

        internal void Clear()
        {
            lock (handlers)
            {
                handlers.Clear();
            }
            deal_handlers.Clear();
            removeList.Clear();
        }
    }
}
