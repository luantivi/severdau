using CommonUtility;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RedisUtility
{
    public class FriendlyHeartInfo
    {
        public int Uid = 0;
        public int TakeCount = 0;
        public DateTime TakeCountLastFreshTime = DateTime.MinValue;

        public int GiveCount = 0;
        public DateTime GiveCountLastFreshTime = DateTime.MinValue;
        public DateTime TiminigHeartCountLastFreshTime;

        public static RedisValue[] friendlyHeartHashFields = new RedisValue[]
        {
            HashField_FriendleyHeart.TAKECOUNT,
            HashField_FriendleyHeart.TAKELASTFRESHTIME,
            HashField_FriendleyHeart.GIVECOUNT,
            HashField_FriendleyHeart.GIVELASTFRESHTIME,
            HashField_FriendleyHeart.TIMINIGLASTFRESHTIME
        };

        public static RedisValue[] sendHearthashFields = new RedisValue[]
        {
            HashField_FriendleyHeart.GIVECOUNT,
            HashField_FriendleyHeart.GIVELASTFRESHTIME
        };
        public static RedisValue[] recvHearthashFields = new RedisValue[]
        {
            HashField_FriendleyHeart.TAKECOUNT,
            HashField_FriendleyHeart.TAKELASTFRESHTIME
        };

        public bool SetInfo(RedisValue[] info)
        {
            this.TakeCount = (int)info[0];
            if ((int)info[1] == 0)
            {
                this.TakeCountLastFreshTime = DateTime.MinValue;
            }
            else
            {
                this.TakeCountLastFreshTime = Timestamp.TimeStampToDateTime((int)info[1]);
            }
            this.GiveCount = (int)info[2];
            if ((int)info[3] == 0)
            {
                this.GiveCountLastFreshTime = DateTime.MinValue;
            }
            else
            {
                this.GiveCountLastFreshTime = Timestamp.TimeStampToDateTime((int)info[3]);
            }

            if ((int)info[4] == 0)
            {
                this.TiminigHeartCountLastFreshTime = DateTime.MinValue;
            }
            else
            {
                this.TiminigHeartCountLastFreshTime = Timestamp.TimeStampToDateTime((int)info[4]);
            }

            return true;
        }
    }

    public class OperateGetFriendlyHeartInfo : AbstractRedisOperate
    {
        int pcUid;
        public FriendlyHeartInfo HeartInfo = new FriendlyHeartInfo();

        public OperateGetFriendlyHeartInfo(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string key = MakeKey(HashKeyConst.FriendlyHeartInfo, pcUid);
                RedisValue[] values = redis.HashGet(key, FriendlyHeartInfo.friendlyHeartHashFields);

                if (values[0].IsNullOrEmpty)
                {
                    //如果有坏数据返回查找错误(注：这里不是一个严格的判断，只是以第一个数据为依据判断的）
                    m_result = -1;
                    return false;
                }
                else
                {
                    HeartInfo.SetInfo(values);
                    HeartInfo.Uid = pcUid;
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


    public class OperateGetFriendlyHeartGiveInfo : AbstractRedisOperate
    {
        int pcUid;
        public int Count = 0;
        public int LastFreshTime = 0;

        public OperateGetFriendlyHeartGiveInfo(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.FriendlyHeartInfo, pcUid);


                RedisValue[] values = redis.HashGet(key, FriendlyHeartInfo.sendHearthashFields);

                if (values[0].IsNullOrEmpty)
                {
                    //如果有坏数据返回查找错误(注：这里不是一个严格的判断，只是以第一个数据为依据判断的）
                    m_result = -1;
                    return false;
                }
                else
                {
                    Count = (int)values[0];
                    LastFreshTime = (int)values[1];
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
    public class OperateGetFriendlyHeartTakeInfo : AbstractRedisOperate
    {
        int pcUid;
        public int Count = 0;
        public int LastFreshTime = 0;

        public OperateGetFriendlyHeartTakeInfo(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.FriendlyHeartInfo, pcUid);


                RedisValue[] values = redis.HashGet(key, FriendlyHeartInfo.recvHearthashFields);

                if (values[0].IsNullOrEmpty)
                {
                    //如果有坏数据返回查找错误(注：这里不是一个严格的判断，只是以第一个数据为依据判断的）
                    m_result = -1;
                    return false;
                }
                else
                {
                    Count = (int)values[0];
                    LastFreshTime = (int)values[1];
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


    public class OperateFriendlyHeartGiveCountIntervalUpdate : AbstractRedisOperate
    {
        int pcUid;
        int count;
        int time;

        public OperateFriendlyHeartGiveCountIntervalUpdate(int pcUid, int count, int time = 0)
        {
            this.pcUid = pcUid;
            this.count = count;
            this.time = time;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.FriendlyHeartInfo, pcUid);
                redis.HashSet(key, HashField_FriendleyHeart.GIVECOUNT, count);
                //if (time > 0)
                //{
                //    redis.HashSet(key, HashField_FriendleyHeart.GIVELASTFRESHTIME, time);
                //}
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

    public class OperateFriendlyHeartTakeCountIntervalUpdate : AbstractRedisOperate
    {
        int pcUid;
        int count;
        int time;

        public OperateFriendlyHeartTakeCountIntervalUpdate(int pcUid, int count, int time = 0)
        {
            this.pcUid = pcUid;
            this.count = count;
            this.time = time;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.FriendlyHeartInfo, pcUid);
                redis.HashSet(key, HashField_FriendleyHeart.TAKECOUNT, count);
                if (time > 0)
                {
                    redis.HashSet(key, HashField_FriendleyHeart.TAKELASTFRESHTIME, time);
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

    public class OperateFriendlyHeartGiveCountTimingUpdate : AbstractRedisOperate
    {
        int pcUid;
        int count;
        int time;

        public OperateFriendlyHeartGiveCountTimingUpdate(int pcUid, int count, int time = 0)
        {
            this.pcUid = pcUid;
            this.count = count;
            this.time = time;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.FriendlyHeartInfo, pcUid);
                redis.HashSet(key, HashField_FriendleyHeart.GIVECOUNT, count);
                if (time > 0)
                {
                    redis.HashSet(key, HashField_FriendleyHeart.TIMINIGLASTFRESHTIME, time);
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

    public class OperateFriendlyHeartTakeCountTimingUpdate : AbstractRedisOperate
    {
        int pcUid;
        int count;
        int time;

        public OperateFriendlyHeartTakeCountTimingUpdate(int pcUid, int count, int time = 0)
        {
            this.pcUid = pcUid;
            this.count = count;
            this.time = time;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.FriendlyHeartInfo, pcUid);
                redis.HashSet(key, HashField_FriendleyHeart.TAKECOUNT, count);
                if (time > 0)
                {
                    redis.HashSet(key, HashField_FriendleyHeart.TIMINIGLASTFRESHTIME, time);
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

    //--------------------------------------------优雅的分割线------------------------------------------------------------------
    public class OperateGetFriendHeartGiveFlagList : AbstractRedisOperate
    {
        int pcUid;
        int count;
        public Dictionary<int, bool> friendHeartFlagDic;
        public OperateGetFriendHeartGiveFlagList(int pcUid, int count=-1)
        {
            this.pcUid = pcUid;
            this.count = count;
            friendHeartFlagDic = new Dictionary<int, bool>();
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                //可赠送爱心标示更新
                string friendFlagkey = MakeKey(ListKeyConst.FriendHeartGiveFlag, pcUid);
                RedisValue[] giveflags = redis.ListRange(friendFlagkey, 0, count);
                redis.ListTrimAsync(friendFlagkey, 0, count);

                foreach (var item in giveflags)
                {
                    friendHeartFlagDic[(int)item] = true;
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
    public class OperateGetFriendHeartRecvFlagList : AbstractRedisOperate
    {
        int pcUid;
        int count;
        public Dictionary<int, bool> friendHeartFlagDic;
        public OperateGetFriendHeartRecvFlagList(int pcUid, int count=-1)
        {
            this.pcUid = pcUid;
            this.count = count;
            friendHeartFlagDic = new Dictionary<int, bool>();
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                //可赠送爱心标示更新
                string friendFlagkey = MakeKey(ListKeyConst.FriendHeartRecvFlag, pcUid);
                RedisValue[] recvflags = redis.ListRange(friendFlagkey, 0, count);
                redis.ListTrimAsync(friendFlagkey, 0, count);

                foreach (var item in recvflags)
                {
                    friendHeartFlagDic[(int)item] = true;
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

    public class OperateGetRecvFriendHeartList : AbstractRedisOperate
    {
        int pcUid;
        int count;
        public RedisValue[] RecvList = null;

        public OperateGetRecvFriendHeartList(int pcUid, int count)
        {
            this.pcUid = pcUid;
            this.count = count;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                //可赠送爱心标示更新
                string friendkey = MakeKey(ListKeyConst.FriendHeartRecvList, pcUid);
                RecvList = redis.ListRange(friendkey, 0, count);
                redis.ListTrimAsync(friendkey, 0, count);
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


    public class OperateAddFriendHeartGiveFlag : AbstractRedisOperate
    {
        int pcUid;
        int friendId;

        public OperateAddFriendHeartGiveFlag(int pcUid, int friendId)
        {
            this.pcUid = pcUid;
            this.friendId = friendId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                //标记已赠送星
                string pckey = MakeKey(ListKeyConst.FriendHeartGiveFlag, pcUid);
                redis.ListLeftPush(pckey, friendId);

                //DateTime expire = now.Date.AddDays(1);
                //redis.KeyExpire(pckey, expire);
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

    public class OperateAddFriendHeartRecvFlag : AbstractRedisOperate
    {
        int pcUid;
        int friendId;

        public OperateAddFriendHeartRecvFlag(int pcUid, int friendId)
        {
            this.pcUid = pcUid;
            this.friendId = friendId;
            //this.now = now;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //标记已赠送星
                string pckey = MakeKey(ListKeyConst.FriendHeartRecvFlag, pcUid);
                redis.ListLeftPushAsync(pckey, friendId);

                string recvListkey = MakeKey(ListKeyConst.FriendHeartRecvList, pcUid);
                redis.ListRemoveAsync(recvListkey, friendId);

                //DateTime expire = now.Date.AddDays(1);
                //redis.KeyExpire(pckey, expire);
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

    public class OperateAddFriendHeartRecvList : AbstractRedisOperate
    {
        int pcUid;
        int friendId;

        public OperateAddFriendHeartRecvList(int pcUid, int friendId)
        {
            this.pcUid = pcUid;
            this.friendId = friendId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                //标记已赠送星
                string recvListkey = MakeKey(ListKeyConst.FriendHeartRecvList, pcUid);
                redis.ListLeftPushAsync(recvListkey, friendId);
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


    public class OperateClearFriendHeartFlag : AbstractRedisOperate
    {
        int pcUid;

        public OperateClearFriendHeartFlag(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //标记已赠送星
                string givekey = MakeKey(ListKeyConst.FriendHeartGiveFlag, pcUid);
                redis.KeyDelete(givekey);

                //标记已赠送星
                string recvkey = MakeKey(ListKeyConst.FriendHeartRecvFlag, pcUid);
                redis.KeyDelete(recvkey);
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

    //--------------------------------------------优雅的分割线------------------------------------------------------------------




}
