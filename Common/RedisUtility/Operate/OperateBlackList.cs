using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateBlackListAdd : AbstractRedisOperate
    {
        int pcUid;
        int friendId;

        public OperateBlackListAdd(int pcUid, int friendId)
        {
            this.pcUid = pcUid;
            this.friendId = friendId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //添加到黑名单
                string blackKey = MakeKey(SetKeyConst.BlackList, pcUid.ToString());
                redis.SetAdd(blackKey, friendId);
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

    public class OperateBlackListDel : AbstractRedisOperate
    {
        int pcUid;
        int friendId;

        public OperateBlackListDel(int pcUid, int friendId)
        {
            this.pcUid = pcUid;
            this.friendId = friendId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string blackKey = MakeKey(SetKeyConst.BlackList, pcUid.ToString());
                redis.SetRemove(blackKey, friendId);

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

    public class OperateGetBlackList : AbstractRedisOperate
    {
        int pcUid;
        public List<RedisValue> ids;

        public OperateGetBlackList(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string blackKey = MakeKey(SetKeyConst.BlackList, pcUid.ToString());
                ids = redis.SetMembers(blackKey).ToList();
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


    public class OperateCheckBlackList : AbstractRedisOperate
    {
        int pcUid;
        int friendUid;
        public bool Exist;
        public OperateCheckBlackList(int pcUid,int friendUid)
        {
            this.pcUid = pcUid;
            this.friendUid = friendUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string blackKey = MakeKey(SetKeyConst.BlackList, pcUid);

                Exist = redis.SetContains(blackKey, friendUid);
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


    public class OperateGetBlackInfoList : AbstractRedisOperate
    {
        int pcUid;

        int start = 0;
        int end = -1;

        public Dictionary<int, PlayerBaseInfo> Characters;

        public OperateGetBlackInfoList(int pcUid, int start = 0, int end = -1)
        {
            this.pcUid = pcUid;
            this.start = start;
            this.end = end;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string pckey = MakeKey(SetKeyConst.BlackList, pcUid.ToString());
                RedisValue[] ids = redis.SetMembers(pckey);

                var batch = redis.CreateBatch();

                List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                foreach (var item in ids)
                {
                    if (item.IsNullOrEmpty)
                    {
                        continue;
                    }
                    else
                    {
                        string key = MakeKey(HashKeyConst.PlayerInfo, item);
                        Task<RedisValue[]> task = batch.HashGetAsync(key, PlayerBaseInfo.playerBaseInfoHashFields);
                        tasks.Add(task);
                    }
                }

                batch.Execute();
                var taskAll = Task.WhenAll(tasks);
                taskAll.Wait();
                RedisValue[][] infos = taskAll.Result;

                Characters = new Dictionary<int, PlayerBaseInfo>();

                for (int i = 0; i < infos.GetLength(0); i++)
                {
                    PlayerBaseInfo character = new PlayerBaseInfo();
                    if (infos[i][0].IsNullOrEmpty)
                    {
                        //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的，这里第一个数据选择为uid) 
                        continue;
                    }
                    else
                    {
                        if (character.SetInfo(infos[i]))
                        {
                            Characters.Add(character.Uid, character);
                        }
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


}
