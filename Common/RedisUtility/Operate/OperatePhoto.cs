using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateAddPhoto : AbstractRedisOperate
    {
        int pcUid;
        string photoName;

        public OperateAddPhoto(int pcUid, string photoName)
        {
            this.pcUid = pcUid;
            this.photoName = photoName;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string key = MakeKey(SetKeyConst.Photo, pcUid.ToString());
                redis.SetAdd(key, photoName);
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

    public class OperateRemovePhoto : AbstractRedisOperate
    {
        int pcUid;
        string photoName;


        public OperateRemovePhoto(int pcUid, string photoName)
        {
            this.pcUid = pcUid;
            this.photoName = photoName;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string key = MakeKey(SetKeyConst.Photo, pcUid.ToString());
                redis.SetRemove(key, photoName);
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

    public class OperateRemveRandomPhoto : AbstractRedisOperate
    {
        int pcUid;


        public OperateRemveRandomPhoto(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string key = MakeKey(SetKeyConst.Photo, pcUid.ToString());
                redis.SetPop(key);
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

    public class OperateGetPhotoList : AbstractRedisOperate
    {
        int pcUid;
        public RedisValue[] PotoList;

        public OperateGetPhotoList(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string key = MakeKey(SetKeyConst.Photo, pcUid.ToString());
                PotoList = redis.SetMembers(key);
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

    public class OperateGetPhotoCount: AbstractRedisOperate
    {
        int pcUid;
        public long Count;

        public OperateGetPhotoCount(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string key = MakeKey(SetKeyConst.Photo, pcUid.ToString());
                Count =redis.SetLength(key);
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
