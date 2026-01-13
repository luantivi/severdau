using System;
using System.Collections.Generic;
using System.Linq;

namespace CommonUtility
{
    public static class StringSplit
    {
        #region old itemstr action:id:min:max:rate

        //public static List<int[]> GetCalculateReward(string resourceString)
        //{
        //    List<int[]> getItems = new List<int[]>();
        //    //拆开字符串
        //    string[] resourceList = resourceString.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
        //    int tempMin = -1;
        //    int tempMax = 0;
        //    int i = NewRAND.Next(0, 10000);
        //    foreach (string resourceItem in resourceList)
        //    {
        //        //取出单个设置
        //        string[] resource = resourceItem.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
        //        if (resource[1] == "1")
        //        {
        //            CheckAddItem(getItems, resource);
        //        }
        //        else if (resource[1] == "2")
        //        {
        //            tempMax = int.Parse(resource[4]);
        //            //2为所有该类型定义的物品中仅掉落一项
        //            if (tempMin < i && i <= tempMax)
        //            {
        //                //当I小于预设值时符合条件，只掉落这个档次物品，之后推出循环
        //                int count = NewRAND.Next(int.Parse(resource[2]), int.Parse(resource[3]));
        //                getItems.Add(new int[] { int.Parse(resource[0]), count });
        //                //break;
        //            }
        //            //else
        //            //{
        //            //    //当I大于预设值时，不符合这个档次，查看下一档次
        //            //    //continue;
        //            //}
        //            if (tempMax == 10000)
        //            {
        //                tempMin = -1;
        //                i = NewRAND.Next(0, 10000);
        //            }
        //            else
        //            {
        //                tempMin = tempMax;
        //            }

        //        }
        //    }
        //    return getItems;
        //}

        ////批量
        //public static Dictionary<int, int> GetBatchReward(string resourceString, int num)
        //{
        //    Dictionary<int, int> getItems = new Dictionary<int, int>();
        //    //拆开字符串
        //    string[] resources = resourceString.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
        //    List<string[]> resourceList = new List<string[]>();
        //    foreach (string resourceItem in resources)
        //    {
        //        //取出单个设置
        //        string[] resource = resourceItem.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
        //        resourceList.Add(resource);
        //    }

        //    for (int j = 0; j < num; j++)
        //    {
        //        int i = NewRAND.Next(0, 10000);
        //        foreach (var resourceItem in resourceList)
        //        {
        //            //取出单个设置
        //            string[] resource = resourceItem;
        //            if (resource[1] == "1")
        //            {
        //                CheckBatchAddItem(getItems, resource);
        //            }
        //            else if (resource[1] == "2")
        //            {
        //                if (i > int.Parse(resource[4]))
        //                {
        //                    continue;
        //                }
        //                else
        //                {
        //                    int count = NewRAND.Next(int.Parse(resource[2]), int.Parse(resource[3]));
        //                    int oldCount;
        //                    int key = int.Parse(resource[0]);
        //                    if (getItems.TryGetValue(key, out oldCount))
        //                    {
        //                        count = count + oldCount;
        //                        getItems[key] = count;
        //                    }
        //                    else
        //                    {
        //                        getItems.Add(key, count);
        //                    }
        //                    break;
        //                }
        //            }
        //        }
        //    }
        //    return getItems;
        //}

        //public static Dictionary<int, int> GetProbability(string resourceString)
        //{
        //    Dictionary<int, int> getItems = new Dictionary<int, int>();
        //    //拆开字符串
        //    string[] resourceList = resourceString.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
        //    int i = RAND.Range(0, 10000);
        //    foreach (string resourceItem in resourceList)
        //    {
        //        //取出单个设置
        //        string[] resource = resourceItem.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
        //        if (resource[0] == "1")
        //        {
        //            CheckAddItem(getItems, resource);
        //        }
        //        else if (resource[0] == "2")
        //        {
        //            //2为所有该类型定义的物品中仅掉落一项
        //            if (i > int.Parse(resource[4]))
        //            {
        //                //当I大于预设值时，不符合这个档次，查看下一档次
        //                continue;
        //            }
        //            else
        //            {
        //                //当I小于预设值时符合条件，只掉落这个档次物品，之后推出循环
        //                int count = RAND.Range(int.Parse(resource[2]), int.Parse(resource[3]));
        //                getItems.Add(int.Parse(resource[0]), count);
        //                break;
        //            }
        //        }
        //    }
        //    return getItems;
        //}

