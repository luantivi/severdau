using CommonUtility;
using EnumerateUtility;
using ServerModels;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RedisUtility
{
    /// <summary>
    /// 保存执行时间
    /// </summary>
    public class OperateSetCrossBattleInfo : AbstractRedisOperate
    {
        string key;
        int lastCheckTime;
        public OperateSetCrossBattleInfo(string key ,int lastCheckTime)
        {
            this.lastCheckTime = lastCheckTime;
            this.key = key;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.HashSet(HashKeyConst.BattleBaseInfo, key, lastCheckTime);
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
    /// 获取执行时间
    /// </summary>
    public class OperateGetCrossBattleInfo : AbstractRedisOperate
    {
        private Dictionary<string, string> allInfo = new Dictionary<string, string>();
        public bool IsGetValue;
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                HashEntry[] all = redis.HashGetAll(HashKeyConst.BattleBaseInfo);
                foreach (var hash in all)
                {
                    if (!hash.Value.IsNullOrEmpty)
                    {
                        allInfo[hash.Name.ToString()] = (string)hash.Value;
                        IsGetValue = true;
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

        public string GetInfo(string key)
        {
            string value;
            allInfo.TryGetValue(key, out value);
            return value;
        }
    }

    /// <summary>
    /// 更新海选等级
    /// </summary>
    public class OperateUpdateCrossLevel : AbstractRedisOperate
    {
        int pcUid;
        int level;
        int star;

        public OperateUpdateCrossLevel(int pcUid, int level, int star)
        {
            this.pcUid = pcUid;
            this.level = level;
            this.star = star;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());

                HashEntry levelHash = new HashEntry(HashField_Character.CROSSLEVEL, level);
                HashEntry starHash = new HashEntry(HashField_Character.CROSSSCORE, star);
                HashEntry[] hashFields = new HashEntry[] { levelHash, starHash };

                redis.HashSet(key, hashFields);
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
    public class OperateAddPlayerBaseInfo : AbstractRedisOperate
    {
        int pcUid;
        RedisPlayerInfo info;

        public OperateAddPlayerBaseInfo(int pcUid, RedisPlayerInfo info)
        {
            this.pcUid = pcUid;
            this.info = info;
        }
        public override bool Execute()
        {
            try
            {
                if (info != null)
                {
                    var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                    string key = MakeKey(HashKeyConst.BattlePlayerInfo, pcUid);

                    List<HashEntry> list = new List<HashEntry>();
                    foreach (var kv in info.DataList)
                    {
                        HashEntry item = new HashEntry(kv.Key.ToString(), kv.Value.ToString());
                        list.Add(item);
                    }
                    redis.HashSet(key, list.ToArray());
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

    public class OperateUpdatePlayerPowerInfo : AbstractRedisOperate
    {
        int pcUid;
        long power;

        public OperateUpdatePlayerPowerInfo(int pcUid, long power)
        {
            this.pcUid = pcUid;
            this.power = power;
        }
        public override bool Execute()
        {
            try
            {
                if (power > 0)
                {
                    var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                    string key = MakeKey(HashKeyConst.BattlePlayerInfo, pcUid);

                    HashEntry battle = new HashEntry(HashField_Character.BATTLEPOWER, power);
                    HashEntry cross = new HashEntry(HashField_Character.CROSSPOWER, power);
                    HashEntry[] hashFields = new HashEntry[] { battle, cross, };
                    redis.HashSet(key, hashFields);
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

    /// <summary>
    /// 清空备份信息
    /// </summary>
    public class OperateClearBackupPlayerBaseInfo : AbstractRedisOperate
    {
        public OperateClearBackupPlayerBaseInfo() { }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.KeyDelete(HashKeyConst.BattleBackup);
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
    /// 备份信息
    /// </summary>
    public class OperateBackupPlayerBaseInfo : AbstractRedisOperate
    {
        int pcUid;
        RedisPlayerInfo info;

        public OperateBackupPlayerBaseInfo(int pcUid, RedisPlayerInfo info)
        {
            this.pcUid = pcUid;
            this.info = info;
        }
        public override bool Execute()
        {
            try
            {
                if (info != null)
                {
                    var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                    string key = MakeKey(HashKeyConst.BattlePlayerInfo, pcUid);

                    List<HashEntry> list = new List<HashEntry>();
                    foreach (var kv in info.DataList)
                    {
                        HashEntry item = new HashEntry(kv.Key.ToString(), kv.Value.ToString());
                        list.Add(item);
                    }
                    redis.HashSet(key, list.ToArray());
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

    public class OperateUpdateBattleFightInfo : AbstractRedisOperate
    {
        int pcUid;
        int groupId;
        int team;
        int index;
        int result;
        int oldTeam;
        public OperateUpdateBattleFightInfo(int pcUid, int groupId, int team, int index, int result, int oldTeam)
        {
            this.pcUid = pcUid;
            this.groupId = groupId;
            this.team = team;
            this.index = index;
            this.result = result;
            this.oldTeam = oldTeam;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.BattleFightInfo, groupId, team, index);
                HashEntry uidHash = new HashEntry(HFCrossBattleGroup.Uid.ToString(), pcUid);
                HashEntry groupHash = new HashEntry(HFCrossBattleGroup.Group.ToString(), groupId);
                HashEntry teamHash = new HashEntry(HFCrossBattleGroup.Team.ToString(), team);
                HashEntry indexHash = new HashEntry(HFCrossBattleGroup.Index.ToString(), index);
                HashEntry resultHash = new HashEntry(HFCrossBattleGroup.Result.ToString(), result);
                HashEntry oldTeamHash = new HashEntry(HFCrossBattleGroup.OldTeam.ToString(), oldTeam);
                HashEntry[] hashFields = new HashEntry[] { uidHash, groupHash, teamHash, indexHash, resultHash, oldTeamHash };
                redis.HashSet(key, hashFields);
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

    public class OperateBackupBattleFightInfo : AbstractRedisOperate
    {
        int pcUid;
        int groupId;
        int team;
        int index;
        int result;

        public OperateBackupBattleFightInfo(int pcUid, int groupId, int team, int index, int result)
        {
            this.pcUid = pcUid;
            this.groupId = groupId;
            this.team = team;
            this.index = index;
            this.result = result;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.BattleBackupFightInfo, groupId, team, index);


                HashEntry levelHash = new HashEntry(HFCrossBattleGroup.Uid.ToString(), pcUid);
                HashEntry uidHash = new HashEntry(HFCrossBattleGroup.Uid.ToString(), pcUid);
                HashEntry groupHash = new HashEntry(HFCrossBattleGroup.Group.ToString(), groupId);
                HashEntry teamHash = new HashEntry(HFCrossBattleGroup.Team.ToString(), team);
                HashEntry indexHash = new HashEntry(HFCrossBattleGroup.Index.ToString(), index);
                HashEntry[] hashFields = new HashEntry[] { uidHash, groupHash, teamHash, indexHash };

                redis.HashSet(key, hashFields);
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
    /// 清空备份信息
    /// </summary>
    public class OperateClearPlayerBaseInfo : AbstractRedisOperate
    {
        public OperateClearPlayerBaseInfo(List<int> uids)
        {
            this.uids = uids;
        }
        List<int> uids = new List<int>();

        List<string> keys = new List<string>();
        public void Add(int groupId, int team, int index)
        {
            string key = MakeKey(HashKeyConst.BattleFightInfo, groupId, team, index);
            keys.Add(key);
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var batch = redis.CreateBatch();
                //string key = MakeKey(HashKeyConst.BattlePlayers);
                //redis.KeyDelete(HashKeyConst.BattlePlayers);
                List<Task<bool>> tasks = new List<Task<bool>>();
                if (keys != null && keys.Count > 0)
                {
                    foreach (var key in keys)
                    {
                        Task<bool> task = batch.KeyDeleteAsync(key);
                        tasks.Add(task);
                    }
                }
                if (uids != null && uids.Count > 0)
                {
                    foreach (var uid in uids)
                    {
                        string key = MakeKey(HashKeyConst.BattlePlayers, uid);
                        Task<bool> task = batch.KeyDeleteAsync(key);
                        tasks.Add(task);
                    }
                }
                batch.Execute();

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

    public class OperateUpdateBattleFightResult : AbstractRedisOperate
    {
        CrossBattleTiming timing;
        int groupId;
        int team;
        int index;
        int result;
        public OperateUpdateBattleFightResult(int groupId, int team, int index, int result, CrossBattleTiming timing)
        {
            this.timing = timing;
            this.groupId = groupId;
            this.team = team;
            this.index = index;
            this.result = result;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.BattleFightInfo, groupId, team, index);
                redis.HashSet(key, HFCrossBattleGroup.Result.ToString(), result);

                //HashEntry levelHash = new HashEntry(HashField_CrossBattleGroup.Uid, pcUid);
                //HashEntry starHash = new HashEntry(HashField_CrossBattleGroup.Result, result);
                //HashEntry[] hashFields = new HashEntry[] { levelHash };
                //switch (timing)
                //{
                //    case CrossBattleTiming.BattleTime1:
                //        //保存结果
                //        redis.HashSet(key, HFCrossBattleGroup.Battle1.ToString(), result);
                //        break;
                //    case CrossBattleTiming.BattleTime2:
                //        redis.HashSet(key, HFCrossBattleGroup.Battle2.ToString(), result);
                //        break;
                //    case CrossBattleTiming.BattleTime3:
                //        redis.HashSet(key, HFCrossBattleGroup.Battle3.ToString(), result);
                //        break;
                //    case CrossBattleTiming.BattleTime4:
                //        redis.HashSet(key, HFCrossBattleGroup.Battle4.ToString(), result);
                //        break;
                //    case CrossBattleTiming.BattleTime5:
                //        redis.HashSet(key, HFCrossBattleGroup.Battle5.ToString(), result);
                //        break;
                //    case CrossBattleTiming.BattleTime6:
                //        redis.HashSet(key, HFCrossBattleGroup.Battle6.ToString(), result);
                //        break;
                //    default:
                //        break;
                //}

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

    public class OperateGetCrossBattleGroupFightInfo : AbstractRedisOperate
    {
        public Dictionary<int, CrossBattleGroupModel> groupList;
        public List<CrossBattleRedisGroupInfo> InfoLsit = new List<CrossBattleRedisGroupInfo>();

        public OperateGetCrossBattleGroupFightInfo(Dictionary<int, CrossBattleGroupModel> groupList)
        {
            this.groupList = groupList;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var batch = redis.CreateBatch();

                List<Task<HashEntry[]>> tasks = new List<Task<HashEntry[]>>();
                if (groupList != null && groupList.Count > 0)
                {
                    foreach (var group in groupList)
                    {
                        int groupId = group.Key;
                        foreach (var team in group.Value.List)
                        {
                            int teamId = team.Key;
                            foreach (var item in team.Value.List)
                            {
                                int indexId = item.Key;
                                string key = MakeKey(HashKeyConst.BattleFightInfo, groupId, teamId, indexId);
                                Task<HashEntry[]> task = batch.HashGetAllAsync(key);
                                tasks.Add(task);
                            }
                        }
                    }

                    batch.Execute();
                    var taskAll = Task.WhenAll(tasks);
                    taskAll.Wait();
                    HashEntry[][] infos = taskAll.Result;
                    Dictionary<HFCrossBattleGroup, object> dataList;
                    HFCrossBattleGroup infoKey;
                    for (int i = 0; i < infos.Length; i++)
                    {
                        dataList = new Dictionary<HFCrossBattleGroup, object>();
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
                            InfoLsit.Add(new CrossBattleRedisGroupInfo(dataList)); ;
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

        //public void AddBattleGroupInfo(int uid, int groupId, int teamId, int indexId)
        //{
        //    CrossBattleGroupModel group;
        //    if (groupList.TryGetValue(groupId, out group))
        //    {
        //        group.Add(uid, teamId, indexId);
        //    }
        //}
    }

    public class OperateGetCrossBattlePlayerBaseInfo : AbstractRedisOperate
    {
        List<int> uidDic;
        public Dictionary<int, RedisPlayerInfo> Players = new Dictionary<int, RedisPlayerInfo>();
        public OperateGetCrossBattlePlayerBaseInfo(List<int> uidDic)
        {
            this.uidDic = uidDic;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                var batch = redis.CreateBatch();
                List<Task<HashEntry[]>> tasks = new List<Task<HashEntry[]>>();
                if (uidDic != null && uidDic.Count > 0)
                {
                    foreach (var uid in uidDic)
                    {
                        string key = MakeKey(HashKeyConst.BattlePlayerInfo, uid);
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
                                ErrorText = ErrorLogText(new Exception(string.Format("OperateGetCrossBattlePlayerBaseInfo not ind info uid")));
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

    public class OperateUpdateBattleVedioInfo : AbstractRedisOperate
    {
        int groupId;
        int team;
        int index;
        string vedionName;
        public OperateUpdateBattleVedioInfo(int groupId, int team, int index, string vedionName)
        {
            this.groupId = groupId;
            this.team = team;
            this.index = index;
            this.vedionName = vedionName;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.BattleFightVedioList, groupId, team);
                redis.HashSet(key, index.ToString(), vedionName);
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


    public class OperateGetBattleVedioInfo : AbstractRedisOperate
    {
        private int groupId;
        private int teamId;
        //private int vedioId;
        public Dictionary<int, string> VedioList = new Dictionary<int, string>();
        public OperateGetBattleVedioInfo(int groupId, int teamId)
        {
            this.groupId = groupId;
            this.teamId = teamId;
            //this.vedioId = vedioId;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.BattleFightVedioList, groupId, teamId);
                HashEntry[] all = redis.HashGetAll(key);
                foreach (var hash in all)
                {
                    if (!hash.Value.IsNullOrEmpty)
                    {
                        int hashKey;
                        if (int.TryParse(hash.Name, out hashKey))
                        {
                            VedioList[hashKey] = hash.Value;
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


    //public class OperateRemoveCrossRankInfos : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int seasonNum;
    //    int group;
    //    int time;
    //    public OperateRemoveCrossRankInfos(int pcUid, int seasonNum, int group, int time)
    //    {
    //        this.pcUid = pcUid;
    //        this.seasonNum = seasonNum;
    //        this.group = group;
    //        this.time = time;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(SortedSetKeyConst.SeasonRank, seasonNum, group);
    //            redis.SortedSetRemove(key, string.Format("{0}|{1}", time, pcUid));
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

    public class OperateGetCrossRankInfosByRank : AbstractRedisOperate
    {
        int seasonNum;
        int group;
        int start;
        int stop;

        public Dictionary<int, PlayerBaseInfo> Characters;

        public OperateGetCrossRankInfosByRank(int seasonNum, int group, int start, int stop)
        {
            this.start = start;
            this.stop = stop;
            this.group = group;
            this.seasonNum = seasonNum;
        }

        public override bool Execute()
        {
            try
            {

                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string pckey = MakeKey(SortedSetKeyConst.SeasonResult, seasonNum, group);

                //long? rnk = redis.SortedSetRank(pckey, 10, Order.Descending);
                //SortedSetEntry[] setEntrys = redis.SortedSetRangeByScoreWithScores(pckey, 120, 130, Exclude.None, Order.Descending);
                SortedSetEntry[] setEntrys = redis.SortedSetRangeByRankWithScores(pckey, start, stop, Order.Descending);
                var batch = redis.CreateBatch();

                List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                foreach (var item in setEntrys)
                {
                    if (item.Element.IsNullOrEmpty)
                    {
                        continue;
                    }
                    string key = MakeKey(HashKeyConst.PlayerInfo, item.Element);
                    Task<RedisValue[]> task = batch.HashGetAsync(key, PlayerBaseInfo.playerBaseInfoHashFields);
                    tasks.Add(task);
                }

                batch.Execute();
                var taskAll = Task.WhenAll(tasks);
                taskAll.Wait();
                RedisValue[][] infos = taskAll.Result;

                Characters = new Dictionary<int, PlayerBaseInfo>();

                for (int i = 0; i < infos.GetLength(0); i++)
                {
                    PlayerBaseInfo character = new PlayerBaseInfo();
                    if (infos[i][0].IsNullOrEmpty)
                    {
                        //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的，这里第一个数据选择为uid) 
                        continue;
                    }
                    else
                    {
                        if (character.SetInfo(infos[i]))
                        {
                            Characters.Add(character.Uid, character);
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

    public class OperateGetCrossRankInfosByScore : AbstractRedisOperate
    {
        int uid;
        int seasonNum;
        int group;
        int star;
        int miniNum;
        Dictionary<int, int> range;

        public List<PlayerBaseInfo> Characters = new List<PlayerBaseInfo>();

        public OperateGetCrossRankInfosByScore(int uid, int seasonNum, int group, int star, int miniNum, Dictionary<int, int> range)
        {
            this.uid = uid;
            this.group = group;
            this.star = star;
            this.miniNum = miniNum;
            this.range = range;
            this.seasonNum = seasonNum;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string pckey = MakeKey(SortedSetKeyConst.SeasonRank, seasonNum, group);

                SortedSetEntry[] setEntrys = null;
                foreach (var kv in range)
                {
                    int start = star + kv.Key;
                    int stop = star + kv.Value;
                    setEntrys = redis.SortedSetRangeByScoreWithScores(pckey, start, stop, Exclude.None, Order.Descending);
                    if (setEntrys.Length >= miniNum)
                    {
                        break;
                    }
                }
                if (setEntrys == null)
                {
                    return true;
                }
                var batch = redis.CreateBatch();

                List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                foreach (var item in setEntrys)
                {
                    if (item.Element.IsNullOrEmpty)
                    {
                        continue;
                    }
                    if (item.Element != uid)
                    {
                        string[] arry = StringSplit.GetArray("|", item.Element.ToString());
                        if (arry.Length >= 2)
                        {
                            string key = MakeKey(HashKeyConst.PlayerInfo, arry[1]);
                            Task<RedisValue[]> task = batch.HashGetAsync(key, PlayerBaseInfo.playerBaseInfoHashFields);
                            tasks.Add(task);
                        }
                    }
                }

                batch.Execute();
                var taskAll = Task.WhenAll(tasks);
                taskAll.Wait();
                RedisValue[][] infos = taskAll.Result;

                Characters = new List<PlayerBaseInfo>();

                for (int i = 0; i < infos.GetLength(0); i++)
                {
                    PlayerBaseInfo character = new PlayerBaseInfo();
                    if (infos[i][0].IsNullOrEmpty)
                    {
                        //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的，这里第一个数据选择为uid) 
                        continue;
                    }
                    else
                    {
                        if (character.SetInfo(infos[i]))
                        {
                            Characters.Add(character);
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

    public class OperateGetCrossRankByScore : AbstractRedisOperate
    {
        int uid;
        int seasonNum;
        int group;
        int time;
        public int CrossRank;

        public OperateGetCrossRankByScore(int uid, int seasonNum, int group, int time)
        {
            this.uid = uid;
            this.seasonNum = seasonNum;
            this.group = group;
            this.time = time;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string pckey = MakeKey(SortedSetKeyConst.SeasonRank, seasonNum, group);

                long? rnk = redis.SortedSetRank(pckey, string.Format("{0}|{1}", time, uid), Order.Descending);
                if (rnk != null)
                {
                    CrossRank = (int)rnk;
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

    public class OperateUpdateCrossBattleResult : AbstractRedisOperate
    {
        int pcUid;
        int seasonNum;
        int group;
        int score;
        public OperateUpdateCrossBattleResult(int pcUid, int seasonNum, int group, int score)
        {
            this.pcUid = pcUid;
            this.seasonNum = seasonNum;
            this.group = group;
            this.score = score;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SortedSetKeyConst.SeasonResult, seasonNum, group);
                //更新新的
                redis.SortedSetAdd(key, pcUid, score);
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

    public class OperateGetCrossBattleResultByRank : AbstractRedisOperate
    {
        int seasonNum;
        int group;
        int start;
        int stop;

        public Dictionary<int, PlayerBaseInfo> Characters;

        public OperateGetCrossBattleResultByRank(int seasonNum, int group, int start, int stop)
        {
            this.start = start;
            this.stop = stop;
            this.group = group;
            this.seasonNum = seasonNum;
        }

        public override bool Execute()
        {
            try
            {

                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string pckey = MakeKey(SortedSetKeyConst.SeasonRank, seasonNum, group);

                //long? rnk = redis.SortedSetRank(pckey, 10, Order.Descending);
                //SortedSetEntry[] setEntrys = redis.SortedSetRangeByScoreWithScores(pckey, 120, 130, Exclude.None, Order.Descending);
                SortedSetEntry[] setEntrys = redis.SortedSetRangeByRankWithScores(pckey, start, stop, Order.Descending);
                var batch = redis.CreateBatch();

                List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                foreach (var item in setEntrys)
                {
                    if (item.Element.IsNullOrEmpty)
                    {
                        continue;
                    }
                    string uid = string.Empty;
                    string[] arry = StringSplit.GetArray("|", item.Element.ToString());
                    if (arry.Length >= 2)
                    {
                        uid = arry[1];
                    }
                    else
                    {
                        uid = item.Element;
                    }
                    string key = MakeKey(HashKeyConst.PlayerInfo, uid);
                    Task<RedisValue[]> task = batch.HashGetAsync(key, PlayerBaseInfo.playerBaseInfoHashFields);
                    tasks.Add(task);
                }

                batch.Execute();
                var taskAll = Task.WhenAll(tasks);
                taskAll.Wait();
                RedisValue[][] infos = taskAll.Result;

                Characters = new Dictionary<int, PlayerBaseInfo>();

                for (int i = 0; i < infos.GetLength(0); i++)
                {
                    PlayerBaseInfo character = new PlayerBaseInfo();
                    if (infos[i][0].IsNullOrEmpty)
                    {
                        //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的，这里第一个数据选择为uid) 
                        continue;
                    }
                    else
                    {
                        if (character.SetInfo(infos[i]))
                        {
                            Characters.Add(character.Uid, character);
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
}
