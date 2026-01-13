using CustomEventSystem;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace CustomEventSystem
{
    public class CustomEventListener
    {
        public CustomEventListener() { }

        public delegate void EventListenerDelegate(object evt);
        public event EventListenerDelegate OnEvent;

        public void Excute(object evtParams)
        {
            if (OnEvent != null)
            {
                this.OnEvent(evtParams);
            }
        }
    }

    public class EventManager
    {
        private Dictionary<string, CustomEventListener> eventListenerDict = new Dictionary<string, CustomEventListener>();
        private short mEventIndex = 0;
        private Dictionary<short, string> eventDict = new Dictionary<short, string>();
        private Dictionary<string, string> eventName2Value = new Dictionary<string, string>();

        public Dictionary<short, string> GetEventDefDict()
        {
            return eventDict;
        }

        public Dictionary<string, string> GetEventName2Value()
        {
            return eventName2Value;
        }

        public void AddListener(string eventType, CustomEventListener.EventListenerDelegate callback)
        {
            if (!eventListenerDict.ContainsKey(eventType))
            {
                eventListenerDict.Add(eventType, new CustomEventListener());
            }
            eventListenerDict[eventType].OnEvent += callback;
        }

        public void RemoveListener(string eventType, CustomEventListener.EventListenerDelegate callback)
        {
            if (eventListenerDict.ContainsKey(eventType))
            {
                eventListenerDict[eventType].OnEvent -= callback;
                callback = null;
            }
        }

        public void Dispatch(string eventType, object eventParams = null)
        {
            if (eventListenerDict.ContainsKey(eventType))
            {
                CustomEventListener eventListener = eventListenerDict[eventType];
                if (eventListener == null) return;
                eventListener.Excute(eventParams);
            }
        }

        public bool HasListener(string eventType)
        {
            return eventListenerDict.ContainsKey(eventType);
        }
    }
}


