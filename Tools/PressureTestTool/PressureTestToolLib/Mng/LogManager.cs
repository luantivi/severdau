using System;
using Logger;
using Logger;
using ProtocolCatchMsgLogLib;
using UtilityLibrary;

namespace PressureTestToolLib
{
    public class LogManager : Singleton<LogManager>, ILoggerTimestamp
    {
        public void Init(int id)
        {
            string statLogPrefix = "pressure";

            var logger = new PressureTestLogger("PressureLog");
            logger.Init(statLogPrefix, true, false);
            Log.SetGlobalLogger(logger);

            var parserLogger = new MsgCatchLogger(this);
            parserLogger.Init(statLogPrefix, false, false);
            MsgCatchLog.SetGlobalLogger(parserLogger);

            var streamLogger = new StreamCatchLogger(this);
            streamLogger.Init(statLogPrefix, false, false);
            StreamCatchLog.SetGlobalLogger(streamLogger);

            Log.WriteLine("Init Log success!");
        }

        public DateTime Now()
        {
            return DateTime.Now;
        }

        public string NowString()
        {
            return DateTime.Now.ToString();
        }
    }
}