        //private static void CheckAddItem(Dictionary<int, int> getItems, string[] resource)
        //{
        //    int i = RAND.Range(0, 10000);
        //    //1为符合概率都掉落
        //    if (i <= int.Parse(resource[4]))
        //    {
        //        //当I小于预设值时符合条件，掉落物品
        //        int count = RAND.Range(int.Parse(resource[2]), int.Parse(resource[3]));
        //        getItems.Add(int.Parse(resource[0]), count);
        //    }
        //}

        //private static void CheckAddItem(List<int[]> getItems, string[] resource)
        //{
        //    int vale = int.Parse(resource[4]);
        //    if (vale < 10000)
        //    {
        //        int i = RAND.Range(0, 10000);
        //        //1为符合概率都掉落
        //        if (i <= vale)
        //        {
        //            //当I小于预设值时符合条件，掉落物品
        //            int count = RAND.Range(int.Parse(resource[2]), int.Parse(resource[3]));
        //            getItems.Add(new int[] { int.Parse(resource[0]), count });
        //        }
        //    }
        //    else
        //    {
        //        int count = RAND.Range(int.Parse(resource[2]), int.Parse(resource[3]));
        //        getItems.Add(new int[] { int.Parse(resource[0]), count });
        //    }
        //}

        //private static void CheckAddItem(List<int[]> getItems, string[] resource, double numDown, double probabilityDown)
        //{
        //    int probability = (int)(10000 * probabilityDown);
        //    int i = RAND.Range(0, probability);
        //    //1为符合概率都掉落
        //    if (i <= int.Parse(resource[4]))
        //    {
        //        //当I小于预设值时符合条件，掉落物品
        //        int count = RAND.Range(int.Parse(resource[2]), int.Parse(resource[3]));
        //        count = (int)Math.Round(count * numDown, 0);
        //        if (count > 0)
        //        {
        //            getItems.Add(new int[] { int.Parse(resource[0]), count });
        //        }
        //    }
        //}

        //private static void CheckBatchAddItem(Dictionary<int, int> getItems, string[] resource)
        //{
        //    int i = RAND.Range(0, 10000);
        //    //1为符合概率都掉落
        //    if (i <= int.Parse(resource[4]))
        //    {
        //        //当I小于预设值时符合条件，掉落物品
        //        int count = RAND.Range(int.Parse(resource[2]), int.Parse(resource[3]));
        //        int key = int.Parse(resource[0]);
        //        int oldCount;
        //        if (getItems.TryGetValue(key, out oldCount))
        //        {
        //            count = count + oldCount;
        //            getItems[key] = count;
        //        }
        //        else
        //        {
        //            getItems.Add(key, count);
        //        }
        //    }
        //}
        //public static List<int[]> GetRewardList(string resourceString, double numDown, double probabilityDown)
        //{
        //    List<int[]> getItems = new List<int[]>();
        //    //拆开字符串
        //    string[] resourceList = resourceString.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
        //    int probability = (int)(10000 * probabilityDown);
        //    int i = RAND.Range(0, probability);
        //    foreach (string resourceItem in resourceList)
        //    {
        //        //取出单个设置
        //        string[] resource = resourceItem.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
        //        if (resource[1] == "1")
        //        {
        //            CheckAddItem(getItems, resource, numDown, probabilityDown);
        //        }
        //        else if (resource[1] == "2")
        //        {
        //            //2为所有该类型定义的物品中仅掉落一项
        //            if (i > int.Parse(resource[4]))
        //            {
        //                //当I大于预设值时，不符合这个档次，查看下一档次
        //                continue;
        //            }
        //            else
        //            {
        //                //当I小于预设值时符合条件，只掉落这个档次物品，之后推出循环
        //                int count = RAND.Range(int.Parse(resource[2]), int.Parse(resource[3]));

