using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{


    public class OperateUpdateArenaDefensive : AbstractRedisOperate
    {
        public int PcUid;
        public string Defensive;

        public OperateUpdateArenaDefensive(int pcUid, string defensive)
        {
            PcUid = pcUid;
            Defensive = defensive;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //
                string charkey = MakeKey(HashKeyConst.PlayerInfo, PcUid);
                //redis.HashSetAsync(charkey, HashField_Character.PRESTIGE, curScore, When.Always, CommandFlags.FireAndForget);
                redis.HashSet(charkey, HashField_Character.ARENADEFENSIVE, Defensive, When.Always, CommandFlags.FireAndForget);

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

    public class OperateUpdateCrossDefensive : AbstractRedisOperate
    {
        public int PcUid;
        public string Defensive;

        public OperateUpdateCrossDefensive(int pcUid, string defensive)
        {
            PcUid = pcUid;
            Defensive = defensive;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //
                string charkey = MakeKey(HashKeyConst.PlayerInfo, PcUid);
                //redis.HashSetAsync(charkey, HashField_Character.PRESTIGE, curScore, When.Always, CommandFlags.FireAndForget);
                redis.HashSet(charkey, HashField_Character.CROSSDEFENSIVE, Defensive, When.Always, CommandFlags.FireAndForget);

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

    public class OperateUpdateDefensivePower : AbstractRedisOperate
    {
        public int PcUid;
        public long Score;

        public OperateUpdateDefensivePower(int pcUid, long battlePower)
        {
            PcUid = pcUid;
            Score = battlePower;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //
                string charkey = MakeKey(HashKeyConst.PlayerInfo, PcUid);
                //redis.HashSetAsync(charkey, HashField_Character.PRESTIGE, curScore, When.Always, CommandFlags.FireAndForget);
                redis.HashSet(charkey, HashField_Character.ARENAPOWER, Score, When.Always, CommandFlags.FireAndForget);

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

    public class OperateUpdateCrossPower : AbstractRedisOperate
    {
        public int PcUid;
        public int Score;

        public OperateUpdateCrossPower(int pcUid, int battlePower)
        {
            PcUid = pcUid;
            Score = battlePower;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //
                string charkey = MakeKey(HashKeyConst.PlayerInfo, PcUid);
                //redis.HashSetAsync(charkey, HashField_Character.PRESTIGE, curScore, When.Always, CommandFlags.FireAndForget);
                redis.HashSet(charkey, HashField_Character.CROSSPOWER, Score, When.Always, CommandFlags.FireAndForget);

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

    public class OperateUpdateArenaDefensivePet : AbstractRedisOperate
    {
        public int PcUid;
        public int DefensivePet;

        public OperateUpdateArenaDefensivePet(int pcUid, int defensivePet)
        {
            PcUid = pcUid;
            DefensivePet = defensivePet;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //
                string charkey = MakeKey(HashKeyConst.PlayerInfo, PcUid);
                redis.HashSet(charkey, HashField_Character.ARENADEFPET, DefensivePet, When.Always, CommandFlags.FireAndForget);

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
