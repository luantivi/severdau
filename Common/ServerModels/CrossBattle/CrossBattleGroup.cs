using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CrossBattleGroupModel
    {
        //0决赛 12345678赛区
        public Dictionary<int, CrossBattleGroupItem> List = new Dictionary<int, CrossBattleGroupItem>();

        public void Add(int uid, int team, int index, int result, int oladTeam)
        {
            CrossBattleGroupItem item;
            if (!List.TryGetValue(team, out item))
            {
                item = new CrossBattleGroupItem();
                List[team] = item;
            }

            CrossBattlePlayer info = new CrossBattlePlayer();
            info.Uid = uid;
            info.Index = index;
            info.Result = result;
            info.OldTeam = oladTeam;
            item.Add(info);
        }

        public CrossBattleGroupItem GetTeam(int teamId)
        {
            CrossBattleGroupItem item;
            List.TryGetValue(teamId, out item);
            return item;
        }

        //public CrossBattleGroupItem GetFinalsTeam()
        //{
        //    CrossBattleGroupItem finalsTeam = GetTeam(0);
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

        //private void SetFinalsTeamItem(CrossBattleGroupItem finalsTeam, KeyValuePair<int, CrossBattleGroupItem> team)
        //{
        //    foreach (var fight in team.Value.Fight3)
        //    {
        //        foreach (var player in fight.Value.PlayerList)
        //        {
        //            if (player.Result == 1)
        //            {
        //                CrossBattlePlayer info = new CrossBattlePlayer();
        //                info.Uid = player.Uid;
        //                info.Index = team.Key;
        //                finalsTeam.Add(info);
        //                return;
        //            }
        //        }
        //    }
        //}
    }

    public class CrossBattleGroupItem
    {
        //Index
        public Dictionary<int, CrossBattlePlayer> List = new Dictionary<int, CrossBattlePlayer>();
        private Dictionary<int, string> videoList = new Dictionary<int, string>();
        //public Dictionary<int, CrossBattleFightInfo> Fight1 = new Dictionary<int, CrossBattleFightInfo>();

        //public Dictionary<int, CrossBattleFightInfo> Fight2 = new Dictionary<int, CrossBattleFightInfo>();

        //public Dictionary<int, CrossBattleFightInfo> Fight3 = new Dictionary<int, CrossBattleFightInfo>();
        public void Add(CrossBattlePlayer info)
        {
            List[info.Index] = info;
        }

        public CrossBattlePlayer GetPlayerByIndex(int index)
        {
            CrossBattlePlayer info;
            List.TryGetValue(index, out info);
            return info;
        }

        public CrossBattlePlayer GetPlayer(int uid)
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

        //public Dictionary<int, CrossBattleFightInfo> CheckFiggtTeam(Dictionary<int, List<int>> dic, CrossBattleTiming timing)
        //{
        //    if (dic != null)
        //    {
        //        CrossBattleFightInfo info;
        //        switch (timing)
        //        {
        //            case CrossBattleTiming.BattleTime1:
        //            case CrossBattleTiming.BattleTime4:
        //                {
        //                    foreach (var kv in List)
        //                    {
        //                        int fightId = GetFightId(dic, kv.Value.Index);
        //                        if (Fight1.TryGetValue(fightId, out info))
        //                        {
        //                            bool isFind = false;
        //                            foreach (var item in info.PlayerList)
        //                            {
        //                                if (item.Index == kv.Value.Index)
        //                                {
        //                                    item.Uid = kv.Value.Uid;
        //                                    item.Fight = 1;
        //                                    isFind = true;
        //                                    break;
        //                                }
        //                            }
        //                            if (!isFind)
        //                            {
        //                                CrossBattlePlayer newInfo = new CrossBattlePlayer();
        //                                newInfo.Index = kv.Value.Index;
        //                                newInfo.Uid = kv.Value.Uid;
        //                                newInfo.Fight = 1;
        //                                info.PlayerList.Add(newInfo);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            info = new CrossBattleFightInfo();
        //                            CrossBattlePlayer newInfo = new CrossBattlePlayer();
        //                            newInfo.Index = kv.Value.Index;
        //                            newInfo.Uid = kv.Value.Uid;
        //                            newInfo.Fight = 1;
        //                            info.PlayerList.Add(newInfo);
        //                            Fight1.Add(fightId, info);
        //                        }
        //                    }
        //                    return Fight1;
        //                }
        //            case CrossBattleTiming.BattleTime2:
        //            case CrossBattleTiming.BattleTime5:
        //                {
        //                    foreach (var kv in List)
        //                    {
        //                        int fightId = GetFightId(dic, kv.Value.Index);
        //                        if (Fight2.TryGetValue(fightId, out info))
        //                        {
        //                            bool isFind = false;
        //                            foreach (var item in info.PlayerList)
        //                            {
        //                                if (item.Index == kv.Value.Index)
        //                                {
        //                                    item.Uid = kv.Value.Uid;
        //                                    isFind = true;
        //                                    break;
        //                                }
        //                            }
        //                            if (!isFind)
        //                            {
        //                                CrossBattlePlayer newInfo = new CrossBattlePlayer();
        //                                newInfo.Index = kv.Value.Index;
        //                                newInfo.Uid = kv.Value.Uid;
        //                                info.PlayerList.Add(newInfo);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            info = new CrossBattleFightInfo();
        //                            CrossBattlePlayer newInfo = new CrossBattlePlayer();
        //                            newInfo.Index = kv.Value.Index;
        //                            newInfo.Uid = kv.Value.Uid;
        //                            info.PlayerList.Add(newInfo);
        //                            Fight2.Add(fightId, info);
        //                        }
        //                    }
        //                    return Fight2;
        //                }
        //            case CrossBattleTiming.BattleTime3:
        //            case CrossBattleTiming.BattleTime6:
        //                {
        //                    foreach (var kv in List)
        //                    {
        //                        int fightId = GetFightId(dic, kv.Value.Index);
        //                        if (Fight3.TryGetValue(fightId, out info))
        //                        {
        //                            bool isFind = false;
        //                            foreach (var item in info.PlayerList)
        //                            {
        //                                if (item.Index == kv.Value.Index)
        //                                {
        //                                    item.Uid = kv.Value.Uid;
        //                                    isFind = true;
        //                                    break;
        //                                }
        //                            }
        //                            if (!isFind)
        //                            {
        //                                CrossBattlePlayer newInfo = new CrossBattlePlayer();
        //                                newInfo.Index = kv.Value.Index;
        //                                newInfo.Uid = kv.Value.Uid;
        //                                info.PlayerList.Add(newInfo);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            info = new CrossBattleFightInfo();
        //                            CrossBattlePlayer newInfo = new CrossBattlePlayer();
        //                            newInfo.Index = kv.Value.Index;
        //                            newInfo.Uid = kv.Value.Uid;
        //                            info.PlayerList.Add(newInfo);
        //                            Fight3.Add(fightId, info);
        //                        }
        //                    }
        //                    return Fight3;
        //                }
        //            case CrossBattleTiming.Start:
        //            case CrossBattleTiming.FinalsStart:
        //            case CrossBattleTiming.End:
        //            default:
        //                break;
        //        }
        //    }
        //    return null;
        //}

        //private void NewMethod(Dictionary<int, List<int>> dic, CrossBattlePlayer player)
        //{
        //    CrossBattleFightInfo info;
        //    int fightId = GetFightId(dic, player.Index);
        //    if (Fight1.TryGetValue(fightId, out info))
        //    {
        //        bool isFind = false;
        //        foreach (var item in info.PlayerList)
        //        {
        //            if (item.Index == player.Index && item.Index == player.Index)
        //            {
        //                item.Uid = kv.Value.Uid;
        //                item.Fight = 1;
        //                isFind = true;
        //                break;
        //            }
        //        }
        //        if (!isFind)
        //        {
        //            CrossBattlePlayer newInfo = new CrossBattlePlayer();
        //            newInfo.Index = kv.Value.Index;
        //            newInfo.Uid = kv.Value.Uid;
        //            newInfo.Fight = 1;
        //            info.PlayerList.Add(newInfo);
        //        }
        //    }
        //}

        //public CrossBattlePlayer GetResult(CrossBattleTiming timing, int fightId, int uid)
        //{
        //    CrossBattleFightInfo info;
        //    switch (timing)
        //    {
        //        case CrossBattleTiming.BattleTime1:
        //        case CrossBattleTiming.BattleTime4:
        //            {
        //                if (Fight1.TryGetValue(fightId, out info))
        //                {
        //                    foreach (var item in info.PlayerList)
        //                    {
        //                        if (item.Uid == uid)
        //                        {
        //                            return item;
        //                        }
        //                    }
        //                }
        //            }
        //            break;
        //        case CrossBattleTiming.BattleTime2:
        //        case CrossBattleTiming.BattleTime5:
        //            {
        //                if (Fight2.TryGetValue(fightId, out info))
        //                {
        //                    foreach (var item in info.PlayerList)
        //                    {
        //                        if (item.Uid == uid)
        //                        {
        //                            return item;
        //                        }
        //                    }
        //                }
        //            }
        //            break;
        //        case CrossBattleTiming.BattleTime3:
        //        case CrossBattleTiming.BattleTime6:
        //            {
        //                if (Fight3.TryGetValue(fightId, out info))
        //                {
        //                    foreach (var item in info.PlayerList)
        //                    {
        //                        if (item.Uid == uid)
        //                        {
        //                            return item;
        //                        }
        //                    }
        //                }
        //            }
        //            break;
        //        case CrossBattleTiming.Start:
        //        case CrossBattleTiming.FinalsStart:
        //        case CrossBattleTiming.End:
        //        default:
        //            break;
        //    }
        //    return null;
        //}

        //public void InitResult(CrossBattleTiming timing, int fightId, int uid, int index, int result)
        //{
        //    CrossBattlePlayer player = new CrossBattlePlayer();
        //    player.Uid = uid;
        //    player.Index = index;
        //    player.Result = result;

        //    switch (timing)
        //    {
        //        case CrossBattleTiming.BattleTime1:
        //        case CrossBattleTiming.BattleTime4:
        //            {
        //                AddFightPlayer(Fight1, fightId, player);
        //            }
        //            break;
        //        case CrossBattleTiming.BattleTime2:
        //        case CrossBattleTiming.BattleTime5:
        //            {
        //                AddFightPlayer(Fight2, fightId, player);
        //            }
        //            break;
        //        case CrossBattleTiming.BattleTime3:
        //        case CrossBattleTiming.BattleTime6:
        //            {
        //                AddFightPlayer(Fight3, fightId, player);
        //            }
        //            break;
        //        case CrossBattleTiming.Start:
        //        case CrossBattleTiming.FinalsStart:
        //        case CrossBattleTiming.End:
        //        default:
        //            break;
        //    }
        //}

        public void AddVideo(int videoId, string name)
        {
            videoList[videoId] = name;
        }

        public string GetVideoName(int videoId)
        {
            string info;
            videoList.TryGetValue(videoId, out info);
            return info;
        }
    }

    public class CrossBattlePlayer
    {
        //
        public int Uid { get; set; }
        public int Index { get; set; }
        public int Result { get; set; }

        public int OldTeam { get; set; }
    }

    public class CrossBattleFightInfo
    {
        //
        public List<CrossBattlePlayer> PlayerList = new List<CrossBattlePlayer>();
    }

    public class CrossBattleRedisGroupInfo
    {
        //
        public Dictionary<HFCrossBattleGroup, object> DataList = new Dictionary<HFCrossBattleGroup, object>();
        public CrossBattleRedisGroupInfo(Dictionary<HFCrossBattleGroup, object> dataList)
        {
            DataList = dataList;
        }

        public object GetValue(HFCrossBattleGroup type)
        {
            object data;
            DataList.TryGetValue(type, out data);
            return data;
        }

        public int GetIntValue(HFCrossBattleGroup type)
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

        public string GetStringValue(HFCrossBattleGroup type)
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
