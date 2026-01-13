using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateSetStoneWallValue : AbstractRedisOperate
    {
        int groupId;
        int value;
        public OperateSetStoneWallValue(int groupId, int value)
        {
            this.value = value;
            this.groupId = groupId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.HashSet(HashKeyConst.StoneWallValue, groupId, value);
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

    public class OperateGetStoneWallValue : AbstractRedisOperate
    {
        public Dictionary<int, int> allInfo = new Dictionary<int, int>();
        public bool IsGetValue;
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                HashEntry[] all = redis.HashGetAll(HashKeyConst.StoneWallValue);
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

    public class OperateDeleteStoneWallValue : AbstractRedisOperate
    {
        public OperateDeleteStoneWallValue()
        {
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                if (redis.KeyExists(HashKeyConst.StoneWallValue))
                {
                    redis.KeyDelete(HashKeyConst.StoneWallValue);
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
