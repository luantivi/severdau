using System;
using System.Collections.Generic;
using System.Linq;
using CommonUtility;

namespace ServerModels
{
    public class SimpleCharacterInfo
    {
        private static int initTime = Timestamp.GetUnixTimeStampSeconds(Timestamp.UnixStartTime);

        public int ServerId { get; set; }
        public int Level { get; set; }
        public int HeroId { get; set; }
        public int GodType { get; set; }
        public int Time { get; set; }
        public int Uid { get; set; }
        public string Name { get; set; }
        public SimpleCharacterInfo()
        {
            Time = initTime;
        }

        public override string ToString()
        {
            return $"{ServerId}:{Level}:{HeroId}:{GodType}:{Time}:{Uid}:{Name}";
        }

        public static SimpleCharacterInfo Parse(string str)
        {
            SimpleCharacterInfo characterInfo = new SimpleCharacterInfo();
            string[] info = StringSplit.GetArray(":", str);// str.ToList(':');
            if (info.Length > 0)
            {
                characterInfo.ServerId = int.Parse(info[0]);

                if (info.Length > 4)
                {
                    characterInfo.Level = int.Parse(info[1]);
                    characterInfo.HeroId = int.Parse(info[2]);
                    characterInfo.GodType = int.Parse(info[3]);
                    characterInfo.Time = int.Parse(info[4]);

                    if (info.Length > 6)
                    {
                        characterInfo.Uid = int.Parse(info[5]);
                        characterInfo.Name = info[6];
                    }
                }
            }
            return characterInfo;
        }

        public static SortedDictionary<int, SimpleCharacterInfo> GetSimpleCharacterInfos(string str)
        {
            SortedDictionary<int, SimpleCharacterInfo> characterInfos = new SortedDictionary<int, SimpleCharacterInfo>();

            if (!string.IsNullOrEmpty(str))
            {
                string[] servers = str.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < servers.Length; i++)
                {
                    SimpleCharacterInfo info = SimpleCharacterInfo.Parse(servers[i]);

                    if (info.ServerId > 0)
                    {
                        characterInfos[info.ServerId] = info;
                    }
                }
            }

            return characterInfos;
        }

        public static SortedDictionary<int, List<SimpleCharacterInfo>> GetSimpleCharacterInfos(List<string> strList)
        {
            SortedDictionary<int, List<SimpleCharacterInfo>> characterInfos = new SortedDictionary<int, List<SimpleCharacterInfo>>();

            List<SimpleCharacterInfo> list;
            foreach (var str in strList)
            {
                if (!string.IsNullOrEmpty(str))
                {
                    string[] servers = str.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < servers.Length; i++)
                    {
                        SimpleCharacterInfo info = SimpleCharacterInfo.Parse(servers[i]);

                        if (characterInfos.TryGetValue(info.ServerId, out list))
                        {
                            list.Add(info);
                        }
                        else
                        {
                            list = new List<SimpleCharacterInfo>();
                            list.Add(info);
                            characterInfos[info.ServerId] = list;
                        }
                    }
                }
            }
            return characterInfos;
        }

        public static string LoginServerCharacterInfosToString(SortedDictionary<int, SimpleCharacterInfo> characterInfos)
        {
            if (characterInfos.Count == 0) return string.Empty;

            return string.Join("|", characterInfos.Values.ToList().ConvertAll(x => x.ToString()));
        }
    }
}
