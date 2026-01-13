using EnumerateUtility;
using ServerModels;
using ServerShared;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateGetPlayerInfo : AbstractRedisOperate
    {
        int pcUid;
        public RedisPlayerInfo Info { get; set; }
        public OperateGetPlayerInfo(int pcUid)
        {
            this.pcUid = pcUid;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid);

                Dictionary<HFPlayerInfo, object> dataList = new Dictionary<HFPlayerInfo, object>();
                HashEntry[] all = redis.HashGetAll(key);
                HFPlayerInfo infoKey;
                foreach (var hash in all)
                {
                    if (!hash.Value.IsNullOrEmpty)
                    {
                        if (Enum.TryParse(hash.Name, out infoKey))
                        {
                            dataList[infoKey] = (string)hash.Value;
                        }
                        else
                        {
                            ErrorText = ErrorLogText(new Exception(string.Format("player {0} OperateGetPlayerInfo not fdin name {1}", pcUid, hash.Name)));
                        }
                    }
                }
                if (dataList.Count > 0)
                {
                    Info = new RedisPlayerInfo(dataList);
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            m_result = 1;
            return true;
        }
    }


    public class OperateGetPlayerInfoList : AbstractRedisOperate
    {
        List<int> uids;
        public Dictionary<int, RedisPlayerInfo> Players = new Dictionary<int, RedisPlayerInfo>();
        public OperateGetPlayerInfoList(List<int> uids)
        {
            this.uids = uids;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                var batch = redis.CreateBatch();
                List<Task<HashEntry[]>> tasks = new List<Task<HashEntry[]>>();
                if (uids != null && uids.Count > 0)
                {
                    foreach (var item in uids)
                    {
                        string key = MakeKey(HashKeyConst.PlayerInfo, item);
                        Task<HashEntry[]> task = batch.HashGetAllAsync(key);
                        tasks.Add(task);
                    }

                    batch.Execute();
                    var taskAll = Task.WhenAll(tasks);
                    taskAll.Wait();
                    HashEntry[][] infos = taskAll.Result;

                    RedisPlayerInfo info;
                    Dictionary<HFPlayerInfo, object> dataList;
                    HFPlayerInfo infoKey;
                    for (int i = 0; i < infos.Length; i++)
                    {
                        dataList = new Dictionary<HFPlayerInfo, object>();
                        HashEntry[] all = infos[i];
                        foreach (var hash in all)
                        {
                            if (!hash.Value.IsNullOrEmpty)
                            {
                                if (Enum.TryParse(hash.Name, out infoKey))
                                {
                                    dataList[infoKey] = (string)hash.Value;
                                }
                            }
                        }
                        if (dataList.Count > 0)
                        {
                            info = new RedisPlayerInfo(dataList);
                            if (info.CheckKey(HFPlayerInfo.Uid))
                            {
                                int uid = info.GetIntValue(HFPlayerInfo.Uid);
                                Players[uid] = info;
                            }
                            else
                            {
                                ErrorText = ErrorLogText(new Exception(string.Format("OperateGetPlayerInfoList not ind info uid")));
                            }
                        }
                    }
                }
                else
                {
                    m_result = -2;
                    return false;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            m_result = 1;
            return true;
        }
    }


    public class OperateUpdateRankScore : AbstractRedisOperate
    {
        int score;
        string scorekey;
        int uid;
        DateTime now;
        public OperateUpdateRankScore(RankType rankType, int serverId, int uid, int score, DateTime now)
        {
            this.score = score;
            this.uid = uid;
            this.now = now;

            scorekey = SortedSetKeyConst.GetRankKey(rankType, serverId);
        }

        public override bool Execute()
        {
            try
            {
                double strScore = RankUtil.BuildRankScore(score, now);
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.SortedSetAdd(scorekey, uid, strScore);
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }

            m_result = 1;
            return true;
        }
    }

    public class OperateRankAddScore : AbstractRedisOperate
    {
        int addScore;
        string scorekey;
        int uid;
        DateTime now;
        public OperateRankAddScore(RankType rankType, int serverId, int uid, int addScore, DateTime now)
        {
            this.addScore = addScore;
            this.uid = uid;
            this.now = now;

            scorekey = SortedSetKeyConst.GetRankKey(rankType, serverId);
        }

        public override bool Execute()
        {
            try
            {
                int score = addScore;
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var entry = redis.SortedSetScore(scorekey, uid);
                if (entry != null)
                {
                    score += (int)entry;
                }

                double strScore = RankUtil.BuildRankScore(score, now);
                redis.SortedSetAdd(scorekey, uid, strScore);
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }

            m_result = 1;
            return true;
        }
    }

    public class OperateUpdateCampRankScore : AbstractRedisOperate
    {
        int score;
        string scorekey;
        int uid;
        DateTime now;
        public OperateUpdateCampRankScore(RankType rankType, CampType campType, int serverId, int uid, int score, DateTime now)
        {
            this.score = score;
            this.uid = uid;
            this.now = now;

            scorekey = SortedSetKeyConst.GetCampRankKey(rankType, serverId, campType);
        }

        public override bool Execute()
        {
            try
            {
                double strScore = RankUtil.BuildRankScore(score, now);
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.SortedSetAdd(scorekey, uid, strScore);
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }

            m_result = 1;
            return true;
        }
    }




    public class OperateGetRankScore : AbstractRedisOperate
    {
        public Dictionary<int, RankBaseModel> uidRank = new Dictionary<int, RankBaseModel>();
        string scorekey;
        int start; //eg:0,10-1
        int stop;

        public OperateGetRankScore(RankType rankType, int serverId, int start, int stop)
        {
            this.start = start;
            this.stop = stop;
            scorekey = SortedSetKeyConst.GetRankKey(rankType, serverId);
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var entrys = redis.SortedSetRangeByRankWithScores(scorekey, start, stop, Order.Descending);
                int rank = 1;
                foreach (var item in entrys)
                {
                    if (item.Element.IsNullOrEmpty)
                    {
                        continue;
                    }
                    int uid = (int)item.Element;

                    int score = (int)item.Score;

                    RankBaseModel rankItem = new RankBaseModel();
                    rankItem.Uid = uid;
                    rankItem.Rank = rank;
                    rankItem.Score = (int)score;
                    uidRank.Add(rankItem.Uid, rankItem);
                    //uidScoreDic.Add(uid, score);
                    //uidRankDic.Add(uid, rank);
                    rank++;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }

            m_result = 1;
            return true;
        }
    }

    public class OperateGetRankByScore : AbstractRedisOperate
    {
        public List<int> uidRank = new List<int>();

        string scorekey;
        int score;
        int miniNum;
        int ownerUid;
        Dictionary<int, int> range;

        public OperateGetRankByScore(RankType rankType, int ownerUid, int serverId, int score, int miniNum, Dictionary<int, int> range)
        {
            this.score = score;
            this.miniNum = miniNum;
            this.range = range;
            this.ownerUid = ownerUid;
            scorekey = SortedSetKeyConst.GetRankKey(rankType, serverId);
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                SortedSetEntry[] entrys = null;
                foreach (var kv in range)
                {
                    int start = score + kv.Key;
                    int stop = score + kv.Value;
                    entrys = redis.SortedSetRangeByScoreWithScores(scorekey, start, stop, Exclude.None, Order.Descending);
                    if (entrys.Length >= miniNum)
                    {
                        break;
                    }
                }
                if (entrys == null)
                {
                    return true;
                }
                foreach (var item in entrys)
                {
                    if (item.Element.IsNullOrEmpty)
                    {
                        continue;
                    }
                    int uid = (int)item.Element;
                    if (uid != ownerUid)
                    {
                        uidRank.Add(uid);
                    }
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }

            m_result = 1;
            return true;
        }
    }

    public class OperateGetRankByUid : AbstractRedisOperate
    {
        public int rank;
        string scorekey;
        int uid; //eg:0,10-1

        public OperateGetRankByUid(RankType rankType, int serverId, int uid)
        {
            this.uid = uid;
            scorekey = SortedSetKeyConst.GetRankKey(rankType, serverId);
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var entry = redis.SortedSetScore(scorekey, uid);
                if (entry != null)
                {
                    rank = (int)entry;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }

            m_result = 1;
            return true;
        }
    }

    public class OperateGetRankScoreByUid : AbstractRedisOperate
    {
        public int Score;
        string scorekey;
        int uid; //eg:0,10-1

        public OperateGetRankScoreByUid(RankType rankType, int serverId, int uid)
        {
            this.uid = uid;
            scorekey = SortedSetKeyConst.GetRankKey(rankType, serverId);
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var entry = redis.SortedSetScore(scorekey, uid);
                if (entry != null)
                {
                    Score = (int)entry;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }

            m_result = 1;
            return true;
        }
    }

    public class OperateGetCampRankScore : AbstractRedisOperate
    {
        public Dictionary<int, RankBaseModel> uidRank = new Dictionary<int, RankBaseModel>();
        string scorekey;
        int start; //eg:0,10-1
        int stop;

        public OperateGetCampRankScore(RankType rankType, CampType campType, int serverId, int start, int stop)
        {
            this.start = start;
            this.stop = stop;
            scorekey = SortedSetKeyConst.GetCampRankKey(rankType, serverId, campType);
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var entrys = redis.SortedSetRangeByRankWithScores(scorekey, start, stop, Order.Descending);
                int rank = 1;
                foreach (var item in entrys)
                {
                    if (item.Element.IsNullOrEmpty)
                    {
                        continue;
                    }
                    int uid = (int)item.Element;

                    int score = (int)item.Score;

                    RankBaseModel rankItem = new RankBaseModel();
                    rankItem.Uid = uid;
                    rankItem.Rank = rank;
                    rankItem.Score = (int)score;
                    uidRank.Add(rankItem.Uid, rankItem);
                    //uidScoreDic.Add(uid, score);
                    //uidRankDic.Add(uid, rank);
                    rank++;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }

            m_result = 1;
            return true;
        }
    }
    public class OperateClearCampRankScore : AbstractRedisOperate
    {
        string scorekey;
        int uid;
        public OperateClearCampRankScore(RankType rankType, CampType campType, int serverId, int uid)
        {
            this.uid = uid;
            scorekey = SortedSetKeyConst.GetCampRankKey(rankType, serverId, campType);
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.SortedSetRemove(scorekey, uid);
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }

            m_result = 1;
            return true;
        }
    }


    public class OperateClearRank : AbstractRedisOperate
    {
        string scorekey;

        public OperateClearRank(RankType rankType, int serverId)
        {
            scorekey = SortedSetKeyConst.GetRankKey(rankType, serverId);
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                if (redis.KeyExists(scorekey))
                {
                    redis.KeyDelete(scorekey);
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }

            m_result = 1;
            return true;
        }
    }

    public class OperateGetRankReward : AbstractRedisOperate
    {
        string scorekey;
        public Dictionary<int, int> uidRank = new Dictionary<int, int>();
        public OperateGetRankReward(RankType rankType, int serverId)
        {
            scorekey = MakeKey(HashKeyConst.RankReward, serverId, (int)rankType);
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                HashEntry[] hashEntry = redis.HashGetAll(scorekey);
                int rank = 1;
                foreach (var hash in hashEntry)
                {
                    if (!hash.Value.IsNullOrEmpty)
                    {
                        int id = (int)hash.Name;
                        int uid = (int)hash.Value;
                        uidRank.Add(id, uid);
                        rank++;
                    }
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }

            m_result = 1;
            return true;
        }
    }

    public class OperateUpdateRankReward : AbstractRedisOperate
    {
        int id;
        string scorekey;
        int uid;
        public OperateUpdateRankReward(RankType rankType, int serverId, int uid, int id)
        {
            this.id = id;
            this.uid = uid;
            scorekey = MakeKey(HashKeyConst.RankReward, serverId, (int)rankType);
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.HashSet(scorekey, id.ToString(), uid);
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }

            m_result = 1;
            return true;
        }
    }
}
