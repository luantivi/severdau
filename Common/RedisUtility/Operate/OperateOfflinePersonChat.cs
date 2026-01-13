using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateSetSaveChatInfo : AbstractRedisOperate
    {
        int pcUid;
        int time;
        MemoryStream content;
        public OperateSetSaveChatInfo(int pcUid, int time, MemoryStream content)
        {
            this.pcUid = pcUid;
            this.time = time;
            this.content = content;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //添加到双方好友列表
                string key = MakeKey(HashKeyConst.CharacterChat, pcUid.ToString());

                byte[] arr = content.ToArray();
                string info = Convert.ToBase64String(arr);
                redis.HashSet(key, time.ToString(), info, When.Always, CommandFlags.FireAndForget);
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

    public class OperateGetSaveChatInfo : AbstractRedisOperate
    {
        int pcUid;
        public List<string> ChatInfos = new List<string>();

        public OperateGetSaveChatInfo(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CharacterChat, pcUid.ToString());
                HashEntry[] hashEntry = redis.HashGetAll(key);
                hashEntry = (from tempInfo in hashEntry orderby tempInfo.Name ascending select tempInfo).ToArray();
                foreach (var item in hashEntry)
                {
                    if (!item.Value.IsNullOrEmpty)
                    {
                        string info = item.Value;
                        ChatInfos.Add(info);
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

    public class OperateDeleteSaveChatInfo : AbstractRedisOperate
    {
        int pcUid;

        public OperateDeleteSaveChatInfo(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.CharacterChat, pcUid.ToString());
                redis.KeyDelete(key, CommandFlags.FireAndForget);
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
