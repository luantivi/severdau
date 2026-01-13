using EnumerateUtility;
using ServerModels;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RedisUtility
{
    /// <summary>
    /// 获取竞猜信息
    /// </summary>
    public class OperateGetCrossChallengeGuessingInfo : AbstractRedisOperate
    {
        public List<CrossGuessingRedisInfo> InfoLsit = new List<CrossGuessingRedisInfo>();

        List<CrossBattleTiming> timings = new List<CrossBattleTiming>();
        int mainId;
        public OperateGetCrossChallengeGuessingInfo(int mainId, List<CrossBattleTiming> timings)
        {
            this.mainId = mainId;
            this.timings = timings;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var batch = redis.CreateBatch();

                List<Task<HashEntry[]>> tasks = new List<Task<HashEntry[]>>();
                foreach (var timing in timings)
                {
                    string key = MakeKey(HashKeyConst.ChallengeGuessingPlayer, mainId, (int)timing);
                    Task<HashEntry[]> task = batch.HashGetAllAsync(key);
                    tasks.Add(task);
                }

                batch.Execute();
                var taskAll = Task.WhenAll(tasks);
                taskAll.Wait();
                HashEntry[][] infos = taskAll.Result;

                Dictionary<HFCrossGuessingPlayer, object> dataList;
                HFCrossGuessingPlayer infoKey;
                for (int i = 0; i < infos.Length; i++)
                {
                    dataList = new Dictionary<HFCrossGuessingPlayer, object>();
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
                        InfoLsit.Add(new CrossGuessingRedisInfo(dataList)); ;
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
    /// 获取竞猜信息
    /// </summary>
    public class OperateGetCrossChallengeGuessingChooseInfo : AbstractRedisOperate
    {
        public Dictionary<CrossBattleTiming, CrossGuessingManagerModel> timingGuessingList = new Dictionary<CrossBattleTiming, CrossGuessingManagerModel>();
        int mainId;
        public OperateGetCrossChallengeGuessingChooseInfo(int mainId, Dictionary<CrossBattleTiming, CrossGuessingManagerModel> timingGuessingList)
        {
            this.mainId = mainId;
            this.timingGuessingList = timingGuessingList;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var batch = redis.CreateBatch();

                List<CrossBattleTiming> timings = timingGuessingList.Keys.ToList();
                List<Task<HashEntry[]>> tasks = new List<Task<HashEntry[]>>();
                foreach (var timing in timings)
                {
                    string key = MakeKey(HashKeyConst.ChallengeGuessingInfo, mainId, (int)timing);
                    Task<HashEntry[]> task = batch.HashGetAllAsync(key);
                    tasks.Add(task);
                }

                batch.Execute();
                var taskAll = Task.WhenAll(tasks);
                taskAll.Wait();
                HashEntry[][] infos = taskAll.Result;

                Dictionary<int, int> dataList;
                for (int i = 0; i < infos.Length; i++)
                {
                    dataList = new Dictionary<int, int>();
                    CrossBattleTiming timing = timings[i];

                    CrossGuessingManagerModel manager = GetGuessingItem(timing);
                    if (manager != null)
                    {
                        HashEntry[] all = infos[i];
                        foreach (var hash in all)
                        {
                            if (!hash.Value.IsNullOrEmpty)
                            {
                                int uid = int.Parse(hash.Name);
                                int choose = int.Parse(hash.Value);
                                manager.AddChoose(uid, choose);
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

        public CrossGuessingManagerModel GetGuessingItem(CrossBattleTiming trinming)
        {
            CrossGuessingManagerModel fight;
            timingGuessingList.TryGetValue(trinming, out fight);
            return fight;
        }
    }

    public class OperateGetCrossChallengeGuessingRewardInfo : AbstractRedisOperate
    {
        int mainId;
        public Dictionary<CrossBattleTiming, CrossGuessingManagerModel> timingGuessingList = new Dictionary<CrossBattleTiming, CrossGuessingManagerModel>();
        public OperateGetCrossChallengeGuessingRewardInfo(int mainId, Dictionary<CrossBattleTiming, CrossGuessingManagerModel> timingGuessingList)
        {
            this.mainId = mainId;
            this.timingGuessingList = timingGuessingList;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var batch = redis.CreateBatch();

                List<CrossBattleTiming> timings = timingGuessingList.Keys.ToList();
                List<Task<HashEntry[]>> tasks = new List<Task<HashEntry[]>>();
                foreach (var timing in timings)
                {
                    string key = MakeKey(HashKeyConst.ChallengeGuessingReward, mainId, (int)timing);
                    Task<HashEntry[]> task = batch.HashGetAllAsync(key);
                    tasks.Add(task);
                }

                batch.Execute();
                var taskAll = Task.WhenAll(tasks);
                taskAll.Wait();
                HashEntry[][] infos = taskAll.Result;

                Dictionary<int, int> dataList;
                for (int i = 0; i < infos.Length; i++)
                {
                    dataList = new Dictionary<int, int>();
                    CrossBattleTiming timing = timings[i];

                    CrossGuessingManagerModel manager = GetGuessingItem(timing);
                    if (manager != null)
                    {
                        HashEntry[] all = infos[i];
                        foreach (var hash in all)
                        {
                            if (!hash.Value.IsNullOrEmpty)
                            {
                                int uid = int.Parse(hash.Name);
                                string reward = hash.Value;
                                manager.AddReward(uid, reward);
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

        public CrossGuessingManagerModel GetGuessingItem(CrossBattleTiming trinming)
        {
            CrossGuessingManagerModel fight;
            timingGuessingList.TryGetValue(trinming, out fight);
            return fight;
        }
    }

    /// <summary>
    /// 保存竞猜信息
    /// </summary>
    public class OperateSetCrossChallengeGuessingInfo : AbstractRedisOperate
    {
        int mainId;
        int timing;
        int uid1;
        int uid2;
        int teamId;
        public OperateSetCrossChallengeGuessingInfo(int mainId, int timing, int uid1, int uid2, int teamId)
        {
            this.timing = timing;
            this.mainId = mainId;
            this.uid1 = uid1;
            this.uid2 = uid2;
            this.teamId = teamId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.ChallengeGuessingPlayer, mainId, timing);

                HashEntry uid1HE = new HashEntry(HFCrossGuessingPlayer.Uid1.ToString(), uid1);
                HashEntry uid2HE = new HashEntry(HFCrossGuessingPlayer.Uid2.ToString(), uid2);
                HashEntry timingHE = new HashEntry(HFCrossGuessingPlayer.Timing.ToString(), timing);
                HashEntry teamHE = new HashEntry(HFCrossGuessingPlayer.Team.ToString(), teamId);
                HashEntry[] hashFields = new HashEntry[] { uid1HE, uid2HE, timingHE };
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
    /// 保存选择
    /// </summary>
    public class OperateSetCrossChallengeGuessingChoose : AbstractRedisOperate
    {
        int mainId;
        int timing;
        int uid;
        int choose;
        public OperateSetCrossChallengeGuessingChoose(int mainId, int timing, int uid, int choose)
        {
            this.timing = timing;
            this.mainId = mainId;
            this.uid = uid;
            this.choose = choose;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.ChallengeGuessingInfo, mainId, timing);
                redis.HashSet(key, uid, choose);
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
    /// 保存选择
    /// </summary>
    public class OperateSetCrossChallengeGuessingReward : AbstractRedisOperate
    {
        int mainId;
        int timing;
        int uid;
        string reward;
        public OperateSetCrossChallengeGuessingReward(int mainId, int timing, int uid, string reward)
        {
            this.timing = timing;
            this.mainId = mainId;
            this.uid = uid;
            this.reward = reward;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.ChallengeGuessingReward, mainId, timing);
                redis.HashSet(key, uid, reward);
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

    public class OperateClearCrossChallengeGuessingInfo : AbstractRedisOperate
    {

        List<CrossBattleTiming> timingList = new List<CrossBattleTiming>();
        int mainId;
        public OperateClearCrossChallengeGuessingInfo(int mainId, List<CrossBattleTiming> timingList)
        {
            this.mainId = mainId;
            this.timingList = timingList;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var batch = redis.CreateBatch();

                List<Task<bool>> tasks = new List<Task<bool>>();
                string key;
                Task<bool> task;
                if (timingList != null && timingList.Count > 0)
                {
                    foreach (var timing in timingList)
                    {
                        int timingId = (int)timing;
                        key = MakeKey(HashKeyConst.ChallengeGuessingPlayer, mainId, timingId);
                        task = batch.KeyDeleteAsync(key);
                        tasks.Add(task);

                        key = MakeKey(HashKeyConst.ChallengeGuessingInfo, mainId, timingId);
                        task = batch.KeyDeleteAsync(key);
                        tasks.Add(task);

                        key = MakeKey(HashKeyConst.ChallengeGuessingReward, mainId, timingId);
                        task = batch.KeyDeleteAsync(key);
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
}
