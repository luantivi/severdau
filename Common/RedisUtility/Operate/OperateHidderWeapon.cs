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
    public class OperateSetHidderWeaponValue : AbstractRedisOperate
    {
        int groupId;
        int value;
        public OperateSetHidderWeaponValue(int groupId ,int value)
        {
            this.value = value;
            this.groupId = groupId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.HashSet(HashKeyConst.HidderWeaponValue, groupId, value);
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
    /// 获取执行时间
    /// </summary>
    public class OperateGetHidderWeaponValue : AbstractRedisOperate
    {
        public Dictionary<int, int> allInfo = new Dictionary<int, int>();
        public bool IsGetValue;
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                HashEntry[] all = redis.HashGetAll(HashKeyConst.HidderWeaponValue);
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

    public class OperateDeleteHidderWeaponValue : AbstractRedisOperate
    {
        public OperateDeleteHidderWeaponValue()
        {
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                if (redis.KeyExists(HashKeyConst.HidderWeaponValue))
                {
                    redis.KeyDelete(HashKeyConst.HidderWeaponValue);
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
    /// 保存执行时间
    /// </summary>
    public class OperateSetSeaTreasureValue : AbstractRedisOperate
    {
        int groupId;
        int value;
        public OperateSetSeaTreasureValue(int groupId, int value)
        {
            this.value = value;
            this.groupId = groupId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                redis.HashSet(HashKeyConst.SeaTreasureValue, groupId, value);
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
    /// 获取执行时间
    /// </summary>
    public class OperateGetSeaTreasureValue : AbstractRedisOperate
    {
        public Dictionary<int, int> allInfo = new Dictionary<int, int>();
        public bool IsGetValue;
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                HashEntry[] all = redis.HashGetAll(HashKeyConst.SeaTreasureValue);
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

    public class OperateDeleteSeaTreasureValue : AbstractRedisOperate
    {
        public OperateDeleteSeaTreasureValue()
        {
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                if (redis.KeyExists(HashKeyConst.SeaTreasureValue))
                {
                    redis.KeyDelete(HashKeyConst.SeaTreasureValue);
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
