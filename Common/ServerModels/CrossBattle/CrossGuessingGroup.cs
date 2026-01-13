using CommonUtility;
using EnumerateUtility;
using System.Collections.Generic;
using System.Linq;

namespace ServerModels
{
    public class CrossGuessingGroupModel
    {
        //main id
        public Dictionary<int, CrossGuessingItem> List = new Dictionary<int, CrossGuessingItem>();

        public CrossGuessingItem GetGuessingItem(int groupId)
        {
            CrossGuessingItem fight;
            if (!List.TryGetValue(groupId, out fight))
            {
                fight = new CrossGuessingItem();
                List.Add(groupId, fight);
            }
            return fight;
        }
    }

    public class CrossGuessingItem
    {
        //uid
        public Dictionary<int, CrossGuessingFight> List = new Dictionary<int, CrossGuessingFight>();
        //MainId uid
        private Dictionary<int, CrossGuessingPlayer> rankList = new Dictionary<int, CrossGuessingPlayer>();

        public void Clear()
        {
            List.Clear();
            rankList.Clear();
        }
        public void Add(CrossGuessingPlayer player1, CrossGuessingPlayer player2, int teamId)
        {
            CrossGuessingFight fight = new CrossGuessingFight();
            fight.Player1 = player1;
            fight.Player2 = player2;
            fight.TeamId = teamId;

            List[player1.Uid] = fight;
            List[player2.Uid] = fight;

            AddRank(player1);
            AddRank(player2);
        }

        private void AddRank(CrossGuessingPlayer player)
        {
            CrossGuessingPlayer temp = GetGuessingPlayer(player.MainId);
            if (temp != null)
            {
                if (player.Rank > temp.Rank)
                {
                    rankList[player.MainId] = player;
                }
            }
            else
            {
                rankList[player.MainId] = player;
            }
        }

        public CrossGuessingPlayer GetGuessingPlayer(int mainId)
        {
            CrossGuessingPlayer info;
            rankList.TryGetValue(mainId, out info);
            return info;
        }

        public CrossGuessingFight GetGuessingFight(int uid)
        {
            CrossGuessingFight info;
            List.TryGetValue(uid, out info);
            return info;
        }

        public CrossGuessingFight GetGuessingInfo(int mainId)
        {
            if (List.Count > 0)
            {
                CrossGuessingPlayer temp = GetGuessingPlayer(mainId);
                if (temp != null)
                {
                    return GetGuessingFight(temp.Uid);
                }
                else
                {
                    //没有本服的随机
                    int index = RAND.Range(0, List.Count - 1);
                    return List.ElementAt(index).Value;
                }
            }
            else
            {
                return null;
            }
        }
    }

    public class CrossGuessingFight
    {
        //uid
        public CrossGuessingPlayer Player1 { get; set; }
        //MainId uid
        public CrossGuessingPlayer Player2 { get; set; }

        public int TeamId { get; set; }
    }

    public class CrossGuessingPlayer
    {
        //uid
        public int Uid { get; set; }
        public int MainId { get; set; }
        public int Rank { get; set; }
    }


    public class CrossGuessingManagerModel
    {
        //main id
        public Dictionary<int, int> GuessingList = new Dictionary<int, int>();
        public Dictionary<int, string> RewardList = new Dictionary<int, string>();
        public int Player1 { get; set; }
        //MainId uid
        public int Player2 { get; set; }

        public List<int> Choose1 = new List<int>();
        //MainId uid
        public List<int> Choose2 = new List<int>();

        public int TeamId { get; set; }
        public int Winner { get; set; }
        public void AddChoose(int uid, int chosse)
        {
            GuessingList[uid] = chosse;

            SetChooseCount();
        }

        public int GetChoose(int uid)
        {
            int chosse;
            GuessingList.TryGetValue(uid, out chosse);
            return chosse;
        }

        public void AddReward(int uid, string reward)
        {
            RewardList[uid] = reward;
        }
        public string GetReward(int uid)
        {
            string chosse;
            RewardList.TryGetValue(uid, out chosse);
            return chosse;
        }

        public void SetChooseCount()
        {
            Choose1.Clear(); 
            Choose2.Clear();
            foreach (var item in GuessingList)
            {
                switch (item.Value)
                {
                    case 1:
                        Choose1.Add(item.Key);
                        break;
                    case 2:
                        Choose2.Add(item.Key);
                        break;
                    default:
                        break;
                }
            }
        }
    }

    public class CrossGuessingRedisInfo
    {
        //
        public Dictionary<HFCrossGuessingPlayer, object> DataList = new Dictionary<HFCrossGuessingPlayer, object>();
        public CrossGuessingRedisInfo(Dictionary<HFCrossGuessingPlayer, object> dataList)
        {
            DataList = dataList;
        }

        public object GetValue(HFCrossGuessingPlayer type)
        {
            object data;
            DataList.TryGetValue(type, out data);
            return data;
        }

        public int GetIntValue(HFCrossGuessingPlayer type)
        {
            string data = GetStringValue(type);
            if (!string.IsNullOrEmpty(data))
            {
                int i;
                if (int.TryParse(data, out i))
                {
                    return i;
                }
            }
            return 0;
        }

        public string GetStringValue(HFCrossGuessingPlayer type)
        {
            object data = GetValue(type);
            if (data != null)
            {
                return data.ToString();
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
