namespace Logger
{
	public static class Log
	{
		private static ILogger logger = new DeafaultLogger();

        public static void Write(object obj)
		{
			logger.Write(obj);
		}

        public static void Write(string obj)
        {
            logger.Write((object)obj);
        }

        public static void Write(string format, params object[] args)
		{
			logger.Write(format, args);
		}
		public static void WriteLine(object obj)
		{
			logger.WriteLine(obj);
		}
		public static void WriteLine(string format, params object[] args)
		{
			logger.WriteLine(format, args);
		}

        public static void Debug(string obj)
        {
            logger.Debug((object)obj);
        }

        public static void Debug(string format, params object[] args)
        {
            logger.Debug(format, args);
        }
        public static void DebugLine(object obj)
        {
            logger.DebugLine((object)obj);
        }
        public static void DebugLine(string format, params object[] args)
        {
            logger.DebugLine(format, args);
        }

        public static void Warn(object obj)
		{
			logger.Warn(obj);
		}

        public static void Warn(string obj)
        {
            logger.Warn((object)obj);
        }

        public static void Warn(string format, params object[] args)
		{
			logger.Warn(format, args);
		}
		public static void WarnLine(object obj)
		{
			logger.WarnLine(obj);
		}

		public static void WarnLine(string format, params object[] args)
		{
			logger.WarnLine(format, args);
		}

        public static void Alert(object obj)
        {
            logger.Alert(obj);
        }

        public static void Alert(string obj)
        {
            logger.Alert((object)obj);
        }

		public static void Alert(string format, params object[] args)
        {
            logger.Alert(format, args);
        }

		public static void ExcepLine(object obj)
        {
            logger.AlertLine(obj);
        }
        public static void ExcepLine(string format, params object[] args)
        {
            logger.AlertLine(format, args);
        }

		public static void Error(object obj)
		{
			logger.Error(obj);
		}

        public static void Error(string obj)
        {
            logger.Error((object)obj);
        }

		public static void Error(string format, params object[] args)
		{
			logger.Error(format, args);
		}

		public static void ErrorLine(object obj)
		{
			logger.ErrorLine(obj);
		}

		public static void ErrorLine(string format, params object[] args)
		{
			logger.ErrorLine(format, args);
		}

        public static void Info(object obj)
        {
            logger.Info(obj);
        }

        public static void Info(string obj)
        {
            logger.Info((object)obj);
        }

        public static void Info(string format, params object[] args)
        {
            logger.Info(format, args);
        }

        public static void Close()
		{
			logger.Close();
		}

		public static void SetGlobalLogger(ILogger logger)
		{
            if (logger == null)
            {
                Log.logger = new DeafaultLogger();
            }
            else
            {
                Log.logger = logger;
            }
        }
	}
}