using CommonUtility;
using EnumerateUtility;
using Logger;
using RedisUtility.Operate;
using ServerModels;
using ServerShared;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{

    /// <summary>
    ///排名基础信息
    /// </summary>
    public class CampRankPlayerBaseInfo
    {
        public int Uid = 0;
        public int MainId = 0;
        public string Name = string.Empty;

        public int Icon = 0;
        public int IconFrame = 0;
        public int Level = 0;
        public int HeroId = 0;
        public int GodType = 0;


        public static RedisValue[] PlayerInfoHashFields = new RedisValue[]
         {
            HashField_Character.UID,
            HashField_Character.MainId,
            HashField_Character.NAME,

            HashField_Character.ICON,
            HashField_Character.ICONFRAME,

            HashField_Character.LEVEL,

            HashField_Character.HEROID,
            HashField_Character.GODTYPE,
         };


        public bool SetInfo(RedisValue[] info)
        {
            this.Uid = (int)info[0];
            this.MainId = (int)info[1];
            this.Name = info[2];

            this.Icon = (int)info[3];
            this.IconFrame = (int)info[4];

            this.Level = (int)info[5];

            this.HeroId = (int)info[6];
            this.GodType = (int)info[7];

            return true;
        }
    }

    //排名规则
    //public class CampRankItem
    //{
    //    public int Uid;
    //    public int Score;
    //    public DateTime Time;
    //}


    public class OperateGetCampRankList : AbstractRedisOperate
    {
        public Dictionary<int, RankBaseModel> uidRank = new Dictionary<int, RankBaseModel>();

        int serverId;
        int campId;
        //int start; //eg:0,10-1
        //int stop;
        RankType rankType;
        string scorekey;
        string timekey;

        public OperateGetCampRankList(int serverId, int campId, RankType rankType, int start = 0, int stop = -1)
        {
            this.serverId = serverId;
            this.campId = campId;
            //this.start = start;
            //this.stop = stop;
            this.rankType = rankType;
            scorekey = HashKeyConst.GetScoreKey(serverId, campId, rankType);
            timekey = HashKeyConst.GetTimeKey(serverId, campId, rankType);
        }

        public override bool Execute()
        {
            try
            {
                if (string.IsNullOrEmpty(scorekey) || string.IsNullOrEmpty(timekey))
                {
                    ErrorText = ErrorLogText(new Exception(string.Format("OperateGetCampRankList not find rank type {0}", rankType)));
                    return false;
                }

                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                HashEntry[] scoreEntrys = redis.HashGetAll(scorekey);
                HashEntry[] timeEntrys = redis.HashGetAll(timekey);

                foreach (var item in scoreEntrys)
                {
                    RankBaseModel rankItem = new RankBaseModel();
                    rankItem.Uid = int.Parse(item.Name);
                    rankItem.Score = int.Parse(item.Value);
                    uidRank.Add(rankItem.Uid, rankItem);
                }

                foreach (var item in timeEntrys)
                {
                    RankBaseModel rankItem;
                    if (uidRank.TryGetValue(int.Parse(item.Name), out rankItem))
                    {
                        rankItem.Time = DateTime.Parse(item.Value);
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

    public class OperateGetCampRankPlayerBaseInfo : AbstractRedisOperate
    {
        public CampRankPlayerBaseInfo player = new CampRankPlayerBaseInfo();

        string key;
        public OperateGetCampRankPlayerBaseInfo(int uid)
        {
            player.Uid = uid;
            key = MakeKey(HashKeyConst.PlayerInfo, uid);
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                RedisValue[] values = redis.HashGet(key, CampRankPlayerBaseInfo.PlayerInfoHashFields);
                if (values.Length > 0 && values[0].IsNullOrEmpty)
                {
                    Log.Error($"redis lost data! player {player.Uid}");
                }

                player.SetInfo(values);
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


    public class OperateGetCampRankPlayerBaseInfoDic : AbstractRedisOperate
    {
        public Dictionary<int, CampRankPlayerBaseInfo> PlayerDic;
        List<int> uidList;
        string key;
        public OperateGetCampRankPlayerBaseInfoDic(List<int> uidList)
        {
            this.uidList = uidList;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                var batch = redis.CreateBatch();

                List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                if (uidList != null && uidList.Count > 0)
                {
                    foreach (var item in uidList)
                    {
                        string key = MakeKey(HashKeyConst.PlayerInfo, item);
                        Task<RedisValue[]> task = batch.HashGetAsync(key, CampRankPlayerBaseInfo.PlayerInfoHashFields);
                        tasks.Add(task);
                    }

                    batch.Execute();
                    var taskAll = Task.WhenAll(tasks);
                    taskAll.Wait();
                    RedisValue[][] infos = taskAll.Result;

                    PlayerDic = new Dictionary<int, CampRankPlayerBaseInfo>();

                    //为了前端显示
                    foreach (var item in uidList)
                    {
                        PlayerDic[item] = new CampRankPlayerBaseInfo() { Uid = item };
                    }
                    for (int i = 0; i < infos.Length; i++)
                    {
                        CampRankPlayerBaseInfo character = new CampRankPlayerBaseInfo();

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
                                PlayerDic[character.Uid] = character;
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


    public class OperateClearCampRank : AbstractRedisOperate
    {
        int serverId;
        int campId;
        string timeKey;
        string scoreKey;

        public OperateClearCampRank(int mainId, int camp, RankType rankType)
        {
            serverId = mainId;
            campId = camp;

            switch (rankType)
            {
                //case RankType.None:
                //    break;
                //case RankType.Camp:
                //    break;
                //case RankType.Election:
                //    break;
                //case RankType.SecretAreaStrongAttacker:
                //    break;
                //case RankType.SecretAreaAgileAttacker:
                //    break;
                //case RankType.SecretAreaController:
                //    break;
                //case RankType.SecretAreaSupport:
                //    break;
                case RankType.CampBattleScore:
                    scoreKey = MakeKey(HashKeyConst.RankCampScore, serverId, campId);
                    timeKey = MakeKey(HashKeyConst.RankCampScoreTime, serverId, campId);
                    break;
                case RankType.CampBattleCollection:
                    scoreKey = MakeKey(HashKeyConst.RankCampCollection, serverId, campId);
                    timeKey = MakeKey(HashKeyConst.RankCampCollectionTime, serverId, campId);
                    break;
                //case RankType.CampBattleFight:
                //    scoreKey = MakeKey(HashKeyConst.RankCampFight, serverId, campId);
                //    timeKey = MakeKey(HashKeyConst.RankCampFightTime, serverId, campId);
                //    break;
                case RankType.CampBuild:
                    scoreKey = MakeKey(HashKeyConst.RankCampBuild, serverId, campId);
                    timeKey = MakeKey(HashKeyConst.RankCampBuildTime, serverId, campId);
                    break;
                case RankType.CampPrestige:
                    scoreKey = MakeKey(HashKeyConst.RankCampPrestige, serverId, campId);
                    timeKey = MakeKey(HashKeyConst.RankCampPrestigeTime, serverId, campId);
                    break;
                case RankType.CampElection:
                    scoreKey = MakeKey(HashKeyConst.RankCampElection, serverId, campId);
                    timeKey = MakeKey(HashKeyConst.RankCampElectionTime, serverId, campId);
                    break;
                case RankType.CampLeader:
                    break;
                default:
                    break;
            }

        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                if (redis.KeyExists(scoreKey))
                {
                    redis.KeyDelete(scoreKey);
                }


                if (redis.KeyExists(timeKey))
                {
                    redis.KeyDelete(timeKey);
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

    public class OperateDelCampScore : AbstractRedisOperate
    {
        string scorekey;
        string timekey;
        int uid;
        RankType rankType;

        public OperateDelCampScore(int serverId, int campId, RankType rankType, int uid)
        {
            this.uid = uid;
            this.rankType = rankType;

            scorekey = HashKeyConst.GetScoreKey(serverId, campId, rankType);
            timekey = HashKeyConst.GetTimeKey(serverId, campId, rankType);

        }

        public override bool Execute()
        {
            try
            {
                if (string.IsNullOrEmpty(scorekey) || string.IsNullOrEmpty(timekey))
                {
                    ErrorText = ErrorLogText(new Exception(string.Format("OperateIncrementCampRankScore not find rank type {0}", rankType)));
                    return false;
                }

                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.HashDeleteAsync(scorekey, uid);
                redis.HashDeleteAsync(timekey, uid);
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


    public class OperateIncrementCampScore : AbstractRedisOperate
    {
        DateTime nowTime;
        int incrementValue;
        string scorekey;
        string timekey;
        int uid;
        RankType rankType;

        public OperateIncrementCampScore(int serverId, int campId, RankType rankType, int uid, int incrementValue, DateTime nowTime)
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
                if (string.IsNullOrEmpty(scorekey) || string.IsNullOrEmpty(timekey))
                {
                    ErrorText = ErrorLogText(new Exception(string.Format("OperateIncrementCampRankScore not find rank type {0}", rankType)));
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


    public class OperateGetCampScore : AbstractRedisOperate
    {
        string scorekey;
        int uid;
        RankType rankType;
        public int Score;

        public OperateGetCampScore(int serverId, int campId, RankType rankType, int uid)
        {
            this.uid = uid;
            this.rankType = rankType;

            scorekey = HashKeyConst.GetScoreKey(serverId, campId, rankType);

        }

        public override bool Execute()
        {
            try
            {
                if (string.IsNullOrEmpty(scorekey))
                {
                    ErrorText = ErrorLogText(new Exception(string.Format("OperateGetCampScore not find rank type {0}", rankType)));
                    return false;
                }

                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                Score = (int)redis.HashGet(scorekey, uid);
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

