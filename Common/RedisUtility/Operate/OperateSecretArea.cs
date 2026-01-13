using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateSecretAreaJobRankUpdate : AbstractRedisOperate
    {
        public int Score { get; private set; }
        public int Uid { get; private set; }
        public int MainId { get; private set; }
        public int Job { get; private set; }

        public OperateSecretAreaJobRankUpdate(int serverId, int uid, int score)
        {
            Uid = uid;
            MainId = serverId;
            Score = score;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string sortedKey = MakeKey(SortedSetKeyConst.SecretAreaJobRank, MainId);

                redis.SortedSetAdd(sortedKey, Uid, Score, CommandFlags.FireAndForget);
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

    public class OperateGetSecretAreaJobRankScore : AbstractRedisOperate
    {
        public int Score { get; private set; }
        public int Uid { get; private set; }
        public int MainId { get; private set; }

        public OperateGetSecretAreaJobRankScore(int serverId, int uid)
        {
            Uid = uid;
            MainId = serverId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string sortedKey = MakeKey(SortedSetKeyConst.SecretAreaJobRank, MainId);

                double? value = redis.SortedSetScore(sortedKey, Uid);

                if (value != null)
                {
                    Score = (int)value;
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

    public class OperateGetSecretRank : AbstractRedisOperate
    {
        public int Rank { get; private set; }
        public int Uid { get; private set; }
        public int MainId { get; private set; }
        public int Job { get; private set; }

        //public int LastPeriodElectionRank;

        public OperateGetSecretRank(int serverId, int uid)
        {
            Uid = uid;
            MainId = serverId;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string sortedKey = MakeKey(SortedSetKeyConst.SecretAreaJobRank, MainId);

                var temp = redis.SortedSetRank(sortedKey, Uid, Order.Descending);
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


    public class OperateGetSecretAreaRank : AbstractRedisOperate
    {
        public SortedSetEntry[] entrys = null;
        int serverId;
        int start; //eg:0,10-1
        int stop;

        public OperateGetSecretAreaRank(int serverId, int start, int stop)
        {
            this.serverId = serverId;
            this.start = start;
            this.stop = stop;

        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SortedSetKeyConst.SecretAreaJobRank, serverId.ToString());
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
}
