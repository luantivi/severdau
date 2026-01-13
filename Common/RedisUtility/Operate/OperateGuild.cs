using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RedisUtility
{
    public class GuildInfo
    {
        public int GuildId = 0;
        public string GuildName = string.Empty;
        public int OriginatorId;
        public int GuildIcon = 0;
    }

    public class OperateCreateGuild : AbstractRedisOperate
    {
        public bool CreateSuccess = false;
        public GuildInfo info;

        public OperateCreateGuild(GuildInfo info)
        {
            this.info = info;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                RedisValue[] ids = redis.HashKeys(HashKeyConst.GuildList);
                List<int> lstId = new List<int>();
                if (ids.Length>0)
                {
                    foreach (var item in ids)
                    {
                        if (item.IsNullOrEmpty)
                        {
                        }
                        else
                        {
                            lstId.Add((int)item);
                        }
                    }
                }
                int maxid = lstId.Max();
                CreateSuccess = redis.HashSet(HashKeyConst.GuildList, ++maxid, info.GuildName, When.NotExists);
                if (CreateSuccess)
                {
                    //添加成功
                }
                else
                {
                    //添加失败 ,id累加，再添加一次
                    CreateSuccess = redis.HashSet(HashKeyConst.GuildList, ++maxid, info.GuildName, When.NotExists);
                    m_result = 1;
                    return true;
                }
                if (CreateSuccess)
                {
                    info.GuildId = maxid;
                    string guildkey = MakeKey(HashKeyConst.GuildInfo, info.GuildId);

                    HashEntry hUid = new HashEntry(HashField_Character.UID, info.GuildId);
                    HashEntry hName = new HashEntry(HashField_Character.NAME, info.GuildName);
                    HashEntry[] hashFields = new HashEntry[]
                   {
                           hUid,
                           hName,
                   };
                    redis.HashSet(guildkey, hashFields);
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
