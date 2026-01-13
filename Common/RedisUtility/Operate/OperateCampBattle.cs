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

    public class OperateGetCampFortInfo : AbstractRedisOperate
    {
        int serverId;
        int phaseNum;
        public HashEntry[] FortArr;
        public OperateGetCampFortInfo(int mainId, int phase)
        {
            serverId = mainId;
            phaseNum = 1;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampBattleFortInfo, serverId, phaseNum);
                FortArr = redis.HashGetAll(key);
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

    public class OperateRecordCampFortInfo: AbstractRedisOperate
    {
        int serverId;
        int phaseNum;
        Dictionary<int, string> fortsStrDic;
        public OperateRecordCampFortInfo(int mainId, int phase,Dictionary<int,string> fortsStrDic)
        {
            serverId = mainId;
            phaseNum = 1;
            this.fortsStrDic = fortsStrDic;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampBattleFortInfo, serverId, phaseNum);

                int lengh = fortsStrDic.Count;
                HashEntry[] hashFields = new HashEntry[lengh];
                int i = 0;
                foreach (var item in fortsStrDic)
                {
                    HashEntry hashEntry = new HashEntry(item.Key,item.Value);
                    hashFields[i] = hashEntry;
                    i++;
                }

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

    public class OperateClearCampBattleInfo : AbstractRedisOperate
    {
        int serverId;
        int phaseNum;
        public OperateClearCampBattleInfo(int mainId, int phase)
        {
            serverId = mainId;
            phaseNum = 1;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key2 = MakeKey(HashKeyConst.CampBattleDungeonInfo, serverId, phaseNum);

                redis.KeyDeleteAsync(key2);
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

    public class OperateGetCampDungeonInfo : AbstractRedisOperate
    {
        int serverId;
        int phaseNum;
        public HashEntry[] DungeonArr;
        public OperateGetCampDungeonInfo(int mainId, int phase)
        {
            serverId = mainId;
            phaseNum = 1;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampBattleDungeonInfo, serverId, phaseNum);
                DungeonArr = redis.HashGetAll(key);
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

    public class OperateRecordCampDungeonInfo : AbstractRedisOperate
    {
        int serverId;
        int phaseNum;
        Dictionary<int, string> dungeonsStrDic;
        public OperateRecordCampDungeonInfo(int mainId, int phase, Dictionary<int, string> dungeonsStrDic)
        {
            serverId = mainId;
            phaseNum = 1;
            this.dungeonsStrDic = dungeonsStrDic;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampBattleDungeonInfo, serverId, phaseNum);
                int lengh = dungeonsStrDic.Count;
                HashEntry[] hashFields = new HashEntry[lengh];
                int i = 0;
                foreach (var item in dungeonsStrDic)
                {
                    HashEntry hashEntry = new HashEntry(item.Key, item.Value);
                    hashFields[i] = hashEntry;
                    i++;
                }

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


    public class OperateRecordHistoricalMaxCampScore : AbstractRedisOperate
    {
        int uid;
        int score;
        int serverId;

        public OperateRecordHistoricalMaxCampScore(int serverId,int uid, int score)
        {
            this.uid = uid;
            this.score = score;
            this.serverId = serverId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampBattleHistoricalMaxCampScore, serverId);
                redis.HashSet(key,uid,score);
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


    public class OperateGetHistoricalMaxCampScore : AbstractRedisOperate
    {
        int uid;
        public int MaxScore;

        public OperateGetHistoricalMaxCampScore(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampBattleHistoricalMaxCampScore, uid);
                MaxScore = (int)redis.HashGet(key, uid);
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

    public class OperateGetAllHistoricalMaxCampScore : AbstractRedisOperate
    {
        int serverId;
        public Dictionary<int, int> uidScoreDic;

        public OperateGetAllHistoricalMaxCampScore(int serverId)
        {
            this.serverId = serverId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CampBattleHistoricalMaxCampScore, serverId);
                HashEntry[] uidScore = redis.HashGetAll(key);
                uidScoreDic = new Dictionary<int, int>();
                foreach (var item in uidScore)
                {
                    if (item.Name.HasValue)
                    {
                        uidScoreDic.Add((int)item.Name, (int)item.Value);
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

