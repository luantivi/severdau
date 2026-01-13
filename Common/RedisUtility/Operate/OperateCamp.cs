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
    ///排名基础信息
    /// </summary>
    public class PlayerRankInfo
    {
        public int Uid = 0;
        public int MainId = 0;
        public string Name = string.Empty;
        public int Sex = 0;
        public int Level = 0;
        public int CampId = 0;
        public int HeroId = 0;
        public int BattlePower = 0;
        //public int Family = 0;//等家族有了再添加

        public int Icon = 0;
        public bool ShowDIYIcon = false;
        public int IconFrame = 0;

        public bool IsOnline = false;
        public int LastLogoutTime = 0;


        //public int Prestige = 0;
        public int HisPrestige = 0;
        public int GodType = 0;


        public static RedisValue[] playerBaseInfoHashFields = new RedisValue[]
         {
            HashField_Character.UID,
            HashField_Character.MainId,
            HashField_Character.NAME,
            HashField_Character.SEX,
            HashField_Character.HEROID,

            HashField_Character.ICON,
            HashField_Character.SHOWDIYICON,
            HashField_Character.ICONFRAME,

            HashField_Character.LEVEL,
            HashField_Character.CAMPID,
            HashField_Character.BATTLEPOWER,

            HashField_Character.ISONLINE,
            HashField_Character.LASTLOGOUTTIME,

            //HashField_Character.PRESTIGE,
            HashField_Character.HISTORYPRESTIGE,
            HashField_Character.GODTYPE,
         };

        public bool SetInfo(RedisValue[] info)
        {
            this.Uid = (int)info[0];
            this.MainId = (int)info[1];
            this.Name = info[2];
            this.Sex = (int)info[3];
            this.HeroId = (int)info[4];

            this.Icon = (int)info[5];
            this.ShowDIYIcon = (bool)info[6];
            this.IconFrame = (int)info[7];

            this.Level = (int)info[8];
            this.CampId = (int)info[9];
            this.BattlePower = (int)info[10];

            this.IsOnline = (bool)info[11];
            this.LastLogoutTime = (int)info[12];

            this.HisPrestige = (int)info[13];
            this.GodType = (int)info[14];

            return true;
        }
    }

    /// <summary>
    /// 阵营榜单信息
    /// </summary>
    public class RankInfo
    {
        public int Period = 0;
        public DateTime begin;
        public DateTime end;

        public static RedisValue[] CampRankHashFields = new RedisValue[]
         {
            HashField_Rank.PeriodId,
            HashField_Rank.Begin,
            HashField_Rank.End
         };

        public bool SetInfo(RedisValue[] info)
        {
            Period = (int)info[0];
            begin = DateTime.Parse(info[1]);
            end = DateTime.Parse(info[2]);
            return true;
        }
    }

    public class WorshipRedisInfo
    {
        public int Rank;
        public int Uid;
        public string Name;
        public int ModelId;
        public int HeroId;
        public int Icon;
        public int Level;
        public int BattlePower;
        public int GodType;
    }

    public class OperateGetCampElectionRank : AbstractRedisOperate
    {
        public SortedSetEntry[] entrys = null;
        int serverId;
        int campId;
        int start; //eg:0,10-1
        int stop;

        public OperateGetCampElectionRank(int serverId, int campId, int start, int stop)
        {
            this.serverId = serverId;
            this.campId = campId;
            this.start = start;
            this.stop = stop;

        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SortedSetKeyConst.CampElectionRank, serverId.ToString(), campId.ToString());
                SortedSetEntry[] tempEntrys = redis.SortedSetRangeByRankWithScores(key, start, stop, Order.Descending);
                entrys = tempEntrys;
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

    public class OperateVoteForCampElectionRank : AbstractRedisOperate
    {
        //int serverId;
        //int campId;
        //int Uid;
        //int Tickets;

        //public OperateVoteForCampElectionRank(int serverId, int campId, int uid, int tickets)
        //{
        //    this.serverId = serverId;
        //    this.campId = campId;
        //    Uid = uid;
        //    Tickets = tickets;
        //}

        DateTime nowTime;
        int incrementValue;
        string scorekey;
        string timekey;
        int uid;
        RankType rankType;

        public OperateVoteForCampElectionRank(int serverId, int campId, RankType rankType, int uid, int incrementValue, DateTime nowTime)
        {
            this.incrementValue = incrementValue;
            this.nowTime = nowTime;
            this.uid = uid;
            this.rankType = rankType;

            scorekey = HashKeyConst.GetScoreKey(serverId, campId, rankType);
            timekey = HashKeyConst.GetTimeKey(serverId, campId, rankType);

        }

        public override bool Execute()
        {
            try
            {
                //var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //string key = MakeKey(SortedSetKeyConst.CampElectionRank, serverId.ToString(), campId.ToString());
                //redis.SortedSetIncrement(key, Uid, Tickets);

                if (string.IsNullOrEmpty(scorekey) || string.IsNullOrEmpty(timekey))
                {
                    ErrorText = ErrorLogText(new Exception(string.Format("OperateVoteForCampElectionRank not find rank type {0}", rankType)));
                    return false;
                }

                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.HashIncrement(scorekey, uid, incrementValue);
                redis.HashSet(timekey, uid, nowTime.ToString());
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

    public class OperateRunInCampElection : AbstractRedisOperate
    {
        int serverId;
        int campId;
        int Uid;

        public OperateRunInCampElection(int serverId, int campId, int uid)
        {
            this.serverId = serverId;
            this.campId = campId;
            Uid = uid;
        }

        DateTime nowTime;
        string scorekey;
        string timekey;
        int uid;
        RankType rankType;

        public OperateRunInCampElection(int serverId, int campId, RankType rankType, int uid, DateTime nowTime)
        {
            this.nowTime = nowTime;
            this.uid = uid;
            this.rankType = rankType;

            scorekey = HashKeyConst.GetScoreKey(serverId, campId, rankType);
            timekey = HashKeyConst.GetTimeKey(serverId, campId, rankType);

        }

        public override bool Execute()
        {
            m_result = 1;
            try
            {
                if (string.IsNullOrEmpty(scorekey) || string.IsNullOrEmpty(timekey))
                {
                    ErrorText = ErrorLogText(new Exception(string.Format("OperateRunInCampElection not find rank type {0}", rankType)));
                    return false;
                }

                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                if (redis.HashExists(scorekey, uid))
                {
                    m_result = 2;
                }
                else
                {
                    redis.HashIncrement(scorekey, uid, 0);
                    redis.HashSet(timekey, uid, nowTime.ToString());
                }

                //var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //string key = MakeKey(SortedSetKeyConst.CampElectionRank, serverId.ToString(), campId.ToString());
                //double? value = redis.SortedSetScore(key, Uid);
                //double temp = value ?? 0;
                //if (temp <= 0)
                //{
                //    redis.SortedSetAdd(key, Uid, double.Epsilon, CommandFlags.FireAndForget);//添加极小量防止重复添加
                //}
                //else
                //{
                //    m_result = 2;
                //}
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            return true;
        }
    }

    public class OperateGetCampRank : AbstractRedisOperate
    {
        public SortedSetEntry[] entrys = null;
        int serverId;
        int campId;
        int start; //eg:0,10-1
        int stop;

        public OperateGetCampRank(int serverId, int campId, int start, int stop)
        {
            this.serverId = serverId;
            this.campId = campId;
            this.start = start;
            this.stop = stop;

        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SortedSetKeyConst.CampPrestigeRank, serverId.ToString(), campId.ToString());
                SortedSetEntry[] tempEntrys = redis.SortedSetRangeByRankWithScores(key, start, stop, Order.Descending);
                entrys = tempEntrys;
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

    public class OperateGetCampRankInfoList : AbstractRedisOperate
    {
        public Dictionary<int, PlayerRankInfo> Players = new Dictionary<int, PlayerRankInfo>();
        List<int> uids = new List<int>();
        public OperateGetCampRankInfoList(List<int> uids)
        {
            this.uids = uids;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                var batch = redis.CreateBatch();

                List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                if (uids != null && uids.Count > 0)
                {
                    foreach (var item in uids)
                    {
                        string key = MakeKey(HashKeyConst.PlayerInfo, item);
                        Task<RedisValue[]> task = batch.HashGetAsync(key, PlayerRankInfo.playerBaseInfoHashFields);
                        tasks.Add(task);
                    }

                    batch.Execute();
                    var taskAll = Task.WhenAll(tasks);
                    taskAll.Wait();
                    RedisValue[][] infos = taskAll.Result;

                    Players = new Dictionary<int, PlayerRankInfo>();

#if DEBUG
                    //为了前端显示
                    foreach (var item in uids)
                    {
                        Players[item] = new PlayerRankInfo() { Uid = item };
                    }
#endif
                    for (int i = 0; i < infos.Length; i++)
                    {
                        PlayerRankInfo character = new PlayerRankInfo();

                        if (infos[i][0].IsNullOrEmpty)
                        {
                            //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的，这里第一个数据选择为uid)
                            //破损数据也需要，否则无法发奖
                            continue;
                        }
                        else
                        {
                            if (character.SetInfo(infos[i]))
                            {
                                Players[character.Uid] = character;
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

    public class OperateGetCampRankInfo : AbstractRedisOperate
    {
        int pcUid;
        int serverId;
        PlayerRankInfo Player = new PlayerRankInfo();
        public OperateGetCampRankInfo(int pcUid, int serverId)
        {
            this.pcUid = pcUid;
            this.serverId = serverId;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());


                RedisValue[] values = redis.HashGet(key, PlayerRankInfo.playerBaseInfoHashFields);
                if (values[0].IsNullOrEmpty)
                {
                    //如果有坏数据返回查找错误(注：这里不是一个严格的判断，只是以第一个数据为依据判断的）
                    m_result = -1;
                    return false;
                }
                else
                {
                    Player.SetInfo(values);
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

    public class OperateSetCamp : AbstractRedisOperate
    {
        int pcUid;
        int serverId;
        int campId;
        public OperateSetCamp(int pcUid, int serverId, int campId)
        {
            this.pcUid = pcUid;
            this.serverId = serverId;
            this.campId = campId;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());

                //HashEntry faceIconHash = new HashEntry(HashField_Character.FACEICON, faceIcon);
                HashEntry campIdHash = new HashEntry(HashField_Character.CAMPID, campId);
                HashEntry[] hashFields = new HashEntry[] { campIdHash };
                redis.HashSet(key, hashFields, CommandFlags.FireAndForget);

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

    public class OperateChangeCampRank : AbstractRedisOperate
    {
        int pcUid;
        int serverId;
        int campId;
        public OperateChangeCampRank(int pcUid, int serverId, int campId)
        {
            this.pcUid = pcUid;
            this.serverId = serverId;
            this.campId = campId;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SortedSetKeyConst.CampPrestigeRank, serverId, campId);
                string electionKey = MakeKey(SortedSetKeyConst.CampElectionRank, serverId, campId);
                //榜单上清理单个数据
                redis.SortedSetRemove(key, pcUid);
                redis.SortedSetRemove(key, pcUid);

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

    //public class OperateAddPrestige : AbstractRedisOperate
    //{
    //    public int PcUid;
    //    public int Score;
    //    public int MainId;
    //    public int CampId;
    //    public double HistoryPrestige;
    //    //public double CurHighestScore;

    //    public OperateAddPrestige(int mainId, int campId, int pcUid, int score)
    //    {
    //        PcUid = pcUid;
    //        Score = score;
    //        MainId = mainId;
    //        CampId = campId;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(SortedSetKeyConst.CampPrestigeRank, MainId, CampId);
    //            double curScore = redis.SortedSetIncrement(key, PcUid, Score);

    //            //维护当前声望值
    //            string charkey = MakeKey(HashKeyConst.PlayerInfo, PcUid);
    //            //redis.HashSetAsync(charkey, HashField_Character.PRESTIGE, curScore, When.Always, CommandFlags.FireAndForget);

    //            //维护累计声望
    //            redis.HashIncrement(charkey, HashField_Character.HISTORYPRESTIGE, Score, CommandFlags.FireAndForget);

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

    public class OperateAddPrestige : AbstractRedisOperate
    {
        public int PcUid;
        public int Score;
        public int MainId;
        public int CampId;
        public double HistoryPrestige;
        //public double CurHighestScore;

        DateTime nowTime;
        int incrementValue;
        string scorekey;
        string timekey;
        int uid;
        RankType rankType;

        public OperateAddPrestige(int mainId, int campId, int pcUid, int score)
        {
            PcUid = pcUid;
            Score = score;
            MainId = mainId;
            CampId = campId;
        }

        public OperateAddPrestige(int serverId, int campId, RankType rankType, int uid, int incrementValue, DateTime nowTime)
        {
            this.incrementValue = incrementValue;
            this.nowTime = nowTime;
            this.uid = uid;
            this.rankType = rankType;

            scorekey = HashKeyConst.GetScoreKey(serverId, campId, rankType);
            timekey = HashKeyConst.GetTimeKey(serverId, campId, rankType);

        }

        public override bool Execute()
        {
            try
            {
                //var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //string key = MakeKey(SortedSetKeyConst.CampPrestigeRank, MainId, CampId);
                //double curScore = redis.SortedSetIncrement(key, PcUid, Score);

                if (string.IsNullOrEmpty(scorekey) || string.IsNullOrEmpty(timekey))
                {
                    ErrorText = ErrorLogText(new Exception(string.Format("OperateIncrementCampRankScore not find rank type {0}", rankType)));
                    return false;
                }

                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.HashIncrement(scorekey, uid, incrementValue);
                redis.HashSet(timekey, uid, nowTime.ToString());


                string charkey = MakeKey(HashKeyConst.PlayerInfo, uid);
                //维护累计声望
                redis.HashIncrement(charkey, HashField_Character.HISTORYPRESTIGE, incrementValue, CommandFlags.FireAndForget);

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

    public class OperateUpdateBattlePower : AbstractRedisOperate
    {
        public int PcUid;
        public int Score;

        public OperateUpdateBattlePower(int pcUid, int battlePower)
        {
            PcUid = pcUid;
            Score = battlePower;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //
                string charkey = MakeKey(HashKeyConst.PlayerInfo, PcUid);
                //redis.HashSetAsync(charkey, HashField_Character.PRESTIGE, curScore, When.Always, CommandFlags.FireAndForget);
                redis.HashSet(charkey, HashField_Character.BATTLEPOWER, Score, When.Always, CommandFlags.FireAndForget);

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

    public class OperateLoadMaxBattlePower : AbstractRedisOperate
    {
        public int PcUid;
        public int BattlePower;
        public int HeroLevel;
        public OperateLoadMaxBattlePower(int pcUid)
        {
            PcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string charkey = MakeKey(HashKeyConst.PlayerInfo, PcUid);
                //BattlePower = (int)redis.HashGet(charkey, HashField_Character.MAXBATTLEPOWER);
                //HeroLevel = (int)redis.HashGet(charkey, HashField_Character.MAXHEROLEVEL);
                RedisValue[] hashFields = new RedisValue[]
                {
                    HashField_Character.MAXBATTLEPOWER,
                    HashField_Character.MAXHEROLEVEL,
                };
                RedisValue[] values = redis.HashGet(charkey, hashFields);
                if (!values[0].IsNullOrEmpty)
                {
                    BattlePower = (int)values[0];
                    HeroLevel = (int)values[1];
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

    public class OperateUpdateMaxBattlePower : AbstractRedisOperate
    {
        public int PcUid;
        public int Score;

        public OperateUpdateMaxBattlePower(int pcUid, int battlePower)
        {
            PcUid = pcUid;
            Score = battlePower;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //
                string charkey = MakeKey(HashKeyConst.PlayerInfo, PcUid);
                //redis.HashSetAsync(charkey, HashField_Character.PRESTIGE, curScore, When.Always, CommandFlags.FireAndForget);
                redis.HashSet(charkey, HashField_Character.MAXBATTLEPOWER, Score, When.Always, CommandFlags.FireAndForget);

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

    public class OperateUpdateMaxHeroLevel : AbstractRedisOperate
    {
        public int PcUid;
        public int level;

        public OperateUpdateMaxHeroLevel(int pcUid, int level)
        {
            PcUid = pcUid;
            this.level = level;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //
                string charkey = MakeKey(HashKeyConst.PlayerInfo, PcUid);
                //redis.HashSetAsync(charkey, HashField_Character.PRESTIGE, curScore, When.Always, CommandFlags.FireAndForget);
                redis.HashSet(charkey, HashField_Character.MAXHEROLEVEL, level, When.Always, CommandFlags.FireAndForget);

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

    public class OperateClearPrestigeRank : AbstractRedisOperate
    {
        int serverId;
        int campId;
        int period;

        public OperateClearPrestigeRank(int mainId, int camp, int curPeriod)
        {
            serverId = mainId;
            campId = camp;
            period = curPeriod;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //string sortedKey = MakeKey(SortedSetKeyConst.CampPrestigeRank, serverId, campId);

                ////redis.SortedSetRemoveRangeByRank(sortedKey, 0, -1);
                //if (redis.KeyExists(sortedKey))
                //{
                //    redis.KeyDelete(sortedKey);
                //}

                string oldKey = MakeKey(HashKeyConst.RankCampPrestigeRestore, serverId, campId, period - 2);
                if (redis.KeyExists(oldKey))
                {
                    redis.KeyDelete(oldKey);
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

    //public class OperateRestorePrestigeRank : AbstractRedisOperate
    //{
    //    int serverId;
    //    int campId;
    //    int periodId;

    //    public OperateRestorePrestigeRank(int mainId, int camp, int period)
    //    {
    //        serverId = mainId;
    //        campId = camp;
    //        periodId = period;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string sortedKey = MakeKey(SortedSetKeyConst.CampPrestigeRank, serverId, campId);
    //            string newKey = MakeKey(SortedSetKeyConst.CampPrestigeRankRestore, serverId, campId, periodId);

    //            if (redis.KeyExists(sortedKey))
    //            {
    //                redis.KeyRename(sortedKey, newKey);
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

    public class OperateRestorePrestigeRank : AbstractRedisOperate
    {
        int serverId;
        int campId;
        int periodId;

        Dictionary<int, RankBaseModel> uidRankInfoDic = null;

        public OperateRestorePrestigeRank(int mainId, int camp, int period, Dictionary<int, RankBaseModel> uidRankInfoDic)
        {
            serverId = mainId;
            campId = camp;
            periodId = period;
            this.uidRankInfoDic = uidRankInfoDic;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string hashsetKey = MakeKey(HashKeyConst.RankCampPrestigeRestore, serverId, campId, periodId);//HashKeyConst.GetTimeKey(serverId, campId, rankType);

                var tasks = new List<Task>();
                var batch = redis.CreateBatch();

                foreach (var kv in uidRankInfoDic)
                {
                    tasks.Add(batch.HashSetAsync(hashsetKey, kv.Value.Uid, kv.Value.Rank));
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

    public class OperateGetLastCampRank : AbstractRedisOperate
    {
        int serverId;
        int campId;
        int periodId;
        int pcUid;

        public int Rank;

        public OperateGetLastCampRank(int mainId, int camp, int period, int uid)
        {
            serverId = mainId;
            campId = camp;
            periodId = period;
            pcUid = uid;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string hashKey = MakeKey(HashKeyConst.RankCampPrestigeRestore, serverId, campId, periodId);

                if (redis.KeyExists(hashKey))
                {
                    var temp = redis.HashGet(hashKey, pcUid);
                    if (temp.HasValue)
                    {
                        Rank = (int)temp;
                    }
                    else
                    {
                        Rank = 0;
                    }
                }

                //string oldKey = MakeKey(SortedSetKeyConst.CampPrestigeRankRestore, serverId, campId, periodId);
                //Rank = (int)redis.SortedSetScore(oldKey, pcUid);
                //if (redis.KeyExists(oldKey))
                //{
                //    var temp = redis.SortedSetRank(oldKey, pcUid, Order.Descending);
                //    if (temp.HasValue)
                //    {
                //        Rank = (int)temp + 1;
                //    }
                //    else
                //    {
                //        Rank = 0;
                //    }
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

    public class OperateSetCampPeriod : AbstractRedisOperate
    {
        int serverId;
        int campId;
        int periodId;

        public OperateSetCampPeriod(int mainId, int camp, int period)
        {
            serverId = mainId;
            campId = camp;
            periodId = period;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampPeriod, serverId, campId);
                redis.HashSet(key, "periodId", periodId);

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

    public class OperateSetCampRankPeriodInfo : AbstractRedisOperate
    {
        int serverId;
        int campId;
        int periodId;
        DateTime begin;
        DateTime end;

        public OperateSetCampRankPeriodInfo(int mainId, int camp, int period, DateTime begin, DateTime end)
        {
            serverId = mainId;
            campId = camp;
            periodId = period;
            this.begin = begin;
            this.end = end;

        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampPeriod, serverId, campId);

                HashEntry[] hashFields = new HashEntry[]
                {
                        new HashEntry(HashField_Rank.PeriodId,periodId),
                        new HashEntry(HashField_Rank.Begin,begin.ToString()),
                        new HashEntry(HashField_Rank.End,end.ToString())
                };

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

    public class OperateSetCampElectionRankPeriodInfo : AbstractRedisOperate
    {
        int serverId;
        int campId;
        int periodId;
        DateTime begin;
        DateTime end;

        public OperateSetCampElectionRankPeriodInfo(int mainId, int camp, int period, DateTime begin, DateTime end)
        {
            serverId = mainId;
            campId = camp;
            periodId = period;
            this.begin = begin;
            this.end = end;

        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampElectionPeriod, serverId, campId);

                HashEntry[] hashFields = new HashEntry[]
                {
                        new HashEntry(HashField_Rank.PeriodId,periodId),
                        new HashEntry(HashField_Rank.Begin,begin.ToString()),
                        new HashEntry(HashField_Rank.End,end.ToString())
                };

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

    public class OperateGetCampRankPeriodInfo : AbstractRedisOperate
    {
        int serverId;
        int campId;
        public RankInfo info = null;

        public OperateGetCampRankPeriodInfo(int mainId, int camp)
        {
            serverId = mainId;
            campId = camp;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampPeriod, serverId, campId);
                if (redis.KeyExists(key))
                {
                    RedisValue[] value = redis.HashGet(key, new RedisValue[] { HashField_Rank.PeriodId, HashField_Rank.Begin, HashField_Rank.End });
                    info = new RankInfo();
                    info.SetInfo(value);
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

    public class OperateGetCampElectionRankPeriodInfo : AbstractRedisOperate
    {
        int serverId;
        int campId;
        public RankInfo info = null;

        public OperateGetCampElectionRankPeriodInfo(int mainId, int camp)
        {
            serverId = mainId;
            campId = camp;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampElectionPeriod, serverId, campId);
                if (redis.KeyExists(key))
                {
                    RedisValue[] value = redis.HashGet(key, new RedisValue[] { HashField_Rank.PeriodId, HashField_Rank.Begin, HashField_Rank.End });
                    info = new RankInfo();
                    info.SetInfo(value);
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

    public class OperateGetCampPeriod : AbstractRedisOperate
    {
        int serverId;
        int campId;
        public int PeriodId;

        public OperateGetCampPeriod(int mainId, int camp)
        {
            serverId = mainId;
            campId = camp;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampPeriod, serverId, campId);
                PeriodId = (int)redis.HashGet(key, "periodId");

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

    public class OperateClearElectionRank : AbstractRedisOperate
    {
        int serverId;
        int campId;

        public OperateClearElectionRank(int mainId, int camp)
        {
            serverId = mainId;
            campId = camp;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string sortedKey = MakeKey(SortedSetKeyConst.CampElectionRank, serverId, campId);

                //redis.SortedSetRemoveRangeByRank(sortedKey, 0, -1);
                if (redis.KeyExists(sortedKey))
                {
                    redis.KeyDelete(sortedKey);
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

    public class OperateGetPrestige : AbstractRedisOperate
    {
        public int Prestige;
        //public int HisPrestige;
        public int PcUid;
        public int MainId;
        public int Camp;

        public OperateGetPrestige(int serverId, int camp, int pcUid)
        {
            PcUid = pcUid;
            Camp = camp;
            MainId = serverId;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.RankCampPrestige, MainId, Camp);
                var value = redis.HashGet(key, PcUid);
                //string key = MakeKey(HashKeyConst.PlayerInfo, PcUid.ToString());
                //RedisValue hisvalue = redis.HashGet(key, HashField_Character.HISTORYPRESTIGE);
                //string sortedKey = MakeKey(SortedSetKeyConst.CampPrestigeRank, MainId, Camp);

                //double? value = redis.SortedSetScore(sortedKey, PcUid);

                //HisPrestige = (int)hisvalue;
                if (value.HasValue)
                {
                    Prestige = (int)value;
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

    public class OperateGetCampRank4Character : AbstractRedisOperate
    {
        public int Rank;
        public int PcUid;
        public int MainId;
        public int Camp;

        //public int LastPeriodElectionRank;

        public OperateGetCampRank4Character(int serverId, int camp, int pcUid)
        {
            PcUid = pcUid;
            MainId = serverId;
            Camp = camp;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string sortedKey = MakeKey(SortedSetKeyConst.CampPrestigeRank, MainId, Camp);

                //RedisValue value = redis.SortedSetRank(sortedKey, PcUid, Order.Descending);
                //Rank = (int)value;

                var temp = redis.SortedSetRank(sortedKey, PcUid, Order.Descending);
                if (temp.HasValue)
                {
                    Rank = (int)temp + 1;
                }
                else
                {
                    Rank = 0;
                }

                //string key = MakeKey(SortedSetKeyConst.CampElectionRank, MainId, Camp);
                //LastPeriodElectionRank = (int)(redis.SortedSetRank(key,PcUid,Order.Descending).GetValueOrDefault());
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

    public class OperateGetCampRankAndPeriod4Pc : AbstractRedisOperate
    {
        public int Rank;
        public int PcUid;
        public int MainId;
        public int Camp;

        public int CurPeriod;

        public int LastPeriodElectionRank;

        public OperateGetCampRankAndPeriod4Pc(int serverId, int camp, int pcUid)
        {
            PcUid = pcUid;
            MainId = serverId;
            Camp = camp;
        }
        public override bool Execute()
        {
            try
            {
                //todo 
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //string key = MakeKey(HashKeyConst.CharacterInfo, PcUid.ToString());
                string sortedKey = MakeKey(SortedSetKeyConst.CampPrestigeRank, MainId, Camp);
                //RedisValue value = redis.SortedSetRank(sortedKey, PcUid, Order.Descending);
                //Rank = (int)value;

                var temp = redis.SortedSetRank(sortedKey, PcUid, Order.Descending);
                if (temp.HasValue)
                {
                    Rank = (int)temp + 1;
                }
                else
                {
                    Rank = 0;
                }


                string periodKey = MakeKey(HashKeyConst.CampPeriod, MainId, Camp);
                CurPeriod = (int)redis.HashGet(periodKey, "periodId");

                string key = MakeKey(SortedSetKeyConst.CampElectionRank, MainId, Camp);
                //LastPeriodElectionRank = (int)(redis.SortedSetRank(key, PcUid, Order.Descending).GetValueOrDefault());

                var temp2 = redis.SortedSetRank(key, PcUid, Order.Descending);
                if (temp2.HasValue)
                {
                    LastPeriodElectionRank = (int)temp2 + 1;
                }
                else
                {
                    LastPeriodElectionRank = 0;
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

    public class OperateGetLastCampRankAndPeriod4Pc : AbstractRedisOperate
    {
        public int Rank;
        public int PcUid;
        public int MainId;
        public int Camp;

        public int CurPeriod;

        public OperateGetLastCampRankAndPeriod4Pc(int serverId, int camp, int pcUid)
        {
            PcUid = pcUid;
            MainId = serverId;
            Camp = camp;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //string key = MakeKey(HashKeyConst.CharacterInfo, PcUid.ToString());


                string periodKey = MakeKey(HashKeyConst.CampPeriod, MainId, Camp);
                CurPeriod = (int)redis.HashGet(periodKey, "periodId");
                if (CurPeriod > 1)
                {
                    //string sortedKey = MakeKey(SortedSetKeyConst.CampPrestigeRankRestore, MainId, Camp, CurPeriod - 1);
                    //var temp2 = redis.SortedSetRank(sortedKey, PcUid, Order.Descending);
                    //if (temp2.HasValue)
                    //{
                    //    Rank = (int)temp2 + 1;
                    //}
                    //else
                    //{
                    //    Rank = 0;
                    //}
                    string hashKey = MakeKey(HashKeyConst.RankCampPrestigeRestore, MainId, Camp, CurPeriod - 1);
                    var temp2 = redis.HashGet(hashKey, PcUid);
                    if (temp2.HasValue)
                    {
                        Rank = (int)temp2;
                    }
                    else
                    {
                        Rank = 0;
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

    public class OperateGetLastCampRewardPeriod : AbstractRedisOperate
    {
        public int PcUid;
        public int LastCampRewardPeriod;

        public OperateGetLastCampRewardPeriod(int pcUid)
        {
            PcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, PcUid.ToString());
                LastCampRewardPeriod = (int)redis.HashGet(key, HashField_Character.LASTCAMPREWARDPERIOD);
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

    public class OperateSetLastCampRewardPeriod : AbstractRedisOperate
    {

        public int PcUid;
        public int LastPeriod;


        public OperateSetLastCampRewardPeriod(int lastPeriod, int pcUid)
        {
            PcUid = pcUid;
            LastPeriod = lastPeriod;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, PcUid.ToString());
                redis.HashSet(key, HashField_Character.LASTCAMPREWARDPERIOD, LastPeriod);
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

    public class OperateGetElectionScore : AbstractRedisOperate
    {
        public int Score;
        public int PcUid;
        public int MainId;
        public int Camp;

        public OperateGetElectionScore(int serverId, int camp, int pcUid)
        {
            PcUid = pcUid;
            MainId = serverId;
            Camp = camp;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //string sortedKey = MakeKey(SortedSetKeyConst.CampElectionRank, MainId, Camp);

                string scorekey = HashKeyConst.GetScoreKey(MainId, Camp, RankType.CampElection);

                var value = redis.HashGet(scorekey, PcUid);

                //double? value = redis.SortedSetScore(sortedKey, PcUid);
                if (value.HasValue)
                {
                    Score = (int)value;
                }
                else
                {
                    Score = 0;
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

    public class OperateSetWorshipInfo : AbstractRedisOperate
    {
        public int MainId;
        public int Camp;
        public List<WorshipRedisInfo> Infos = null;
        public OperateSetWorshipInfo(int mainId, int campId, List<WorshipRedisInfo> infos)
        {
            MainId = mainId;
            Camp = campId;
            Infos = infos;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //如果内容不全先要清理之前的内容，防止zone加载错误的信息
                if (Infos.Count < 3)
                {
                    for (int i = 1; i <= 3; i++)
                    {
                        string key = MakeKey(HashKeyConst.CampElectionRankInfo, MainId, Camp, i);
                        if (redis.KeyExists(key))
                        {
                            redis.KeyDelete(key);
                        }
                    }
                }
                foreach (var item in Infos)
                {
                    string key = MakeKey(HashKeyConst.CampElectionRankInfo, MainId, Camp, item.Rank);

                    HashEntry[] hashFields = new HashEntry[]
                    {
                        new HashEntry(HashField_Character.UID,item.Uid),
                        new HashEntry(HashField_Camp.WorshipRank,item.Rank),
                        new HashEntry(HashField_Camp.WorshipName,item.Name),
                        new HashEntry(HashField_Camp.WorshipModel,item.ModelId),
                        new HashEntry(HashField_Camp.WorshipHero,item.HeroId),
                        new HashEntry(HashField_Camp.WorshipIcon,item.Icon),
                        new HashEntry(HashField_Camp.WorshipLevel,item.Level),
                        new HashEntry(HashField_Camp.WorshipBattlePower,item.BattlePower),
                        new HashEntry(HashField_Camp.WorshipGodType,item.GodType),
                    };

                    redis.HashSet(key, hashFields);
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

    public class OperateGetWorshipInfo : AbstractRedisOperate
    {
        public int MainId;
        public int Camp;
        public List<WorshipRedisInfo> Infos = new List<WorshipRedisInfo>();

        public OperateGetWorshipInfo(int mainId, int campId)
        {
            MainId = mainId;
            Camp = campId;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                for (int i = 1; i <= 3; i++)
                {
                    string key = MakeKey(HashKeyConst.CampElectionRankInfo, MainId, Camp, i);

                    if (redis.KeyExists(key))
                    {

                        RedisValue[] values = redis.HashGet(key, new RedisValue[]
                        {
                            HashField_Character.UID,
                            HashField_Camp.WorshipRank,
                            HashField_Camp.WorshipName,
                            HashField_Camp.WorshipModel,
                            HashField_Camp.WorshipHero,
                            HashField_Camp.WorshipIcon,
                            HashField_Camp.WorshipLevel,
                            HashField_Camp.WorshipBattlePower,
                            HashField_Camp.WorshipGodType
                        });

                        WorshipRedisInfo info = new WorshipRedisInfo();
                        info.Uid = (int)values[0];
                        info.Rank = (int)values[1];
                        info.Name = values[2];
                        info.ModelId = (int)values[3];
                        info.HeroId = (int)values[4];
                        info.Icon = (int)values[5];
                        info.Level = (int)values[6];
                        info.BattlePower = (int)values[7];
                        info.GodType = (int)values[8];
                        Infos.Add(info);
                    }
                    else
                    {
                        break;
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

    public class OperateGetCharWorshipRecord : AbstractRedisOperate
    {
        public DateTime LastUpdate;
        public bool rank1;
        public bool rank2;
        public bool rank3;
        public bool got;
        public int Uid { get; private set; }

        public OperateGetCharWorshipRecord(int uid)
        {
            Uid = uid;
        }

        public bool DoExccute()
        {
            this.Init();
            this.Execute();
            return true;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, Uid);


                //todo
                if (redis.HashExists(key, HashField_Character.LASTUPDATEWORSHIP))
                {
                    RedisValue[] values = redis.HashGet(key, new RedisValue[]
                        {
                            HashField_Character.LASTUPDATEWORSHIP,
                            HashField_Character.WORSHIPED1ST,
                            HashField_Character.WORSHIPED2ND,
                            HashField_Character.WORSHIPED3RD
                        });

                    LastUpdate = Timestamp.TimeStampToDateTime((int)values[0]);
                    rank1 = (bool)values[1];
                    rank2 = (bool)values[2];
                    rank3 = (bool)values[3];
                    got = true;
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

    public class OperateSetCharWorshipRecord : AbstractRedisOperate
    {
        public int Uid { get; private set; }
        public int Rank { get; private set; }
        public OperateSetCharWorshipRecord(int uid, int rank)
        {
            Uid = uid;
            Rank = rank;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, Uid);
                HashEntry entry = new HashEntry();
                switch (Rank)
                {
                    case 1:
                        entry = new HashEntry(HashField_Character.WORSHIPED1ST, true);
                        break;
                    case 2:
                        entry = new HashEntry(HashField_Character.WORSHIPED2ND, true);
                        break;
                    case 3:
                        entry = new HashEntry(HashField_Character.WORSHIPED3RD, true);
                        break;
                    default:
                        return false;
                }

                redis.HashSet(key, new HashEntry[] { entry });
                //Timestamp.GetUnixTimeStampSeconds(logoutTime)
                //TimeStampToDateTime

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

    public class OperateUpdateCharWorshipRecord : AbstractRedisOperate
    {
        public int Uid { get; private set; }
        public OperateUpdateCharWorshipRecord(int uid)
        {
            Uid = uid;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, Uid);

                redis.HashSet(key, new HashEntry[]
                {
                    new HashEntry(HashField_Character.LASTUPDATEWORSHIP,Timestamp.GetUnixTimeStampSeconds(DateTime.Now)),
                    new HashEntry(HashField_Character.WORSHIPED1ST,false),
                    new HashEntry(HashField_Character.WORSHIPED2ND,false),
                    new HashEntry(HashField_Character.WORSHIPED3RD,false)
                });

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



    public class OperateLoadCampBattleInfo : AbstractRedisOperate
    {
        public OperateLoadCampBattleInfo()
        {
        }

        public bool Info { get; set; }

        public override bool Execute()
        {
            try
            {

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
