using CommonUtility;
using EnumerateUtility;
using RedisUtility.Operate;
using ServerModels;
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
    public class CampBuildPlayerInfo
    {
        public int Uid = 0;
        public int MainId = 0;
        public string Name = string.Empty;
        public int Sex = 0;

        public int Icon = 0;
        public bool ShowDIYIcon = false;
        public int IconFrame = 0;
        public int Level = 0;
        public int BuildValue = 0;
        public int HeroId = 0;
        public int BattlePower = 0;

        public int FightTime = 0;
        public int CollectionTime = 0;

        public int TitleLevel = 0;
        public int GodType = 0;

        public static RedisValue[] PlayerInfoHashFields = new RedisValue[]
         {
            HashField_Character.UID,
            HashField_Character.MainId,
            HashField_Character.NAME,
            HashField_Character.SEX,

            HashField_Character.ICON,
            HashField_Character.SHOWDIYICON,
            HashField_Character.ICONFRAME,

            HashField_Character.LEVEL,

            HashField_Character.CAMPIDBUILDVALUE,
            HashField_Character.HEROID,
            HashField_Character.BATTLEPOWER,

            HashField_Character.FIGHTTIME,
            HashField_Character.COLLECTIONTIME,
            //HashField_Character.TITLE,
            HashField_Character.GODTYPE,
         };


        public bool SetInfo(RedisValue[] info)
        {
            this.Uid = (int)info[0];
            this.MainId = (int)info[1];
            this.Name = info[2];
            this.Sex = (int)info[3];

            this.Icon = (int)info[4];
            this.ShowDIYIcon = (bool)info[5];
            this.IconFrame = (int)info[6];

            this.Level = (int)info[7];

            this.BuildValue = (int)info[8];
            this.HeroId = (int)info[9];
            this.BattlePower = (int)info[10];

            this.FightTime = (int)info[11];
            this.CollectionTime = (int)info[12];
            this.GodType = (int)info[13];
            //this.TitleLevel = (int)info[9];
            return true;
        }
    }


    /// <summary>
    /// 阵营建设度信息
    /// </summary>
    public class CampBuildInfo
    {
        public int phase = 0;
        public DateTime begin;
        public DateTime end;
        public int buildingValue;

        public static RedisValue[] CampRankHashFields = new RedisValue[]
        {
            HashField_CampBuild.PhaseNum,
            HashField_CampBuild.Begin,
            HashField_CampBuild.End,
            HashField_CampBuild.BuildingValue,
        };

        public bool SetInfo(RedisValue[] info)
        {
            phase = (int)info[0];
            begin = DateTime.Parse(info[1]);
            end = DateTime.Parse(info[2]);
            buildingValue = (int)info[3];
            return true;
        }
    }

    public class OperateGetCampBuildPhase : AbstractRedisOperate
    {
        int serverId;
        int campId;
        public CampBuildInfo info = null;

        public OperateGetCampBuildPhase(int mainId, int camp)
        {
            serverId = mainId;
            campId = camp;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampBuildPhaseInfo, serverId, campId);
                if (redis.KeyExists(key))
                {
                    RedisValue[] value = redis.HashGet(key, new RedisValue[] { HashField_CampBuild.PhaseNum, HashField_CampBuild.Begin, HashField_CampBuild.End, HashField_CampBuild.BuildingValue});
                    info = new CampBuildInfo();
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

    public class OperateSetCampBuildPhaseInfo : AbstractRedisOperate
    {
        int serverId;
        int campId;
        int phaseNum;
        DateTime begin;
        DateTime end;
        int buildValue;

        public OperateSetCampBuildPhaseInfo(int mainId, int camp, int phase, DateTime begin, DateTime end,int buildValue = 0)
        {
            serverId = mainId;
            campId = camp;
            phaseNum = phase;
            this.begin = begin;
            this.end = end;
            this.buildValue = buildValue;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampBuildPhaseInfo, serverId, campId);
                
                HashEntry[] hashFields = new HashEntry[]
                {
                        new HashEntry(HashField_CampBuild.PhaseNum,phaseNum),
                        new HashEntry(HashField_CampBuild.Begin,begin.ToString()),
                        new HashEntry(HashField_CampBuild.End,end.ToString()),
                        new HashEntry(HashField_CampBuild.BuildingValue,buildValue),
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


    public class OperateGetCampBuildRankList : AbstractRedisOperate
    {
        public SortedSetEntry[] entrys = null;
        int serverId;
        int campId;
        int start; //eg:0,10-1
        int stop;

        public OperateGetCampBuildRankList(int serverId, int campId, int start, int stop)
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
                string key = MakeKey(SortedSetKeyConst.CampBuildRank, serverId.ToString(), campId.ToString());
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

    public class OperateGetCampBuildRankPlayerList : AbstractRedisOperate
    {
        public Dictionary<int, CampBuildPlayerInfo> Players = new Dictionary<int, CampBuildPlayerInfo>();
        List<int> uids = new List<int>();
        public OperateGetCampBuildRankPlayerList(List<int> uids)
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
                        Task<RedisValue[]> task = batch.HashGetAsync(key, CampBuildPlayerInfo.PlayerInfoHashFields);
                        tasks.Add(task);
                    }

                    batch.Execute();
                    var taskAll = Task.WhenAll(tasks);
                    taskAll.Wait();
                    RedisValue[][] infos = taskAll.Result;

                    Players = new Dictionary<int, CampBuildPlayerInfo>();

                    //为了前端显示
                    foreach (var item in uids)
                    {
                        Players[item] = new CampBuildPlayerInfo() { Uid = item };
                    }
                    for (int i = 0; i < infos.Length; i++)
                    {
                        CampBuildPlayerInfo character = new CampBuildPlayerInfo();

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

    public class OperateClearCampBuildRank : AbstractRedisOperate
    {
        int serverId;
        int campId;
        int curPhase;

        public OperateClearCampBuildRank(int mainId, int camp, int curPhase)
        {
            serverId = mainId;
            campId = camp;
            this.curPhase = curPhase;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string oldKey = MakeKey(SortedSetKeyConst.CampBuildRank, serverId, campId);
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

    public class OperateIncrementCampBuildValue : AbstractRedisOperate
    {
        int serverId;
        int campId;
        int uid;
        int incrementValue;

        public OperateIncrementCampBuildValue(int serverId, int campId, int uid, int incrementValue)
        {
            this.serverId = serverId;
            this.campId = campId;
            this.uid = uid;
            this.incrementValue = incrementValue;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SortedSetKeyConst.CampBuildRank, serverId, campId);
                redis.SortedSetIncrement(key, uid, incrementValue);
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

