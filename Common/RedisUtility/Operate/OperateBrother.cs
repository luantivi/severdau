using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateBrotherAdd : AbstractRedisOperate
    {
        int pcUid;
        int friendId;
        private bool onlyMy = false;

        public OperateBrotherAdd(int pcUid, int friendId, bool onlyMy = false)
        {
            this.pcUid = pcUid;
            this.friendId = friendId;
            this.onlyMy = onlyMy;

        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string key = MakeKey(ListKeyConst.BrotherList, pcUid);
                redis.ListRightPush(key, friendId);

                if (!onlyMy)
                {
                    string key1 = MakeKey(ListKeyConst.BrotherList, friendId);
                    redis.ListRightPush(key1, pcUid);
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

    public class OperateBrotherDel : AbstractRedisOperate
    {
        int pcUid;
        int friendId;
        private bool onlyMy = false;

        public OperateBrotherDel(int pcUid, int friendId, bool onlyMy = false)
        {
            this.pcUid = pcUid;
            this.friendId = friendId;
            this.onlyMy = onlyMy;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string pckey = MakeKey(ListKeyConst.BrotherList, pcUid);
                redis.ListRemove(pckey, friendId);
                if (!onlyMy)
                {
                    string pckey1 = MakeKey(ListKeyConst.BrotherList, friendId);
                    redis.ListRemove(pckey1, pcUid);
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


    public class OperateGetBrotherList : AbstractRedisOperate
    {
        int pcUid;

        public RedisValue[] BrotherList;

        public OperateGetBrotherList(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(ListKeyConst.BrotherList, pcUid);
                BrotherList = redis.ListRange(key);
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


    public class OperateGetBrotherInfoList : AbstractRedisOperate
    {
        int pcUid;

        public Dictionary<int, FriendInfo> Characters;


        public OperateGetBrotherInfoList(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(ListKeyConst.BrotherList, pcUid);
                RedisValue[] entrys = redis.ListRange(key);

                var batch = redis.CreateBatch();
                List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                foreach (var item in entrys)
                {
                    string pckey = MakeKey(HashKeyConst.PlayerInfo, item.ToString());
                    Task<RedisValue[]> task = batch.HashGetAsync(pckey, PlayerBaseInfo.playerBaseInfoHashFields);
                    tasks.Add(task);
                }
                batch.Execute();
                var taskAll = Task.WhenAll(tasks);
                taskAll.Wait();
                RedisValue[][] infos = taskAll.Result;

                Characters = new Dictionary<int, FriendInfo>();

                //友好度key
                string frScoreKey1 = MakeKey(HashKeyConst.FriendScore, pcUid);

                for (int i = 0; i < infos.GetLength(0); i++)
                {
                    FriendInfo character = new FriendInfo();

                    if (infos[i][0].IsNullOrEmpty)
                    {
                        //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的，这里第一个数据选择为uid) 
                        continue;
                    }
                    else
                    {
                        if (character.SetBaseInfo(infos[i]))
                        {
                            RedisValue score = redis.HashGet(frScoreKey1, character.GetUid());
                            character.SetFriendScore((int)score);

                            Characters.Add(character.GetUid(), character);
                        }
                    }
                }

                //可赠送爱心标示更新
                string friendGiveFlagkey = MakeKey(ListKeyConst.FriendHeartGiveFlag, pcUid);
                RedisValue[] giveflags = redis.ListRange(friendGiveFlagkey);

                string friendRecvFlagkey = MakeKey(ListKeyConst.FriendHeartRecvFlag, pcUid);
                RedisValue[] recvflags = redis.ListRange(friendRecvFlagkey);

                foreach (var item in Characters)
                {
                    if (giveflags.Contains(item.Key))
                    {
                        item.Value.SetGivedHeart(true);
                    }

                    if (recvflags.Contains(item.Key))
                    {
                        item.Value.SetRecvedHeart(true);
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

    public class OperateGetBrotherListCount : AbstractRedisOperate
    {
        int pcUid;

        public long Count;

        public OperateGetBrotherListCount(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(ListKeyConst.BrotherList, pcUid);
                Count = redis.ListLength(key);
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


    public class OperateBrotherInviteAdd : AbstractRedisOperate
    {
        int pcUid;
        int inviteUid;
        public OperateBrotherInviteAdd(int pcUid, int inviteUid)
        {
            this.pcUid = pcUid;
            this.inviteUid = inviteUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //添加到好友列表
                string key = MakeKey(ListKeyConst.BrotherInviteList, pcUid);

                redis.ListLeftPush(key, inviteUid);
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

    public class OperateBrotherInvietDel : AbstractRedisOperate
    {
        int pcUid;
        int friendId;

        public OperateBrotherInvietDel(int pcUid, int friendId)
        {
            this.pcUid = pcUid;
            this.friendId = friendId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string pckey1 = MakeKey(ListKeyConst.BrotherInviteList, pcUid);
                redis.ListRemoveAsync(pckey1, friendId);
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


    public class OperateGetBrotherInviteInfoList : AbstractRedisOperate
    {
        int pcUid;
        int count;

        public Dictionary<int, FriendInfo> Characters;


        public OperateGetBrotherInviteInfoList(int pcUid, int count)
        {
            this.pcUid = pcUid;
            this.count = count;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(ListKeyConst.BrotherInviteList, pcUid);

                RedisValue[] entrys = redis.ListRange(key, 0, count);
                redis.ListTrimAsync(key, 0, count);

                var batch = redis.CreateBatch();
                List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                foreach (var item in entrys)
                {
                    string pckey = MakeKey(HashKeyConst.PlayerInfo, item.ToString());
                    Task<RedisValue[]> task = batch.HashGetAsync(pckey, PlayerBaseInfo.playerBaseInfoHashFields);
                    tasks.Add(task);
                }
                batch.Execute();
                var taskAll = Task.WhenAll(tasks);
                taskAll.Wait();
                RedisValue[][] infos = taskAll.Result;

                Characters = new Dictionary<int, FriendInfo>();

                //友好度key
                string frScoreKey1 = MakeKey(HashKeyConst.FriendScore, pcUid);

                for (int i = 0; i < infos.GetLength(0); i++)
                {
                    FriendInfo character = new FriendInfo();

                    if (infos[i][0].IsNullOrEmpty)
                    {
                        //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的，这里第一个数据选择为uid) 
                        continue;
                    }
                    else
                    {
                        if (character.SetBaseInfo(infos[i]))
                        {
                            RedisValue score = redis.HashGet(frScoreKey1, character.GetUid());
                            character.SetFriendScore((int)score);
                            if (!Characters.ContainsKey(character.GetUid()))
                            {
                                Characters.Add(character.GetUid(), character);
                            }
                        }
                    }
                }

                //可赠送爱心标示更新
                string friendGiveFlagkey = MakeKey(ListKeyConst.FriendHeartGiveFlag, pcUid);
                RedisValue[] giveflags = redis.ListRange(friendGiveFlagkey);

                string friendRecvFlagkey = MakeKey(ListKeyConst.FriendHeartRecvFlag, pcUid);
                RedisValue[] recvflags = redis.ListRange(friendRecvFlagkey);

                foreach (var item in Characters)
                {
                    if (giveflags.Contains(item.Key))
                    {
                        item.Value.SetGivedHeart(true);
                    }

                    if (recvflags.Contains(item.Key))
                    {
                        item.Value.SetRecvedHeart(true);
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
