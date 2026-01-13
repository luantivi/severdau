using CommonUtility;
using EnumerateUtility;
using ServerModels;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServerShared;

namespace RedisUtility
{
    /// <summary>
    /// 保存执行时间
    /// </summary>
    public class OperateSetCrossChallengeInfo : AbstractRedisOperate
    {
        string key;
        int lastCheckTime;

        public OperateSetCrossChallengeInfo(string key ,int lastCheckTime)
        {
            this.lastCheckTime = lastCheckTime;
            this.key = key;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.HashSet(HashKeyConst.ChallengeBaseInfo, key, lastCheckTime);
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
    public class OperateGetCrossChallengeInfo : AbstractRedisOperate
    {
        private Dictionary<string, string> allInfo = new Dictionary<string, string>();
        public bool IsGetValue;
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                HashEntry[] all = redis.HashGetAll(HashKeyConst.ChallengeBaseInfo);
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


    public class OperateGetCrossChallengeGroupFightInfo : AbstractRedisOperate
    {
        public Dictionary<int, CrossChallengeGroupModel> groupList;
        public List<CrossBattleRedisGroupInfo> InfoLsit = new List<CrossBattleRedisGroupInfo>();

        public OperateGetCrossChallengeGroupFightInfo(Dictionary<int, CrossChallengeGroupModel> groupList)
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
                                string key = MakeKey(HashKeyConst.ChallengeBattleFightInfo, groupId, teamId, indexId);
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
    }

    public class OperateUpdateCrossChallengeBattleFightResult : AbstractRedisOperate
    {
        CrossBattleTiming timing;
        int groupId;
        int team;
        int index;
        int result;

        public OperateUpdateCrossChallengeBattleFightResult(int groupId, int team, int index, int result, CrossBattleTiming timing)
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
                string key = MakeKey(HashKeyConst.ChallengeBattleFightInfo, groupId, team, index);
                redis.HashSet(key, HFCrossBattleGroup.Result.ToString(), result);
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

    #region PlayerInfo

    /// <summary>
    /// 更新海选等级
    /// </summary>
    public class OperateUpdateCrossChallengeLevel : AbstractRedisOperate
    {
        int pcUid;
        int level;
        int star;

        public OperateUpdateCrossChallengeLevel(int pcUid, int level, int star)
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

                HashEntry levelHash = new HashEntry(HashField_Character.CROSSCHALLENGELEVEL, level);
                HashEntry starHash = new HashEntry(HashField_Character.CROSSCHALLENGSCORE, star);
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
    public class OperateCrossChallengeAddPlayerBaseInfo : AbstractRedisOperate
    {
        int pcUid;
        RedisPlayerInfo info;

        public OperateCrossChallengeAddPlayerBaseInfo(int pcUid, RedisPlayerInfo info)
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
                    string key = MakeKey(HashKeyConst.ChallengeBattlePlayerInfo, pcUid);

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

    public class OperateUpdateCrossChallengePlayerPowerInfo : AbstractRedisOperate
    {
        int pcUid;
        long power;
        private string queueBattlePowerStr;

        public OperateUpdateCrossChallengePlayerPowerInfo(int pcUid, long power, string queueBattlePowerStr)
        {
            this.pcUid = pcUid;
            this.power = power;
            this.queueBattlePowerStr = queueBattlePowerStr;
        }

        public override bool Execute()
        {
            try
            {
                if (power > 0)
                {
                    var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                    string key = MakeKey(HashKeyConst.ChallengeBattlePlayerInfo, pcUid);

                    //HashEntry battle = new HashEntry(HashField_Character.BATTLEPOWER, power);
                    HashEntry cross = new HashEntry(HashField_Character.CROSSCHALLENGEPOWER, power);
                    HashEntry crossPowerQueue = new HashEntry(HashField_Character.CROSSCHALLENGEQUEUEPOWER, queueBattlePowerStr);
                    HashEntry[] hashFields = new HashEntry[] { cross, crossPowerQueue };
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

    public class OperateGetCrossChallengePlayerBaseInfo : AbstractRedisOperate
    {
        List<int> uidDic;
        public Dictionary<int, RedisPlayerInfo> Players = new Dictionary<int, RedisPlayerInfo>();
        public OperateGetCrossChallengePlayerBaseInfo(List<int> uidDic)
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
                        string key = MakeKey(HashKeyConst.ChallengeBattlePlayerInfo, uid);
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
                                ErrorText = ErrorLogText(new Exception(string.Format("OperateGetCrossChallengePlayerBaseInfo not ind info uid")));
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

    public class OperateUpdateCrossChallengeBattleFightInfo : AbstractRedisOperate
    {
        int pcUid;
        int groupId;
        int team;
        int index;
        int result;
        int oldTeam;

        public OperateUpdateCrossChallengeBattleFightInfo(int pcUid, int groupId, int team, int index, int result, int oldTeam)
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
                string key = MakeKey(HashKeyConst.ChallengeBattleFightInfo, groupId, team, index);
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

    /// <summary>
    /// 清空备份信息
    /// </summary>
    public class OperateClearCrossChallengePlayerBaseInfo : AbstractRedisOperate
    {
        public OperateClearCrossChallengePlayerBaseInfo(List<int> uids)
        {
            this.uids = uids;
        }
        List<int> uids = new List<int>();

        List<string> keys = new List<string>();
        public void Add(int groupId, int team, int index)
        {
            string key = MakeKey(HashKeyConst.ChallengeBattleFightInfo, groupId, team, index);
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
                        string key = MakeKey(HashKeyConst.ChallengeBattlePlayers, uid);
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

    #endregion

    public class OperateUpdateCrossChallengeVedioInfo : AbstractRedisOperate
    {
        int groupId;
        int team;
        int index;
        string vedionName;

        public OperateUpdateCrossChallengeVedioInfo(int groupId, int team, int index, string vedionName)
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
                string key = MakeKey(HashKeyConst.ChallengeBattleFightVedioList, groupId, team);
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

    public class OperateGetCrossChallengeVedioInfo : AbstractRedisOperate
    {
        private int groupId;
        private int teamId;
        //private int vedioId;
        public Dictionary<int, string> VedioList = new Dictionary<int, string>();

        public OperateGetCrossChallengeVedioInfo(int groupId, int teamId)
        {
            this.groupId = groupId;
            this.teamId = teamId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.ChallengeBattleFightVedioList, groupId, teamId);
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


    public class OperateGetCrossChallengeGroupBattleInfo : AbstractRedisOperate
    {
        public class GroupBattleInfo
        {
            public int GroupId { get; set; }
            public int TeamIdId { get; set; }

            public Dictionary<int, string> BattleInfo = new Dictionary<int, string>();
        }

        public Dictionary<int, CrossChallengeGroupModel> groupList;

        public List<GroupBattleInfo> BattleInfos = new List<GroupBattleInfo>();

        public OperateGetCrossChallengeGroupBattleInfo(Dictionary<int, CrossChallengeGroupModel> groupList)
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
                            string key = MakeKey(HashKeyConst.ChallengeBattleFightBattleInfoList, groupId, team.Key);
                            Task<HashEntry[]> task = batch.HashGetAllAsync(key);
                            tasks.Add(task);
                        }
                    }

                    batch.Execute();
                    var taskAll = Task.WhenAll(tasks);
                    taskAll.Wait();
                    HashEntry[][] infos = taskAll.Result;
                    for (int i = 0; i < infos.Length; i++)
                    {
                        HashEntry[] all = infos[i];
                        foreach (var hash in all)
                        {
                            if (!hash.Value.IsNullOrEmpty)
                            {
                                List<int> stringList = ((string) hash.Name).ToList('_');
                                if (stringList.Count == 3)
                                {
                                    GroupBattleInfo battleInfo = new GroupBattleInfo() {GroupId = stringList[0], TeamIdId = stringList[1]};
                                    battleInfo.BattleInfo[stringList[2]] = hash.Value;
                                    BattleInfos.Add(battleInfo);
                                }
                            }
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

    public class OperateUpdateCrossChallengeBattleInfo : AbstractRedisOperate
    {
        int groupId;
        int team;
        int index;
        string vedionName;

        public OperateUpdateCrossChallengeBattleInfo(int groupId, int team, int index, string vedionName)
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
                string key = MakeKey(HashKeyConst.ChallengeBattleFightBattleInfoList, groupId, team);
                redis.HashSet(key, $"{groupId}_{team}_{index}", vedionName);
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

    public class OperateGetCrossChallengeBattleInfo : AbstractRedisOperate
    {
        private int groupId;
        private int teamId;

        public Dictionary<int, string> VedioList = new Dictionary<int, string>();

        public OperateGetCrossChallengeBattleInfo(int groupId, int teamId)
        {
            this.groupId = groupId;
            this.teamId = teamId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.ChallengeBattleFightBattleInfoList, groupId, teamId);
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

    //public class OperateGetCrossChallengeRankInfosByRank : AbstractRedisOperate
    //{
    //    int seasonNum;
    //    int group;
    //    int start;
    //    int stop;

    //    public Dictionary<int, PlayerBaseInfo> Characters;

    //    public OperateGetCrossChallengeRankInfosByRank(int seasonNum, int group, int start, int stop)
    //    {
    //        this.start = start;
    //        this.stop = stop;
    //        this.group = group;
    //        this.seasonNum = seasonNum;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {

    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string pckey = MakeKey(SortedSetKeyConst.CrossChallengeSeasonResult, seasonNum, group);

    //            //long? rnk = redis.SortedSetRank(pckey, 10, Order.Descending);
    //            //SortedSetEntry[] setEntrys = redis.SortedSetRangeByScoreWithScores(pckey, 120, 130, Exclude.None, Order.Descending);
    //            SortedSetEntry[] setEntrys = redis.SortedSetRangeByRankWithScores(pckey, start, stop, Order.Descending);
    //            var batch = redis.CreateBatch();

    //            List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
    //            foreach (var item in setEntrys)
    //            {
    //                if (item.Element.IsNullOrEmpty)
    //                {
    //                    continue;
    //                }
    //                string key = MakeKey(HashKeyConst.PlayerInfo, item.Element);
    //                Task<RedisValue[]> task = batch.HashGetAsync(key, PlayerBaseInfo.playerBaseInfoHashFields);
    //                tasks.Add(task);
    //            }

    //            batch.Execute();
    //            var taskAll = Task.WhenAll(tasks);
    //            taskAll.Wait();
    //            RedisValue[][] infos = taskAll.Result;

    //            Characters = new Dictionary<int, PlayerBaseInfo>();

    //            for (int i = 0; i < infos.GetLength(0); i++)
    //            {
    //                PlayerBaseInfo character = new PlayerBaseInfo();
    //                if (infos[i][0].IsNullOrEmpty)
    //                {
    //                    //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的，这里第一个数据选择为uid) 
    //                    continue;
    //                }
    //                else
    //                {
    //                    if (character.SetInfo(infos[i]))
    //                    {
    //                        Characters.Add(character.Uid, character);
    //                    }
    //                }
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

    //public class OperateGetCrossChallengeRankInfosByScore : AbstractRedisOperate
    //{
    //    int uid;
    //    int seasonNum;
    //    int group;
    //    int star;
    //    int miniNum;
    //    Dictionary<int, int> range;

    //    public List<PlayerBaseInfo> Characters = new List<PlayerBaseInfo>();

    //    public OperateGetCrossChallengeRankInfosByScore(int uid, int seasonNum, int group, int star, int miniNum, Dictionary<int, int> range)
    //    {
    //        this.uid = uid;
    //        this.group = group;
    //        this.star = star;
    //        this.miniNum = miniNum;
    //        this.range = range;
    //        this.seasonNum = seasonNum;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string pckey = MakeKey(SortedSetKeyConst.CrossChallengeSeasonRank, seasonNum, group);

    //            SortedSetEntry[] setEntrys = null;
    //            foreach (var kv in range)
    //            {
    //                int start = star + kv.Key;
    //                int stop = star + kv.Value;
    //                setEntrys = redis.SortedSetRangeByScoreWithScores(pckey, start, stop, Exclude.None, Order.Descending);
    //                if (setEntrys.Length >= miniNum)
    //                {
    //                    break;
    //                }
    //            }
    //            if (setEntrys == null)
    //            {
    //                return true;
    //            }
    //            var batch = redis.CreateBatch();

    //            List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
    //            foreach (var item in setEntrys)
    //            {
    //                if (item.Element.IsNullOrEmpty)
    //                {
    //                    continue;
    //                }
    //                if (item.Element != uid)
    //                {
    //                    string[] arry = StringSplit.GetArray("|", item.Element.ToString());
    //                    if (arry.Length >= 2)
    //                    {
    //                        string key = MakeKey(HashKeyConst.PlayerInfo, arry[1]);
    //                        Task<RedisValue[]> task = batch.HashGetAsync(key, PlayerBaseInfo.playerBaseInfoHashFields);
    //                        tasks.Add(task);
    //                    }
    //                }
    //            }

    //            batch.Execute();
    //            var taskAll = Task.WhenAll(tasks);
    //            taskAll.Wait();
    //            RedisValue[][] infos = taskAll.Result;

    //            Characters = new List<PlayerBaseInfo>();

    //            for (int i = 0; i < infos.GetLength(0); i++)
    //            {
    //                PlayerBaseInfo character = new PlayerBaseInfo();
    //                if (infos[i][0].IsNullOrEmpty)
    //                {
    //                    //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的，这里第一个数据选择为uid) 
    //                    continue;
    //                }
    //                else
    //                {
    //                    if (character.SetInfo(infos[i]))
    //                    {
    //                        Characters.Add(character);
    //                    }
    //                }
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

    //public class OperateGetCrossChallengeRankByScore : AbstractRedisOperate
    //{
    //    int uid;
    //    int seasonNum;
    //    int group;
    //    int time;
    //    public int CrossRank;

    //    public OperateGetCrossChallengeRankByScore(int uid, int seasonNum, int group, int time)
    //    {
    //        this.uid = uid;
    //        this.seasonNum = seasonNum;
    //        this.group = group;
    //        this.time = time;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string pckey = MakeKey(SortedSetKeyConst.CrossChallengeSeasonRank, seasonNum, group);

    //            long? rnk = redis.SortedSetRank(pckey, string.Format("{0}|{1}", time, uid), Order.Descending);
    //            if (rnk != null)
    //            {
    //                CrossRank = (int)rnk;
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

    //public class OperateUpdateCrossChallengeResult : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int seasonNum;
    //    int group;
    //    int score;

    //    public OperateUpdateCrossChallengeResult(int pcUid, int seasonNum, int group, int score)
    //    {
    //        this.pcUid = pcUid;
    //        this.seasonNum = seasonNum;
    //        this.group = group;
    //        this.score = score;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(SortedSetKeyConst.CrossChallengeSeasonResult, seasonNum, group);
    //            //更新新的
    //            redis.SortedSetAdd(key, pcUid, score);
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

    //public class OperateGetCrossChallengeResultByRank : AbstractRedisOperate
    //{
    //    int seasonNum;
    //    int group;
    //    int start;
    //    int stop;

    //    public Dictionary<int, PlayerBaseInfo> Characters;

    //    public OperateGetCrossChallengeResultByRank(int seasonNum, int group, int start, int stop)
    //    {
    //        this.start = start;
    //        this.stop = stop;
    //        this.group = group;
    //        this.seasonNum = seasonNum;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {

    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string pckey = MakeKey(SortedSetKeyConst.CrossChallengeSeasonRank, seasonNum, group);

    //            //long? rnk = redis.SortedSetRank(pckey, 10, Order.Descending);
    //            //SortedSetEntry[] setEntrys = redis.SortedSetRangeByScoreWithScores(pckey, 120, 130, Exclude.None, Order.Descending);
    //            SortedSetEntry[] setEntrys = redis.SortedSetRangeByRankWithScores(pckey, start, stop, Order.Descending);
    //            var batch = redis.CreateBatch();

    //            List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
    //            foreach (var item in setEntrys)
    //            {
    //                if (item.Element.IsNullOrEmpty)
    //                {
    //                    continue;
    //                }
    //                string uid = string.Empty;
    //                string[] arry = StringSplit.GetArray("|", item.Element.ToString());
    //                if (arry.Length >= 2)
    //                {
    //                    uid = arry[1];
    //                }
    //                else
    //                {
    //                    uid = item.Element;
    //                }
    //                string key = MakeKey(HashKeyConst.PlayerInfo, uid);
    //                Task<RedisValue[]> task = batch.HashGetAsync(key, PlayerBaseInfo.playerBaseInfoHashFields);
    //                tasks.Add(task);
    //            }

    //            batch.Execute();
    //            var taskAll = Task.WhenAll(tasks);
    //            taskAll.Wait();
    //            RedisValue[][] infos = taskAll.Result;

    //            Characters = new Dictionary<int, PlayerBaseInfo>();

    //            for (int i = 0; i < infos.GetLength(0); i++)
    //            {
    //                PlayerBaseInfo character = new PlayerBaseInfo();
    //                if (infos[i][0].IsNullOrEmpty)
    //                {
    //                    //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的，这里第一个数据选择为uid) 
    //                    continue;
    //                }
    //                else
    //                {
    //                    if (character.SetInfo(infos[i]))
    //                    {
    //                        Characters.Add(character.Uid, character);
    //                    }
    //                }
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
}
