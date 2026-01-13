using CommonUtility;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateAddRecommentVedio : AbstractRedisOperate
    {
        string recommentType;
        int ladderLevel;
        string vedioName;
        string info;
        DateTime time;
        public OperateAddRecommentVedio(string recommentType, int ladderLevel, string vedioName, string info, DateTime time)
        {
            this.recommentType = recommentType;
            this.ladderLevel = ladderLevel;
            this.vedioName = vedioName;
            this.info = info;
            this.recommentType = recommentType;
            this.time = time;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var batch = redis.CreateBatch();
                string listKey = MakeKey(SortedSetKeyConst.RecommenListKey, recommentType, ladderLevel.ToString());
                string infoKey = MakeKey(HashKeyConst.RecommenInfoKey, recommentType, ladderLevel.ToString());
                batch.SortedSetAddAsync(listKey, vedioName, Timestamp.GetUnixTimeStampSeconds(time));
                batch.HashSetAsync(infoKey, vedioName, info);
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
    public class OperateDeleteRecommentVedioList : AbstractRedisOperate
    {
        string recommentType;
        int ladderLevel;
        RedisValue[] list;

        public OperateDeleteRecommentVedioList(string recommentType, int ladderLevel, RedisValue[] list)
        {
            this.recommentType = recommentType;
            this.ladderLevel = ladderLevel;
            this.list = list;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string listKey = MakeKey(SortedSetKeyConst.RecommenListKey, recommentType, ladderLevel.ToString());
                redis.SortedSetRemove(listKey, list);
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

    public class OperateGetRecommentVedioList : AbstractRedisOperate
    {
        string recommentType;
        int ladderLevel;
        int start;
        int end;

       public  RedisValue[] List = null;
        public OperateGetRecommentVedioList(string recommentType, int ladderLevel, int start, int end)
        {
            this.recommentType = recommentType;
            this.ladderLevel = ladderLevel;
            this.start = start;
            this.end = end;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string listKey = MakeKey(SortedSetKeyConst.RecommenListKey, recommentType, ladderLevel.ToString());
                List = redis.SortedSetRangeByRank(listKey, start, end, Order.Descending);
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


    public class OperateDeleteRecommentVedioInfoList : AbstractRedisOperate
    {
        string recommentType;
        int ladderLevel;
        RedisValue[] list;

        public OperateDeleteRecommentVedioInfoList(string recommentType, int ladderLevel, RedisValue[] list)
        {
            this.recommentType = recommentType;
            this.ladderLevel = ladderLevel;
            this.list = list;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string listKey = MakeKey(HashKeyConst.RecommenInfoKey, recommentType, ladderLevel.ToString());
                redis.HashDelete(listKey, list);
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

    public class OperateGetRecommentVedioInfoList : AbstractRedisOperate
    {
        string recommentType;
        int start;
        int end;
        int ladderLevel;
        public  RedisValue[] List;

        public OperateGetRecommentVedioInfoList(string recommentType,int ladderLevel, int start, int end)
        {
            this.recommentType = recommentType;
            this.start = start;
            this.end = end;
            this.ladderLevel = ladderLevel;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string listKey = MakeKey(SortedSetKeyConst.RecommenListKey, recommentType, ladderLevel.ToString());
                RedisValue[] vedioNames =  redis.SortedSetRangeByRank(listKey, start, end);
                if (Enumerable.Count(vedioNames)>0)
                {
                    string infoListKey = MakeKey(HashKeyConst.RecommenInfoKey, recommentType, ladderLevel.ToString());
                    List = redis.HashGet(infoListKey, vedioNames);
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

    public class OperateGetRecommentVedioListInfo : AbstractRedisOperate
    {
        string recommentType;
        RedisValue[] list;
        int ladderLevel;
        public RedisValue[] List;

        public OperateGetRecommentVedioListInfo(string recommentType, int ladderLevel, RedisValue[] list)
        {
            this.recommentType = recommentType;
            this.list = list;
            this.ladderLevel = ladderLevel;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                if (Enumerable.Count(list) > 0)
                {
                    string infoListKey = MakeKey(HashKeyConst.RecommenInfoKey, recommentType, ladderLevel.ToString());
                    List = redis.HashGet(infoListKey, list);
                }
                else
                {
                    m_result = -1;
                    return false;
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

    public class OperateSetRecommentVedioInfo : AbstractRedisOperate
    {
        string recommentType;
        int ladderLevel;
        string vedioName;
        string info;

        public OperateSetRecommentVedioInfo(string recommentType, int ladderLevel, string vedioName, string info)
        {
            this.recommentType = recommentType;
            this.ladderLevel = ladderLevel;
            this.vedioName = vedioName;
            this.info = info;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string infoListKey = MakeKey(HashKeyConst.RecommenInfoKey, recommentType, ladderLevel.ToString());
                redis.HashSet(infoListKey, vedioName, info);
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