        //                count = (int)Math.Round(count * numDown, 0);
        //                if (count > 0)
        //                {
        //                    getItems.Add(new int[] { int.Parse(resource[0]), count });
        //                }
        //                break;
        //            }
        //        }
        //    }
        //    return getItems;
        //}

        //public static string GetMonsterState(string monsterPray, string monsterState)
        //{
        //    string monsterNumbers = string.Empty;

        //    string[] monsterNumber = monsterPray.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
        //    int startNumber = int.Parse(monsterNumber[0]);
        //    int endNumebr = int.Parse(monsterNumber[1]);
        //    int grade = RAND.Range(startNumber, endNumebr);

        //    if (string.IsNullOrEmpty(monsterNumbers))
        //    {
        //        int positiveCount = 0;
        //        for (int i = 10; i > 0; i--)
        //        {
        //            if (i == 1)
        //            {
        //                if (positiveCount == 0)
        //                {
        //                    monsterNumbers += "1";
        //                    break;
        //                }
        //            }
        //            if (positiveCount >= grade)
        //            {
        //                monsterNumbers += "0";
        //            }
        //            else
        //            {
        //                if (i + positiveCount > grade)
        //                {
        //                    int state = RAND.Range(0, 1);
        //                    if (state == 0)
        //                    {
        //                        monsterNumbers += "0";
        //                    }
        //                    else
        //                    {
        //                        monsterNumbers += "1";
        //                        positiveCount++;
        //                    }
        //                }
        //                else
        //                {
        //                    monsterNumbers += "1";
        //                    positiveCount++;
        //                }
        //            }
        //        }
        //    }
        //    else
        //    {
        //        int positiveCount = 0;
        //        foreach (var item in monsterState.ToArray())
        //        {
        //            if (item == '1')
        //            {
        //                positiveCount++;
        //            }
        //        }
        //        int number = grade - positiveCount;
        //        for (int i = 10; i > 0; i--)
        //        {
        //            if (number < i)
        //            {
        //                if (monsterState.ToArray()[i - 1] == '1')
        //                {
        //                    continue;
        //                }
        //                else
        //                {
        //                    int state = RAND.Range(0, 1);
        //                    if (state == 0)
        //                    {
        //                        monsterNumbers += "0";
        //                    }
        //                    else
        //                    {
        //                        monsterNumbers += "1";
        //                        number--;
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                monsterNumbers += "1";
        //            }
        //        }
        //    }
        //    return monsterNumbers;
        //}
        #endregion


        private static char[] itemChar = new char[] { '|' };
        private static char[] splitChar = new char[] { ':' };
        public static object[] GetArgs(string argsString)
        {
            object[] args = new object[] { };
            if (!string.IsNullOrEmpty(argsString))
            {
                //拆开字符串
                string[] argsList = argsString.Split(new string[] { "|", "," }, StringSplitOptions.RemoveEmptyEntries);
                args = new object[argsList.Length];
                for (int i = 0; i < argsList.Length; i++)
                {
                    //取出单个设置
                    string[] item = argsList[i].Split(splitChar, StringSplitOptions.RemoveEmptyEntries);
                    args[i] = item[1].Trim();
                }
            }
            return args;
        }

        public static List<int> GetInts(this string resourceString)
        {
            List<int> getItems = new List<int>();
            if (string.IsNullOrEmpty(resourceString)) return getItems;

            //拆开字符串
            string[] resourceList = resourceString.Split(itemChar, StringSplitOptions.RemoveEmptyEntries);
            foreach (string resourceItem in resourceList)
            {
                if (string.IsNullOrEmpty(resourceItem)) continue;

                //取出单个设置
                getItems.Add(int.Parse(resourceItem));
            }
            return getItems;
        }


