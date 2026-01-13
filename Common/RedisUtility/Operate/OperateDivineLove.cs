using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateSetDivineLoveValue : AbstractRedisOperate
    {
        int groupId;
        int value;
        public OperateSetDivineLoveValue(int groupId, int value)
        {
            this.value = value;
            this.groupId = groupId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.HashSet(HashKeyConst.DivineLoveValue, groupId, value);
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
    public class OperateGetDivineLoveValue : AbstractRedisOperate
    {
        public Dictionary<int, int> allInfo = new Dictionary<int, int>();
        public bool IsGetValue;
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                HashEntry[] all = redis.HashGetAll(HashKeyConst.DivineLoveValue);
                foreach (var hash in all)
                {
                    if (!hash.Value.IsNullOrEmpty)
                    {
                        allInfo[int.Parse(hash.Name)] = int.Parse(hash.Value);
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
    }

    public class OperateDeleteDivineLoveValue : AbstractRedisOperate
    {
        public OperateDeleteDivineLoveValue()
        {
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                if (redis.KeyExists(HashKeyConst.DivineLoveValue))
                {
                    redis.KeyDelete(HashKeyConst.DivineLoveValue);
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
