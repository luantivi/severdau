using EnumerateUtility;
using ServerModels;
using ServerShared;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RedisUtility
{

    public class OperateClearCrossRank : AbstractRedisOperate
    {
        string scorekey;

        public OperateClearCrossRank(RankType rankType, int groupId, int paramId)
        {
            scorekey = HashKeyConst.GetCrossRankKey(rankType, groupId, paramId);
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


    public class OperateGetCrossRankScore : AbstractRedisOperate
    {
        public Dictionary<int, RankBaseModel> uidRank = new Dictionary<int, RankBaseModel>();
        public Dictionary<int, int> rankUidDic = new Dictionary<int, int>();

        string scorekey;
        int start; //eg:0,10-1
        int stop;
        public OperateGetCrossRankScore(RankType rankType, int groupId, int paramId, int start, int stop)
        {
            this.start = start;
            this.stop = stop;
            scorekey = HashKeyConst.GetCrossRankKey(rankType, groupId, paramId);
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
                    rankUidDic.Add(rank, uid);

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


    public class OperateUpdateCrossRankScore : AbstractRedisOperate
    {
        int score;
        string scorekey;
        int uid;
        DateTime now;
        public OperateUpdateCrossRankScore(RankType rankType, int groupId, int paramId, int uid, int score, DateTime now)
        {
            this.score = score;
            this.uid = uid;
            this.now = now;

            scorekey = HashKeyConst.GetCrossRankKey(rankType, groupId, paramId);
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

    public class OperateAddCrossRankScore : AbstractRedisOperate
    {
        public int TotalScore { get; set; }
        int addScore;
        string scorekey;
        int uid;
        DateTime now;
        public OperateAddCrossRankScore(RankType rankType, int groupId, int paramId, int uid, int addScore, DateTime now)
        {
            this.addScore = addScore;
            this.uid = uid;
            this.now = now;

            scorekey = HashKeyConst.GetCrossRankKey(rankType, groupId, paramId);
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                double? totalScore = redis.SortedSetScore(scorekey, uid);
                if (totalScore != null)
                {
                    addScore += (int)totalScore;
                }
                TotalScore = addScore;
                double strScore = RankUtil.BuildRankScore(addScore, now);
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

    //public class OperateGetCrossPlayerBaseInfo : AbstractRedisOperate
    //{
    //    List<int> uidDic;
    //    public Dictionary<int, RedisPlayerInfo> Players = new Dictionary<int, RedisPlayerInfo>();
    //    public OperateGetCrossPlayerBaseInfo(List<int> uidDic)
    //    {
    //        this.uidDic = uidDic;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

    //            var batch = redis.CreateBatch();
    //            List<Task<HashEntry[]>> tasks = new List<Task<HashEntry[]>>();
    //            if (uidDic != null && uidDic.Count > 0)
    //            {
    //                foreach (var uid in uidDic)
    //                {
    //                    string key = MakeKey(HashKeyConst.PlayerInfo, uid);
    //                    Task<HashEntry[]> task = batch.HashGetAllAsync(key);
    //                    tasks.Add(task);
    //                }

    //                batch.Execute();
    //                var taskAll = Task.WhenAll(tasks);
    //                taskAll.Wait();
    //                HashEntry[][] infos = taskAll.Result;

    //                RedisPlayerInfo info;
    //                Dictionary<HFPlayerInfo, object> dataList;
    //                HFPlayerInfo infoKey;
    //                for (int i = 0; i < infos.Length; i++)
    //                {
    //                    dataList = new Dictionary<HFPlayerInfo, object>();
    //                    HashEntry[] all = infos[i];
    //                    foreach (var hash in all)
    //                    {
    //                        if (!hash.Value.IsNullOrEmpty)
    //                        {
    //                            if (Enum.TryParse(hash.Name, out infoKey))
    //                            {
    //                                dataList[infoKey] = (string)hash.Value;
    //                            }
    //                        }
    //                    }
    //                    if (dataList.Count > 0)
    //                    {
    //                        info = new RedisPlayerInfo(dataList);
    //                        if (info.CheckKey(HFPlayerInfo.Uid))
    //                        {
    //                            int uid = info.GetIntValue(HFPlayerInfo.Uid);
    //                            Players[uid] = info;
    //                        }
    //                        else
    //                        {
    //                            ErrorText = ErrorLogText(new Exception(string.Format("OperateGetCrossPlayerBaseInfo not ind info uid")));
    //                        }
    //                    }
    //                }
    //            }
    //            else
    //            {
    //                m_result = -2;
    //                return false;
    //            }
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = -1;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        m_result = 1;
    //        return true;
    //    }
    //}


    ///// <summary>
    ///// 清空备份信息
    ///// </summary>
    //public class OperateClearCrossPlayerInfo : AbstractRedisOperate
    //{
    //    public OperateClearCrossPlayerInfo(List<int> uids)
    //    {
    //        this.uids = uids;
    //    }
    //    List<int> uids = new List<int>();

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            var batch = redis.CreateBatch();
    //            //string key = MakeKey(HashKeyConst.BattlePlayers);
    //            //redis.KeyDelete(HashKeyConst.BattlePlayers);
    //            List<Task<bool>> tasks = new List<Task<bool>>();
    //            if (uids != null && uids.Count > 0)
    //            {
    //                foreach (var uid in uids)
    //                {
    //                    string key = MakeKey(HashKeyConst.PlayerInfo, uid);
    //                    Task<bool> task = batch.KeyDeleteAsync(key);
    //                    tasks.Add(task);
    //                }
    //            }
    //            batch.Execute();

    //        }
    //        catch (Exception e)
    //        {
    //            m_result = -1;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        m_result = 1;
    //        return true;
    //    }
    //}


    ///// <summary>
    ///// 添加信息
    ///// </summary>
    //public class OperateAddCrossPlayerBaseInfo : AbstractRedisOperate
    //{
    //    int pcUid;
    //    RedisPlayerInfo info;

    //    public OperateAddCrossPlayerBaseInfo(int pcUid, RedisPlayerInfo info)
    //    {
    //        this.pcUid = pcUid;
    //        this.info = info;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            if (info != null)
    //            {
    //                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid);

    //                List<HashEntry> list = new List<HashEntry>();
    //                foreach (var kv in info.DataList)
    //                {
    //                    HashEntry item = new HashEntry(kv.Key.ToString(), kv.Value.ToString());
    //                    list.Add(item);
    //                }
    //                redis.HashSet(key, list.ToArray());
    //            }
    //            else
    //            {
    //                m_result = -1;
    //                return false;
    //            }
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = -1;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        m_result = 1;
    //        return true;
    //    }
    //}


    public class OperateGetCrossPlayerJsonInfo : AbstractRedisOperate
    {
        public Dictionary<int, JsonPlayerInfo> Players = new Dictionary<int, JsonPlayerInfo>();
        int group;
        public OperateGetCrossPlayerJsonInfo(int group)
        {
            this.group = group;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CrossPlayerJsonInfo, group);
                HashEntry[] all = redis.HashGetAll(key);
                int uid = 0;
                foreach (var hash in all)
                {
                    if (!hash.Value.IsNullOrEmpty)
                    {
                        if (int.TryParse(hash.Name, out uid))
                        {
                            Players[uid] = JsonSerialize.Deserialize<JsonPlayerInfo>(hash.Value);
                        }
                        else
                        {
                            ErrorText = ErrorLogText(new Exception(string.Format("player {0} OperateGetCrossPlayerJsonInfo not fdin name {1}", hash.Name, hash.Name)));
                        }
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

    /// <summary>
    /// 添加信息
    /// </summary>
    public class OperateAddCrossBossPlayerJsonInfo : AbstractRedisOperate
    {
        int pcUid;
        int group;
        JsonPlayerInfo info;

        public OperateAddCrossBossPlayerJsonInfo(int group, int pcUid, JsonPlayerInfo info)
        {
            this.pcUid = pcUid;
            this.info = info;
            this.group = group;
        }
        public override bool Execute()
        {
            try
            {
                if (info != null)
                {
                    var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                    string key = MakeKey(HashKeyConst.CrossPlayerJsonInfo, group);
                    redis.HashSet(key, pcUid, JsonSerialize.Serialize(info));
                }
                else
                {
                    m_result = -1;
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

    public class OperateGetCrossNotesList : AbstractRedisOperate
    {
        public Queue<NotesModel> NotesList = new Queue<NotesModel>();
        int group;
        NotesType type;
        public OperateGetCrossNotesList(int group, NotesType type)
        {
            this.group = group;
            this.type = type;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.NotesInfo, (int)type, group);
                HashEntry[] all = redis.HashGetAll(key);
                int uid = 0;
                foreach (var hash in all)
                {
                    if (!hash.Value.IsNullOrEmpty)
                    {
                        if (int.TryParse(hash.Name, out uid))
                        {
                            NotesList.Enqueue(JsonSerialize.Deserialize<NotesModel>(hash.Value));
                        }
                        else
                        {
                            ErrorText = ErrorLogText(new Exception(string.Format("player {0} OperateGetCrossNotesList not fdin name {1}", hash.Name, hash.Name)));
                        }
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

    public class OperateAddCrossNotesJsonInfo : AbstractRedisOperate
    {
        NotesModel info;
        int group;
        NotesType type;
        public OperateAddCrossNotesJsonInfo(int group, NotesType type, NotesModel info)
        {
            this.info = info;
            this.group = group;
            this.type = type;
        }
        public override bool Execute()
        {
            try
            {
                if (info != null)
                {
                    var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                    string key = MakeKey(HashKeyConst.NotesInfo, (int)type, group);
                    redis.HashSet(key, info.Uid, JsonSerialize.Serialize(info));
                }
                else
                {
                    m_result = -1;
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

    public class OperateDeleteCrossNotesJsonInfo : AbstractRedisOperate
    {
        int uid;
        int group;
        NotesType type;
        public OperateDeleteCrossNotesJsonInfo(int group, NotesType type, int uid)
        {
            this.uid = uid;
            this.group = group;
            this.type = type;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.NotesInfo, (int)type, group);
                redis.HashDelete(key, uid);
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

    public class OperateDeleteCrossNotes: AbstractRedisOperate
    {
        int group;
        NotesType type;
        public OperateDeleteCrossNotes(int group, NotesType type)
        {
            this.group = group;
            this.type = type;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.NotesInfo, (int)type, group);
                redis.KeyDelete(key);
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
