using StackExchange.Redis;


namespace RedisUtility
{
    public class RedisConfigOptions
    {
        private static string _ip;
        private static string _password;
        private static int _port;
        private static int _dbNum;
        public static int DbNum
        { get { return _dbNum; } }
        private static ConfigurationOptions _config;
        public static ConfigurationOptions Config
        { get { return _config; } }

        public static bool Init(string ip, string pw, int port, int dbNum)
        {
            _config = new ConfigurationOptions()
            {
                //    EndPoints =
                // {
                //     { "127.0.0.1", 6379 },
                // },
                //    //CommandMap = CommandMap.Create(new HashSet<string>
                //    // { // EXCLUDE a few commands
                //    //     "INFO", "CONFIG", "CLUSTER",
                //    //     "PING", "ECHO", "CLIENT"
                //    // }, available: false),
                //    //KeepAlive = 180, 
                //    //DefaultVersion = new Version(2, 8, 8),
                //ConnectRetry = 1,
                ConnectTimeout = 60000,
                //    Password = "root"
            };
            _ip = ip;
            _password = pw;
            _port = port;
            _dbNum = dbNum;

            _config.EndPoints.Clear();
            _config.EndPoints.Add(ip, port);
            _config.Password = pw;
            return true;
        }

    }
}
