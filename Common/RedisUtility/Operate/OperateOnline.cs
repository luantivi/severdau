using CommonUtility;
using DataProperty;
using ServerShared;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateSetOnlineState : AbstractRedisOperate
    {
        int pcUid;
        int level;
        bool isOnline;
        DateTime logoutTime;
        int MainId;
        string registerId;

        public OperateSetOnlineState(int pcUid, int level,bool isOnline, DateTime logoutTime, int mainId, string registerId)
        {
            this.pcUid = pcUid;
            this.level = level;
            this.isOnline = isOnline;
            this.logoutTime = logoutTime;
            this.MainId = mainId;
            if (registerId != null)
            {
                this.registerId = registerId;
            }
            else
            {
                this.registerId = string.Empty;
            }
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid);
                HashEntry onlineState = new HashEntry(HashField_Character.ISONLINE, isOnline);
                HashEntry lastLogoutTime = new HashEntry(HashField_Character.LASTLOGOUTTIME, Timestamp.GetUnixTimeStampSeconds(logoutTime));
                HashEntry mainId = new HashEntry(HashField_Character.MainId, MainId);

                HashEntry registerId = new HashEntry(HashField_Character.REGISTERID, this.registerId);

                HashEntry[] hashEntrys = new HashEntry[]
                {
                    onlineState,
                    lastLogoutTime,
                    mainId,
                    registerId
                };
                redis.HashSet(key, hashEntrys, CommandFlags.FireAndForget);

                //redis.SortedSetAdd(SortedSetKeyConst.PlayerOnlineSort, pcUid, Timestamp.GetUnixTimeStamp(logoutTime));
                //redis.SortedSetRemoveRangeByRank(SortedSetKeyConst.PlayerOnlineSort, CONST.RECENT_ONLINE_MAX_COUNT, -1,CommandFlags.FireAndForget);//只存前RECENT_ONLINE_MAX_COUNT人;
                string  sortedSetkey = MakeKey(SortedSetKeyConst.OnlineLevelSort, MainId);
                if (isOnline) //维护在线记录set，上线时候加进去。离线时候去除
                {
                    redis.SortedSetAdd(sortedSetkey, pcUid, level,CommandFlags.FireAndForget);
                }
                else
                {
                    redis.SortedSetRemove(sortedSetkey, pcUid, CommandFlags.FireAndForget);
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

    public class OperateClearOnlineState : AbstractRedisOperate
    {
        int MainId;
        public OperateClearOnlineState(int mainId)
        {
            this.MainId = mainId;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string  sortedSetkey = MakeKey(SortedSetKeyConst.OnlineLevelSort, MainId);

                RedisValue[] rvIds = redis.SortedSetRangeByRank(sortedSetkey);
                var batch = redis.CreateBatch();

                foreach (var item in rvIds)
                {
                    if (item.IsNullOrEmpty)
                    {
                    }
                    else
                    {
                        int id = (int)item;
                        string key = MakeKey(HashKeyConst.PlayerInfo, id);
                        batch.HashSetAsync(key, HashField_Character.ISONLINE,false,When.Always, CommandFlags.FireAndForget);
                        batch.SortedSetRemoveAsync(sortedSetkey, id,CommandFlags.FireAndForget);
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

    public class OperateGetOnlineState : AbstractRedisOperate
    {
        int pcUid;
        public bool IsOnline = true;
        public int LogoutTime = 0;
        public int MainId = 0;

        RedisValue[] hashFields = new RedisValue[]
        {
            HashField_Character.ISONLINE,
            HashField_Character.LASTLOGOUTTIME,
            HashField_Character.MainId
        };

        public OperateGetOnlineState(int pcUid)
        {
            this.pcUid = pcUid;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());
                RedisValue[] values = redis.HashGet(key, hashFields);
                if (values[0].IsNullOrEmpty)
                {
                    m_result = -1;
                    return false;
                }
                else
                {
                    IsOnline = (bool)values[0];
                }
                if (values[1].IsNullOrEmpty)
                {
                    m_result = -1;
                    return false;
                }
                else
                {
                    LogoutTime = (int)values[1];
                }
                if (values[2].IsNullOrEmpty)
                {
                    m_result = -1;
                    return false;
                }
                else
                {
                    MainId = (int)values[2];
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


    public class OperateGetPlayersOnlineState : AbstractRedisOperate
    {
        public class PlayerOnlineInfo
        {
            public int Uid = 0;
            public bool IsOnline = true;
            public int LogoutTime = 0;
            public int MainId = 0;
        }

        List<int> pcUids;
        public List<PlayerOnlineInfo> PlayerOnlineList = new List<PlayerOnlineInfo>();

        RedisValue[] hashFields = new RedisValue[]
        {
            HashField_Character.ISONLINE,
            HashField_Character.LASTLOGOUTTIME,
            HashField_Character.MainId
        };

        public OperateGetPlayersOnlineState(List<int> pcUids)
        {
            this.pcUids = pcUids;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var batch = redis.CreateBatch();

                List<Task<HashEntry[]>> tasks = new List<Task<HashEntry[]>>();
                foreach (var pcUid in pcUids)
                {
                    string key = MakeKey(SortedSetKeyConst.OnlineLevelSort, pcUid.ToString());
                    Task<HashEntry[]> task = batch.HashGetAllAsync(key);
                    tasks.Add(task);
                }

                batch.Execute();
                var taskAll = Task.WhenAll(tasks);
                taskAll.Wait();

                HashEntry[][] infos = taskAll.Result;

                for (int i = 0; i < pcUids.Count; i++)
                {
                    if (infos[i].Length < 0)
                    {
                        continue;
                    }
                    PlayerOnlineInfo player = new PlayerOnlineInfo();
                    player.Uid = pcUids[i];
                    if (infos[i][0].Name.IsNullOrEmpty)
                    {
                        //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的）
                        continue;
                    }
                    else
                    {
                        player.IsOnline = (bool)infos[i][0].Value;
                    }
                    if (infos[i][1].Name.IsNullOrEmpty)
                    {
                        continue;
                    }
                    else
                    {
                        player.LogoutTime = (int)infos[i][1].Value;
                    }
                    if (infos[i][2].Name.IsNullOrEmpty)
                    {
                        continue;
                    }
                    else
                    {
                        player.MainId = (int)infos[i][2].Value;
                    }
                    PlayerOnlineList.Add(player);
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