        public static List<int> ToList(this string resourceString, char split)
        {
            List<int> getItems = new List<int>();
            if (string.IsNullOrEmpty(resourceString)) return getItems;

            //拆开字符串
            string[] resourceList = resourceString.Split(new char[] {split }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string resourceItem in resourceList)
            {
                if (string.IsNullOrEmpty(resourceItem)) continue;

                //取出单个设置
                getItems.Add(int.Parse(resourceItem));
            }
            return getItems;
        }

        /// <summary>
        /// id:num
        /// </summary>
        /// <param name="resourceStr"></param>
        /// <returns></returns>
        public static Dictionary<int, int> GetKVPairs(this string resourceStr, int num = 1)
        {
            Dictionary<int, int> items = new Dictionary<int, int>();

            if (!string.IsNullOrEmpty(resourceStr))
            {
                //拆开字符串
                string[] resourceList = resourceStr.Split(itemChar, StringSplitOptions.RemoveEmptyEntries);
                foreach (string item in resourceList)
                {
                    //取出单个设置
                    string[] resource = item.Split(splitChar, StringSplitOptions.RemoveEmptyEntries);
                    items.Add(int.Parse(resource[0]), int.Parse(resource[1]) * num);
                }
            }

            return items;
        }

        public static string[] GetArray(string separator, string inputString)
        {
            if (string.IsNullOrEmpty(inputString))
            {
                return new string[] { };
            }
            string[] outputStrings = inputString.Split(new string[] { separator }, StringSplitOptions.RemoveEmptyEntries);
            return outputStrings;
        }

        public static string[] GetArrayContainNune(string separator, string inputString)
        {
            if (string.IsNullOrEmpty(inputString))
            {
                return new string[] { };
            }
            string[] outputStrings = inputString.Split(new string[] { separator }, StringSplitOptions.None);
            return outputStrings;
        }

        public static KeyValuePair<float, float> ParseToFloatPair(string str)
        {

            float key = 0f;
            float value = 0f;
            if (string.IsNullOrEmpty(str))
            {
                return new KeyValuePair<float, float>(key, value);
            }
            string[] arr = str.Split(':');
            if (arr.Length == 1)
            {
                float.TryParse(arr[0], out value);
            }
            if (arr.Length >= 2)
            {
                float.TryParse(arr[0], out key);
                float.TryParse(arr[1], out value);
            }
            return new KeyValuePair<float, float>(key, value);
        }

        private static List<int> SplitString(string str, char separator)
        {
            List<int> list = new List<int>();
            if (string.IsNullOrEmpty(str))
            {
                return list;
            }
            int value;
            foreach (var kv in str.Split(separator))
            {
                if (int.TryParse(kv, out value))
                {
                    list.Add(value);
                }
            }
            return list;
        }

        public static Dictionary<int, int> SplitString(string str)
        {
            Dictionary<int, int> dic = new Dictionary<int, int>();
            if (string.IsNullOrEmpty(str)) return dic;

            string[] first = str.Split('|');
            for (int i = 0; i < first.Length; i++)
            {
                string[] second = first[i].Split(':');
                if (second.Length == 2)
                {
                    int key, vallue;
                    if (!int.TryParse(second[0], out key) || !int.TryParse(second[1], out vallue)) continue;

                    dic[key] = vallue;
                }
            }
            return dic;
        }

        public static Dictionary<int, float> SplitString2Float(string str)
        {
            Dictionary<int, float> dic = new Dictionary<int, float>();
            if (string.IsNullOrEmpty(str)) return dic;

            string[] first = str.Split('|');
            for (int i = 0; i < first.Length; i++)
            {
                string[] second = first[i].Split(':');
                if (second.Length == 2)
                {
                    int key;
                    float vallue;
                    if (!int.TryParse(second[0], out key) || !float.TryParse(second[1], out vallue)) continue;

                    dic[key] = vallue;
                }
            }
            return dic;
        }
    }
}
