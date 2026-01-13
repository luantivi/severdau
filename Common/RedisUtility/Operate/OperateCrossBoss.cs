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
    public class OperateLoadCrossBossSiteInfos : AbstractRedisOperate
    {
        public Dictionary<int, Dictionary<int, CurrentBossSiteInfo>> GroupList = new Dictionary<int, Dictionary<int, CurrentBossSiteInfo>>();
        List<int> groupIds;
        public OperateLoadCrossBossSiteInfos(List<int> groupIds)
        {
            this.groupIds = groupIds;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var batch = redis.CreateBatch();

                List<Task<HashEntry[]>> tasks = new List<Task<HashEntry[]>>();
                if (groupIds != null && groupIds.Count > 0)
                {
                    foreach (var groupId in groupIds)
                    {
                        string key = MakeKey(HashKeyConst.BossSiteInfo, groupId);
                        Task<HashEntry[]> task = batch.HashGetAllAsync(key);
                        tasks.Add(task);
                    }

                    batch.Execute();
                    var taskAll = Task.WhenAll(tasks);
                    taskAll.Wait();
                    HashEntry[][] infos = taskAll.Result;

                    Dictionary<int, CurrentBossSiteInfo> siteList =new Dictionary<int, CurrentBossSiteInfo>();
                    int siteId = 0;
                    for (int i = 0; i < infos.Length; i++)
                    {
                        siteList = new Dictionary<int, CurrentBossSiteInfo>();
                        HashEntry[] all = infos[i];
                        foreach (var hash in all)
                        {
                            if (!hash.Value.IsNullOrEmpty)
                            {
                                if (int.TryParse(hash.Name, out siteId))
                                {
                                    CurrentBossSiteInfo info = JsonSerialize.Deserialize<CurrentBossSiteInfo>(hash.Value);
                                    siteList[siteId] = info;
                                }
                            }
                        }

                        GroupList[groupIds[i]] = siteList;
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


    public class OperateSetCrossBossSiteInfo : AbstractRedisOperate
    {
        int groupId;
        CurrentBossSiteInfo info;
        public OperateSetCrossBossSiteInfo(int groupId, CurrentBossSiteInfo info)
        {
            this.info = info;
            this.groupId = groupId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.BossSiteInfo, groupId);
                string json = JsonSerialize.Serialize(info);
                redis.HashSet(key, info.Id, json);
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

    public class OperateLoadCrossBossDefenses : AbstractRedisOperate
    {
        public Dictionary<int, Dictionary<int, int>> GroupList = new Dictionary<int, Dictionary<int, int>>();
        List<int> groupIds;
        public OperateLoadCrossBossDefenses(List<int> groupIds)
        {
            this.groupIds = groupIds;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var batch = redis.CreateBatch();

                List<Task<HashEntry[]>> tasks = new List<Task<HashEntry[]>>();
                if (groupIds != null && groupIds.Count > 0)
                {
                    foreach (var groupId in groupIds)
                    {
                        string key = MakeKey(HashKeyConst.BossDefenseInfo, groupId);
                        Task<HashEntry[]> task = batch.HashGetAllAsync(key);
                        tasks.Add(task);
                    }

                    batch.Execute();
                    var taskAll = Task.WhenAll(tasks);
                    taskAll.Wait();
                    HashEntry[][] infos = taskAll.Result;

                    Dictionary<int, int> siteList = new Dictionary<int, int>();
                    int siteId = 0;
                    for (int i = 0; i < infos.Length; i++)
                    {
                        siteList = new Dictionary<int, int>();
                        HashEntry[] all = infos[i];
                        foreach (var hash in all)
                        {
                            if (!hash.Value.IsNullOrEmpty)
                            {
                                if (int.TryParse(hash.Name, out siteId))
                                {
                                    siteList[siteId] = int.Parse(hash.Value);
                                }
                            }
                        }

                        GroupList[groupIds[i]] = siteList;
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

    public class OperateSetCrossBossDefenseInfo : AbstractRedisOperate
    {
        int groupId;
        int siteId;
        int uid;
        public OperateSetCrossBossDefenseInfo(int groupId, int siteId, int uid)
        {
            this.siteId = siteId;
            this.groupId = groupId;
            this.uid = uid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.BossDefenseInfo, groupId);
                redis.HashSet(key, siteId, uid);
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

    public class OperateSetCrossPlayerJsonInfo : AbstractRedisOperate
    {
        int uid;
        RedisPlayerInfo info;
        public OperateSetCrossPlayerJsonInfo(int uid, RedisPlayerInfo info)
        {
            this.uid = uid;
            this.info = info;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string json = JsonSerialize.Serialize(info);
                redis.HashSet(HashKeyConst.BossSiteInfo, uid, json);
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
