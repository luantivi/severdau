using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    /// <summary>
    /// 解析
    /// </summary>
    public static class Parse
    {
        /// <summary>
        /// 解析属性
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        static public List<KeyValuePair<int, float>> ParseInt_Float(string value)
        {
            var temp = new List<KeyValuePair<int, float>>();
            //拆开字符串
            string[] resourceList = value.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var item in resourceList)
            {
                //取出单个设置
                string[] resource = item.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                var pair = new KeyValuePair<int, float>(resource[0].ToInt(), resource[1].ToFloat());
                temp.Add(pair);
            }

            return temp;
        }

        static public List<KeyValuePair<int, int>> ParseInt_Int(string value)
        {
            var temp = new List<KeyValuePair<int, int>>();
            //拆开字符串
            string[] resourceList = value.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var item in resourceList)
            {
                //取出单个设置
                string[] resource = item.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                var pair = new KeyValuePair<int, int>(resource[0].ToInt(), resource[1].ToInt());
                temp.Add(pair);
            }

            return temp;
        }

        static public List<int[]> Parse_Arr_Int(string value)
        {
            var temp = new List<int[]>();
            //拆开字符串
            string[] resourceList = value.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var item in resourceList)
            {
                //取出单个设置
                string[] resource = item.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                var pair = new int[]{resource[0].ToInt(), resource[1].ToInt()};
                temp.Add(pair);
            }

            return temp;
        }

        static public List<string[]> Parse_Arr_String(string value)
        {
            var temp = new List<string[]>();
            //拆开字符串
            string[] resourceList = value.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var item in resourceList)
            {
                //取出单个设置
                string[] resource = item.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                var pair = new string[]{resource[0], resource[1]};
                temp.Add(pair);
            }
            return temp;
        }


        static public List<KeyValuePair<int, string>> ParseInt_String(string value)
        {
            var temp = new List<KeyValuePair<int, string>>();
            //拆开字符串
            string[] resourceList = value.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var item in resourceList)
            {
                //取出单个设置
                string[] resource = item.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                var pair = new KeyValuePair<int, string>(resource[0].ToInt(), resource[1]);
                temp.Add(pair);
            }

            return temp;
        }


        static public List<KeyValuePair<string, int>> ParseString_Int(string value)
        {
            var temp = new List<KeyValuePair<string, int>>();
            //拆开字符串
            string[] resourceList = value.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var item in resourceList)
            {
                //取出单个设置
                string[] resource = item.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                var pair = new KeyValuePair<string, int>(resource[0], resource[1].ToInt());
                temp.Add(pair);
            }

            return temp;
        }

        static public List<KeyValuePair<string, float>> ParseString_Float(string value)
        {
            var temp = new List<KeyValuePair<string, float>>();
            //拆开字符串
            string[] resourceList = value.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var item in resourceList)
            {
                //取出单个设置
                string[] resource = item.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                var pair = new KeyValuePair<string, float>(resource[0], resource[1].ToFloat());
                temp.Add(pair);
            }

            return temp;
        }


        public static int ToInt(this char value)
        {
            try
            {
                return int.Parse(value.ToString());
            }
            catch (System.Exception)
            {
                return 0;
            }
        }
        public static int ToInt(this string value)
        {
            try
            {
                return int.Parse(value);
            }
            catch (System.Exception)
            {
                return 0;
            }
        }

        public static float ToFloat(this string value)
        {
            try
            {
                return float.Parse(value);
            }
            catch (System.Exception)
            {
                return 0;
            }
        }

        public static bool ToBool(this string value)
        {
            try
            {
                return bool.Parse(value);
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        public static string ToString(this Dictionary<int, int> dic, string first, string second)
        {
            if (dic.Count == 0) return string.Empty;
            string[] pairList = new string[dic.Count];
            int index = 0;
            foreach (var kv in dic)
            {
                pairList[index] =$"{kv.Key}{second}{kv.Value}";
                index++;
            }
            return string.Join(first, pairList);
        }
    }



    public enum PredicateType
    {
        Level,
        JobLevel,
        Task,
        VipLevel,
    }

    public interface IReason
    {
        PredicateType Type { get; set; }
        int LimitValue { get; set; }
    }
}
