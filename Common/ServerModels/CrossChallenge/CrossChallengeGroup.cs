using System.Collections.Generic;
using System.Linq;
using CommonUtility;

namespace ServerModels
{
    public class CrossChallengeGroupModel
    {
        //0决赛 12345678赛区
        public Dictionary<int, CrossChallengeGroupItem> List = new Dictionary<int, CrossChallengeGroupItem>();

        public void Add(int uid, int team, int index, int result, int oladTeam)
        {
            CrossChallengeGroupItem item;
            if (!List.TryGetValue(team, out item))
            {
                item = new CrossChallengeGroupItem();
                List[team] = item;
            }

            CrossChallengePlayer info = new CrossChallengePlayer()
            {
                Uid = uid, Index = index, OldTeam = oladTeam, Result = result
            };

            item.Add(info);
        }

        public CrossChallengeGroupItem GetTeam(int teamId)
        {
            CrossChallengeGroupItem item;
            List.TryGetValue(teamId, out item);
            return item;
        }

        //public CrossChallengeGroupItem GetFinalsTeam()
        //{
        //    CrossChallengeGroupItem finalsTeam = GetTeam(0);
        //    if (finalsTeam != null)
        //    {
        //        foreach (var team in List)
        //        {
        //            if (team.Key > 0)
        //            {
        //                SetFinalsTeamItem(finalsTeam, team);
        //            }
        //        }
        //    }
        //    return finalsTeam;
        //}

        //private void SetFinalsTeamItem(CrossChallengeGroupItem finalsTeam, KeyValuePair<int, CrossChallengeGroupItem> team)
        //{
        //    foreach (var fight in team.Value.Fight3)
        //    {
        //        foreach (var player in fight.Value.PlayerList)
        //        {
        //            if (player.Result == 1)
        //            {
        //                CrossChallengePlayer info = new CrossChallengePlayer();
        //                info.Uid = player.Uid;
        //                info.Index = team.Key;
        //                finalsTeam.Add(info);
        //                return;
        //            }
        //        }
        //    }
        //}
    }

    public class CrossChallengeGroupItem
    {
        //Index
        public Dictionary<int, CrossChallengePlayer> List = new Dictionary<int, CrossChallengePlayer>();
        private Dictionary<int, string> videoList = new Dictionary<int, string>();
        public Dictionary<int, string> BattleInfoList = new Dictionary<int, string>();

        public void Add(CrossChallengePlayer info)
        {
            List[info.Index] = info;
        }

        public CrossChallengePlayer GetPlayerByIndex(int index)
        {
            CrossChallengePlayer info;
            List.TryGetValue(index, out info);
            return info;
        }

        public CrossChallengePlayer GetPlayer(int uid)
        {
            foreach (var item in List)
            {
                if (item.Value.Uid == uid)
                {
                    return item.Value;
                }
            }
            return null;
        }

        public void AddVideo(int videoId, string name)
        {
            videoList[videoId] = name;
        }

        public void AddBattleInfo(int id, string battleInfo)
        {
            BattleInfoList[id] = battleInfo;
        }

        public string GetVideoName(int videoId)
        {
            string info;
            videoList.TryGetValue(videoId, out info);
            return info;
        }

        public string GetBattleInfo(int id)
        {
            string info;
            BattleInfoList.TryGetValue(id, out info);
            return info;
        }
    }

    public class CrossChallengePlayer
    {
        public int Uid { get; set; }
        public int Index { get; set; }
        public int Result { get; set; }
        public int OldTeam { get; set; }
    }

    public class CrossChallengeFightInfo
    {
        //
        public List<CrossChallengePlayer> PlayerList = new List<CrossChallengePlayer>();
    }

    //public class CrossChallengeRedisGroupInfo
    //{
    //    //
    //    public Dictionary<HFCrossChallengeGroup, object> DataList = new Dictionary<HFCrossChallengeGroup, object>();
    //    public CrossChallengeRedisGroupInfo(Dictionary<HFCrossChallengeGroup, object> dataList)
    //    {
    //        DataList = dataList;
    //    }

    //    public object GetValue(HFCrossChallengeGroup type)
    //    {
    //        object data;
    //        DataList.TryGetValue(type, out data);
    //        return data;
    //    }

    //    public int GetIntValue(HFCrossChallengeGroup type)
    //    {
    //        string data = GetStringValue(type);
    //        if (!string.IsNullOrEmpty(data))
    //        {
    //            int i;
    //            if (int.TryParse(data, out i))
    //            {
    //                return i;
    //            }
    //        }
    //        return 0;
    //    }

    //    public string GetStringValue(HFCrossChallengeGroup type)
    //    {
    //        object data = GetValue(type);
    //        if (data != null)
    //        {
    //            return data.ToString();
    //        }
    //        else
    //        {
    //            return string.Empty;
    //        }
    //    }
    //}
}
