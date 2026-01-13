using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using HttpClient;
using Newtonsoft.Json;

namespace HttpClient
{
    [DataContract]
    class queryInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public string apiName;
        [DataMember(Order = 1, IsRequired = true)]
        public string version;
        [DataMember(Order = 2, IsRequired = true)]
        public string data;
        [DataMember(Order = 3, IsRequired = true)]
        public string sign;
    }

    class Program
    {


        private static string Encode(string data)
        {
            if (string.IsNullOrEmpty(data))
            {
                return string.Empty;
            }
            return WebUtility.UrlEncode(data);
        }

        private static byte[] GetContentByteArray(IEnumerable<KeyValuePair<string, string>> nameValueCollection)
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (KeyValuePair<string, string> current in nameValueCollection)
            {
                if (stringBuilder.Length > 0)
                {
                    stringBuilder.Append('&');
                }

                stringBuilder.Append(Encode(current.Key));
                stringBuilder.Append('=');
                stringBuilder.Append(Encode(current.Value));
            }
            return Encoding.Default.GetBytes(stringBuilder.ToString());
        }
        public static Dictionary<String, String> CreateTextCheckParameters()
        {
            Dictionary<String, String> publicParams = new Dictionary<String, String>();

            // 1.设置公共参数
            publicParams.Add("game_name", "斗罗大陆-斗神再临");
            publicParams.Add("client_serial", "20210408001");
            publicParams.Add("client_time", DateTime.Now.ToString()); //聊天发生时间
            publicParams.Add("content", "武汉肺炎");

            publicParams.Add("#distinct_id", "20210408001");

            publicParams.Add("channel", "aaa");
            publicParams.Add("channel_type", "a");

            publicParams.Add("user_name", "aaaa");
            publicParams.Add("user_ip", "127.0.0.1");
            publicParams.Add("private_user_id", "efg");
            return publicParams;
        }

     

        private static HttpContent GetHttpContent(queryInfo info)
        {
            //帮HttpClient热身
            //client.SendAsync(new HttpRequestMessage
            //{
            //    Method = new HttpMethod("HEAD"),
            //    RequestUri = new Uri(textCheckUrl + "/")
            //})
            //  .Result.EnsureSuccessStatusCode();
            string infoStr = JsonConvert.SerializeObject(info);
            Console.WriteLine($"post:\n {infoStr}");
            //  string infoStr = "{\"apiName\":\"queryServerList\",\"version\":1.0,\"data\":{\"channelID\":2001},\"sign\":\"efb8b94885d3b59edb6dfe5914b4a6eb\"}";
            HttpContent content = new StringContent(infoStr);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            return content;
        }


        ////Async修饰的方法
        //static async Task AsyncTask()
        //{
        //    Console.WriteLine($"我是方法AsyncTask");
        //    var result = await WasteTime();
        //    Console.WriteLine(result);
        //    Console.WriteLine("我已经干完了我应该干的事情!");
        //}

        //static async Task<string> WasteTime()
        //{
        //    return await Task.Run(() =>
        //    {
        //        Thread.Sleep(1);//避免Console.WriteLine执行太快使整个程序执行起来像是同步执行的
        //        Console.WriteLine("我开始异步执行了!");
        //        Console.WriteLine("可是我啥都不想干,还是等个五秒钟就跟主线程说我做好了吧");
        //        Thread.Sleep(50000);
        //        return "我异步执行完了";
        //    });
        //}


        private static async Task NewMethod(string textCheckUrl, System.Net.Http.HttpClient client, HttpContent content)
        {
            DateTime time1 = DateTime.Now;
            try
            {
                var res = await client.PostAsync(textCheckUrl, content);
                if (res.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string str = res.Content.ReadAsStringAsync().Result;
                    Console.WriteLine($"recv:\n {str}");
                }
                else
                {
                }
            }
            catch (Exception e)
            {
                DateTime time2 = DateTime.Now;
                TimeSpan t = time2 - time1;
                throw;
            }
        }

        private static queryInfo GetQueryInfo(string apiName)
        {
            queryInfo info = new queryInfo();
            info.apiName = apiName;
            //info.version = 1.0f;
            info.version = "1";

            Dictionary<string, object> dataDic = new Dictionary<string, object>();
            switch (info.apiName)
            {
                case "queryServerList":
                    break;
                case "queryRoleInfo":
                    //info.data.serverId = 13021;
                    //info.data.roleId = 1302100271;
                    dataDic.Add("serverId", 1001);
                    dataDic.Add("roleId", 100100016);
                    break;
                case "recharge":
                    //"serverID":"1001","roleID":"1001000001","ItemID":"101","num":"20","orderNo":"1010aaa101","comment":"备注"
                    dataDic.Add("serverId", 1001);
                    dataDic.Add("roleId", 100100016);
                    dataDic.Add("ItemID", 30001); //充值档位ID(游戏道具ID，档位ID)
                    dataDic.Add("num", 10);     //(道具)数量（默认为1）
                    dataDic.Add("orderNo", "1010aaa101"); //订单号（要求cp方处理该接口业务时，对该字段做唯一性要求，避免产生一笔订单多次充值的可能性；如有特殊情况不能实现，请提前声明！）
                    dataDic.Add("comment", "充值备注"); //充值备注 非必须
                    break;
                default:
                    break;
            }

            info.data = JsonConvert.SerializeObject(dataDic);
            string key = "65987456123645987546213654987235";
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] src = Encoding.UTF8.GetBytes($"{info.data}{key}");
            byte[] res = md5.ComputeHash(src);
            info.sign = BitConverter.ToString(res).Replace("-", "").ToLower();
            return info;
        }


        static void Main(string[] args)
        {
            if (args == null || args.Length == 0)
            {
                return;
            }
            //string textCheckUrl = "http://127.0.0.1:7802/?password=ledo1ONxlNxo1&cmd=allzoneinfo&args=0_0";
            string textCheckUrl = "http://192.168.10.123:8890/vmall/";
           // string textCheckUrl = "http://global.dllf.51aiwan.com:8890/vmall";
            // string textCheckUrl = "http://121.36.98.116:8000/gmselect/";
            // string textCheckUrl = "http://8.131.51.119:30901/sensitive/wholeTextCheck";
            string packageSerial = "dldldszl-20210408";
            string token = "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJleHAiOjE3MTI1NzI1ODU3OTksInBheWxvYWQiOiJ7XCJpZFwiOjAsXCJnYW1lTmFtZVwiOlwi5paX572X5aSn6ZmGLeaWl-elnuWGjeS4tFwiLFwicGFja2FnZVNlcmlhbFwiOlwiZGxkbGRzemwtMjAyMTA0MDhcIixcInNlbnNpdGl2ZUtleVwiOlwiZHN6bC10ZXN0XCIsXCJ2YWxpZERhdGVcIjoxNzEyNTcyNTg1Nzk5fSJ9.Ok92ynK47t7KzpO7Apj1xEn2MFprXillqk0NG8dVtrM";

            string gamename = "游戏名";
            string key = "（密钥）随意文本";
            int timeout = 1000;
            string testStrrrr = $"got http request with apiName=queryRoleInfo,vesion=1.0,data={{\"serverId\":1001,\"roleId\":1001000001}},sign=bea62f7a786c5909b3b934ab7fcb0620";

            queryInfo queryInfo = GetQueryInfo("queryServerList");
            switch (args[0])
            {
                case "1":
                    break;
                case "2":
                    queryInfo = GetQueryInfo("queryRoleInfo");
                    break;
                case "3":
                    queryInfo = GetQueryInfo("recharge");
                    break;
            }
        

            HttpContent content = GetHttpContent(queryInfo);

            //var info = CreateTextCheckParameters();
            //var jser = new JavaScriptSerializer();
            //string js = jser.Serialize(info);

            //HttpContent content = new StringContent(js);
            // content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            //client.DefaultRequestHeaders.Add("token", token);
            //client.DefaultRequestHeaders.Add("packageSerial", packageSerial);
            //client.Timeout = TimeSpan.FromMilliseconds(1000);
            //由HttpClient发出异步Post请求
            NewMethod(textCheckUrl, client, content);


            Console.ReadLine();
            Console.WriteLine("Hello World!");
        }
    }
}
