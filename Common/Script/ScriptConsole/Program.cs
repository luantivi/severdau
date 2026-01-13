//using CommonUtility;
//using ScriptFunctions;
//using ScriptInterfaces;
//using ScriptWrapper;
//using System;
//using System.Collections.Concurrent;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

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

    [DataContract]
    class queryInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public string apiName;
        [DataMember(Order = 1, IsRequired = true)]
        public string version;
        [DataMember(Order = 2, IsRequired = true)]
        public Data11 data;
        [DataMember(Order = 3, IsRequired = true)]
        public string sign;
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

    [DataContract]
    class Data11
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int serverId;
        [DataMember(Order = 1, IsRequired = true)]
        public int roleId;
        [DataMember(Order = 0, IsRequired = true)]
        public int channelID;
    }


    static void Main(string[] args)
    {
        //string textCheckUrl = "http://127.0.0.1:7802/?password=ledo1ONxlNxo1&cmd=allzoneinfo&args=0_0";
        string textCheckUrl = "http://127.0.0.1:8890";
        //string textCheckUrl = "http://global02.dlhf.51aiwan.com:8890/vmall";
        // string textCheckUrl = "http://121.36.98.116:8000/gmselect/";
        // string textCheckUrl = "http://8.131.51.119:30901/sensitive/wholeTextCheck";

        HttpClient client = new HttpClient();

        //Get
        queryInfo queryInfo = GetQueryInfo("queryServerList");
        HttpContent content = GetHttpContent(queryInfo);

        Dictionary<string, object> dic = new Dictionary<string, object>();
        dic.Add("uid", "3");
        dic.Add("game_id", "default");
        dic.Add("cp_server_id", "1001");
        dic.Add("role_id", "1001000039");
        dic.Add("pay_mode", "106");
        dic.Add("product_id", "6160");
        dic.Add("sign", "11111");
        GET(textCheckUrl + @"/?uid=0&sign=44534562f710ae035dc0a3e813842a53&game_id=6362", client, dic);

        //HttpPSOT(textCheckUrl, client, dic);







        //queryInfo queryInfo = GetQueryInfo("queryRoleInfo");
        //queryInfo queryInfo = GetQueryInfo("queryServerList");
        //HttpContent content = GetHttpContent(queryInfo);

        //var info = CreateTextCheckParameters();
        //var jser = new JavaScriptSerializer();
        //string js = jser.Serialize(info);

        //HttpContent content = new StringContent(js);
        // content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");


        //string packageSerial = "dldldszl-20210408";
        //string token = "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJleHAiOjE3MTI1NzI1ODU3OTksInBheWxvYWQiOiJ7XCJpZFwiOjAsXCJnYW1lTmFtZVwiOlwi5paX572X5aSn6ZmGLeaWl-elnuWGjeS4tFwiLFwicGFja2FnZVNlcmlhbFwiOlwiZGxkbGRzemwtMjAyMTA0MDhcIixcInNlbnNpdGl2ZUtleVwiOlwiZHN6bC10ZXN0XCIsXCJ2YWxpZERhdGVcIjoxNzEyNTcyNTg1Nzk5fSJ9.Ok92ynK47t7KzpO7Apj1xEn2MFprXillqk0NG8dVtrM";

        //string gamename = "游戏名";
        //string key = "（密钥）随意文本";
        //int timeout = 1000;


        //client.DefaultRequestHeaders.Add("token", token);
        //client.DefaultRequestHeaders.Add("packageSerial", packageSerial);
        //client.Timeout = TimeSpan.FromMilliseconds(1000);
        //由HttpClient发出异步Post请求
        //HttpPSOT(textCheckUrl, client, content);
        Console.ReadLine();
    }
    private static async Task GET(string textCheckUrl, HttpClient client, Dictionary<string, object> dic)
    {
        DateTime time1 = DateTime.Now;
        try
        {
            //#region 添加Post 参数
            StringBuilder builder = new StringBuilder();
            builder.Append(textCheckUrl);
            //if (dic.Count > 0)
            //{
            //    builder.Append("?");
            //    int i = 0;
            //    foreach (var item in dic)
            //    {
            //        if (i > 0)
            //            builder.Append("&");
            //        builder.AppendFormat("{0}={1}", item.Key, item.Value);
            //        i++;
            //    }
            //}
           

            var res = await client.GetAsync(builder.ToString());
            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                string str = res.Content.ReadAsStringAsync().Result;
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

    private static async Task HttpPSOT(string textCheckUrl, HttpClient client, Dictionary<string, object> dic)
    {
        DateTime time1 = DateTime.Now;
        try
        {
            //#region 添加Post 参数
            StringBuilder builder = new StringBuilder();
            builder.Append(textCheckUrl);
            if (dic.Count > 0)
            {
                builder.Append("?");
                int i = 0;
                foreach (var item in dic)
                {
                    if (i > 0)
                        builder.Append("&");
                    builder.AppendFormat("{0}={1}", item.Key, item.Value);
                    i++;
                }
            }
            HttpContent content = new StringContent(builder.ToString());
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            var res = await client.PostAsync(builder.ToString(), content);
            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                string str = res.Content.ReadAsStringAsync().Result;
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

        info.version = "1.0";
        info.data = new Data11();

        info.data.channelID = 2001;
        switch (info.apiName)
        {
            case "queryRoleInfo":
                //info.data.serverId = 13021;
                //info.data.roleId = 1302100271;
                info.data.serverId = 1001;
                info.data.roleId = 1001000002;
                break;
            case "queryServerList":
                break;
            default:
                break;
        }
        return info;
    }

    private static HttpContent GetHttpContent(queryInfo info)
    {
        var jser = new JavaScriptSerializer();
        string js = jser.Serialize(info.data);
        string key = "75d4hTB&^#Moap28sr";

        MD5 md5 = new MD5CryptoServiceProvider();
        byte[] src = Encoding.UTF8.GetBytes($"{js}{key}");
        byte[] res = md5.ComputeHash(src);
        info.sign = BitConverter.ToString(res).Replace("-", "").ToLower();

        //帮HttpClient热身
        //client.SendAsync(new HttpRequestMessage
        //{
        //    Method = new HttpMethod("HEAD"),
        //    RequestUri = new Uri(textCheckUrl + "/")
        //})
        //  .Result.EnsureSuccessStatusCode();
        string infoStr = jser.Serialize(info);

        //string infoStr = "{'apiName':'queryRoleInfo','version':'1.0','data':'{\'serverId\':\'5652\',\'roleId\':\'565201597\'}','sign':'bbc2443c137c38b0000cf45d7c4b1b08'}";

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
}

namespace ScriptConsole
{
}
