using CommonUtility;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateIntegralBoss : AbstractRedisOperate
    {
        private int uid;
        public List<int> ids = new List<int>();

        public OperateIntegralBoss(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SetKeyConst.IntegralBossKill, uid);
                var entrys = redis.SetMembers(key);
                entrys.ForEach(x => ids.Add((int)x));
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

    public class OperateSetIntegralBossAdd : AbstractRedisOperate
    {
        int uid;
        int dungeonId;
        public OperateSetIntegralBossAdd(int uid, int dungeonId)
        {
            this.uid = uid;
            this.dungeonId = dungeonId;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SetKeyConst.IntegralBossKill, uid);
                redis.SetAdd(key, dungeonId, CommandFlags.FireAndForget);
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

    public class OperateSetIntegralBossClear : AbstractRedisOperate
    {
        int uid;
        public OperateSetIntegralBossClear(int uid)
        {
            this.uid = uid;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SetKeyConst.IntegralBossKill, uid);
                redis.KeyDelete(key);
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
