using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    /// <summary>
    //好友列表相关字段
    /// </summary>
    public class PlayerBaseInfo
    {
        public int Uid = 0;
        public int MainId = 0;
        public string Name = string.Empty;
        public int Sex = 0;

        public int Icon = 0;
        public bool ShowDIYIcon = false;
        public int IconFrame = 0;

        public int Level = 0;

        public bool IsOnline = false;
        public int LastLogoutTime = 0;

        public int CampId = 0;
        public int HeroId = 0;
        public int GodType = 0;
        public string HeroGod = string.Empty;
        public int Research = 0;

        public int LadderLevel = 0;
        public string Defensive = string.Empty;
        public int BattlePower = 0;
        public int DefensivePower = 0;

        public string CrossDefensive = string.Empty;
        public int CrossPower = 0;
        public int CrossLevel = 1;
        public int CrossStar = 0;

        public int DefensivePet = 0;

        public static RedisValue[] playerBaseInfoHashFields = new RedisValue[]
         {
            HashField_Character.UID,
            HashField_Character.MainId,
            HashField_Character.NAME,
            HashField_Character.SEX,

            HashField_Character.ICON,
            HashField_Character.SHOWDIYICON,
            HashField_Character.ICONFRAME,

            HashField_Character.LEVEL,

            HashField_Character.ISONLINE,
            HashField_Character.LASTLOGOUTTIME,

            HashField_Character.CAMPID,
            HashField_Character.HEROID,

            HashField_Character.ARENALEVEL,
            HashField_Character.ARENADEFENSIVE,
            HashField_Character.BATTLEPOWER,
            HashField_Character.ARENAPOWER,
            HashField_Character.CROSSDEFENSIVE,
            HashField_Character.CROSSPOWER,
            HashField_Character.CROSSLEVEL,
            HashField_Character.CROSSSCORE,
            HashField_Character.GODTYPE,
            HashField_Character.HEROGOD,
            HashField_Character.RESEARCH,

            HashField_Character.ARENADEFPET,
         };

        public bool SetInfo(RedisValue[] info)
        {
            this.Uid = (int)info[0];
            this.MainId = (int)info[1];
            this.Name = info[2];
            this.Sex = (int)info[3];

            this.Icon = (int)info[4];
            this.ShowDIYIcon = (bool)info[5];
            this.IconFrame = (int)info[6];

            this.Level = (int)info[7];

            this.IsOnline = (bool)info[8];
            this.LastLogoutTime = (int)info[9];

            this.CampId = (int)info[10];
            this.HeroId = (int)info[11];

            this.LadderLevel = (int)info[12];
            this.Defensive = info[13];
            this.BattlePower = (int)info[14];
            this.DefensivePower = (int)info[15];
            this.CrossDefensive = info[16];
            this.CrossPower = (int)info[17];
            this.CrossLevel = (int)info[18];
            this.CrossStar = (int)info[19];
            this.GodType = (int)info[20];
            this.HeroGod = info[21];
            this.Research = (int)info[22];
            this.DefensivePet = (int)info[23];
            return true;
        }
    }

    public class FriendInfo
    {
        public PlayerBaseInfo BaseInfo = new PlayerBaseInfo();
        public bool GivedHeart = false;
        public bool RecvedHeart = false;
        public int FriendScore = 0;

        public int GetUid()
        {
            return BaseInfo.Uid;
        }

        public bool SetBaseInfo(RedisValue[] info)
        {
            return BaseInfo.SetInfo(info);
        }

        public void SetGivedHeart(bool bflag)
        {
            GivedHeart = bflag;
        }

        public void SetFriendScore(int score)
        {
            FriendScore = score;
        }

        internal void SetRecvedHeart(bool recvFlag)
        {
            RecvedHeart = recvFlag;
        }
    }


    public class OperateFriendAdd : AbstractRedisOperate
    {
        int pcUid;
        int friendId;
        int score;
        public OperateFriendAdd(int pcUid, int friendId,int score = 0)
        {
            this.pcUid = pcUid;
            this.friendId = friendId;
            this.score = score;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //添加到好友列表
                string pckey = MakeKey(HashKeyConst.FriendScore, pcUid);
                redis.HashSet(pckey, friendId,score);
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

    public class OperateFriendDel : AbstractRedisOperate
    {
        int pcUid;
        int friendUid;

        public OperateFriendDel(int pcUid, int friendUid)
        {
            this.pcUid = pcUid;
            this.friendUid = friendUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string key1 = MakeKey(HashKeyConst.FriendScore, pcUid);
                string key2 = MakeKey(HashKeyConst.FriendScore, friendUid);
                redis.HashDelete(key1, friendUid);
                redis.HashDelete(key2, pcUid);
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

    public class OperateGetBaseInfoByIds : AbstractRedisOperate
    {
        IEnumerable<RedisValue> Ids;
        public List<PlayerBaseInfo> Characters;

        public OperateGetBaseInfoByIds(IEnumerable<RedisValue> ids)
        {
            Ids = ids;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                if (Ids == null)
                {
                    m_result = -1;
                    return false;
                }
                else
                {
                    if (Ids.Count() < 1)
                    {
                        m_result = -1;
                        return false;
                    }

                    var batch = redis.CreateBatch();

                    List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                    foreach (var item in Ids)
                    {
                        string key = MakeKey(HashKeyConst.PlayerInfo, item.ToString());
                        Task<RedisValue[]> task = batch.HashGetAsync(key, PlayerBaseInfo.playerBaseInfoHashFields);
                        tasks.Add(task);
                    }

                    batch.Execute();
                    var taskAll = Task.WhenAll(tasks);
                    taskAll.Wait();
                    RedisValue[][] infos = taskAll.Result;

                    Characters = new List<PlayerBaseInfo>();
                    for (int i = 0; i < Ids.Count(); i++)   
                    {
                        if (infos[i][0].IsNullOrEmpty)
                        {
                            //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的）
                            continue;
                        }
                        PlayerBaseInfo character = new PlayerBaseInfo();
                        if (character.SetInfo(infos[i]))
                        {
                            Characters.Add(character);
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
    public class OperateGetBaseInfo : AbstractRedisOperate
    {
        int pcUid;
        public PlayerBaseInfo Player = new PlayerBaseInfo();

        public OperateGetBaseInfo(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid);
                RedisValue[] values = redis.HashGet(key, PlayerBaseInfo.playerBaseInfoHashFields);


                if (values[0].IsNullOrEmpty)
                {
                    //如果有坏数据返回查找错误(注：这里不是一个严格的判断，只是以第一个数据为依据判断的）
                    m_result = -1;
                    return false;
                }
                else
                {
                    Player.SetInfo(values);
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


    public class OperateGetFriendInfoListByIds : AbstractRedisOperate
    {
        int pcUid;
        IEnumerable<RedisValue> Ids;

        public Dictionary<int, FriendInfo> Characters;

        public OperateGetFriendInfoListByIds(int pcUid,IEnumerable<RedisValue> ids)
        {
            this.Ids = ids;
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                if (Ids == null)
                {
                    m_result = -1;
                    return false;
                }

                if (Ids.Count() < 1)
                {
                    m_result = -1;
                    return false;
                }

                var batch = redis.CreateBatch();

                List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                foreach (var item in Ids)
                {
                    string key = MakeKey(HashKeyConst.PlayerInfo, item.ToString());
                    Task<RedisValue[]> task = batch.HashGetAsync(key, PlayerBaseInfo.playerBaseInfoHashFields);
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
                            RedisValue score = redis.HashGet(frScoreKey1,character.GetUid());
                            character.SetFriendScore((int)score);

                            Characters.Add(character.GetUid(), character);
                        }
                    }
                }


                //可赠送爱心标示更新
                string giveHeartFlagkey = MakeKey(ListKeyConst.FriendHeartGiveFlag,pcUid);
                RedisValue[] giveHeartUids = redis.ListRange(giveHeartFlagkey);

                //可赠送爱心标示更新
                string takeHeartFlagkey = MakeKey(ListKeyConst.FriendHeartRecvFlag, pcUid);
                RedisValue[] recvHeartUids = redis.ListRange(takeHeartFlagkey);


                foreach (var item in Characters)
                {
                    if (giveHeartUids.Contains(item.Key))
                    {
                        item.Value.SetGivedHeart(true);
                    }

                    if (recvHeartUids.Contains(item.Key))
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

    public class OperateGetFriendInfoList : AbstractRedisOperate
    {
        int pcUid;

        int start = 0;
        int end = -1;


        public Dictionary<int, int> FriendList;
        public Dictionary<int, FriendInfo> FriendInfoList;

        public OperateGetFriendInfoList(int pcUid, int start = 0, int end = -1)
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
                string pckey = MakeKey(HashKeyConst.FriendScore, pcUid);

                //SortedSetEntry[] entrys = redis.SortedSetRangeByRankWithScores(pckey, start, end);
                HashEntry[] entrys = redis.HashGetAll(pckey);
                var batch = redis.CreateBatch();
                FriendList = new Dictionary<int, int>();

                List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                foreach (var item in entrys)
                {
                    FriendList.Add((int)item.Name,(int) item.Value);
                    string key = MakeKey(HashKeyConst.PlayerInfo, item.Name);
                    Task<RedisValue[]> task = batch.HashGetAsync(key, PlayerBaseInfo.playerBaseInfoHashFields);
                    tasks.Add(task);
                }

                batch.Execute();
                var taskAll = Task.WhenAll(tasks);
                taskAll.Wait();
                RedisValue[][] infos = taskAll.Result;

                FriendInfoList = new Dictionary<int, FriendInfo>();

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
                            int score = 0;
                            FriendList.TryGetValue(character.GetUid(), out score);
                            character.SetFriendScore(score);
                            FriendInfoList.Add(character.GetUid(), character);
                        }
                    }
                }

                //可赠送爱心标示更新
                string friendGiveFlagkey = MakeKey(ListKeyConst.FriendHeartGiveFlag, pcUid);
                RedisValue[] giveflags = redis.ListRange(friendGiveFlagkey);

                string friendRecvFlagkey = MakeKey(ListKeyConst.FriendHeartRecvFlag, pcUid);
                RedisValue[] recvflags = redis.ListRange(friendRecvFlagkey);

                foreach (var item in FriendInfoList)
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

    public class OperateGetFriendList : AbstractRedisOperate
    {
        int pcUid;

        int start = 0;
        int end = -1;

        private Dictionary<RedisValue, double> dicEntrys;
        public Dictionary<RedisValue, int> friendList;

        public OperateGetFriendList(int pcUid, int start = 0, int end = -1)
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

                friendList = new Dictionary<RedisValue, int>();
                string frScoreKey1 = MakeKey(HashKeyConst.FriendScore, pcUid);
                HashEntry[] entrys = redis.HashGetAll(frScoreKey1);
                foreach (var item in entrys)
                {
                    friendList.Add((int)item.Name, (int)item.Value);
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

    //public class OperatUpdateFriendList : AbstractRedisOperate
    //{
    //    int pcUid;

    //    int friend = 0;
    //    int score = 0;

    //    public OperatUpdateFriendList(int pcUid, int friend, int score)
    //    {
    //        this.pcUid = pcUid;
    //        this.friend = friend;
    //        this.score = score;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string pckey = MakeKey(SortedSetKeyConst.FriendList, pcUid.ToString());
    //            redis.SortedSetAdd(pckey, friend, score, CommandFlags.FireAndForget);
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = -1;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }

    //        m_result = 1;
    //        return true;
    //    }
    //}

    public class OperatIncrementFriendScore : AbstractRedisOperate
    {
        int pcUid;

        int friendUid = 0;
        int incrementScore = 0;
        public int FriendScore = 0;
        public OperatIncrementFriendScore(int pcUid, int friendUid, int incrementScore)
        {
            this.pcUid = pcUid;
            this.friendUid = friendUid;
            this.incrementScore = incrementScore;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string frScoreKey1 = MakeKey(HashKeyConst.FriendScore, pcUid);
                redis.HashIncrement(frScoreKey1, friendUid, incrementScore);

                string frScoreKey2 = MakeKey(HashKeyConst.FriendScore, friendUid);
                redis.HashIncrement(frScoreKey2, pcUid, incrementScore);

                FriendScore = (int)redis.HashGet(frScoreKey1, friendUid);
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

    public class OperateGetFriendScore : AbstractRedisOperate
    {
        int pcUid;

        int friendUid = 0;
        public int FriendScore = 0;

        public OperateGetFriendScore(int pcUid, int friendUid)
        {
            this.pcUid = pcUid;
            this.friendUid = friendUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string frScoreKey1 = MakeKey(HashKeyConst.FriendScore, pcUid);
                FriendScore =(int) redis.HashGet(frScoreKey1, friendUid);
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

    public class OperateClearFriendScore : AbstractRedisOperate
    {
        int pcUid;

        int friendUid = 0;

        public OperateClearFriendScore(int pcUid, int friendUid)
        {
            this.pcUid = pcUid;
            this.friendUid = friendUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string frScoreKey1 = MakeKey(HashKeyConst.FriendScore, pcUid);
                redis.HashDeleteAsync(frScoreKey1, friendUid);

                string frScoreKey2 = MakeKey(HashKeyConst.FriendScore, friendUid);
                redis.HashDeleteAsync(frScoreKey2, pcUid);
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

    public class OperateGetFriendScoresByIds : AbstractRedisOperate
    {
        int pcUid;

        public Dictionary<RedisValue, RedisValue> FriendScores;

        public OperateGetFriendScoresByIds(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                FriendScores = new Dictionary<RedisValue, RedisValue>();

                string frScoreKey = MakeKey(HashKeyConst.FriendScore, pcUid);
                HashEntry[] friendScores = redis.HashGetAll(frScoreKey);
                FriendScores = friendScores.ToDictionary();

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
    /// 好友邀请列表
    /// </summary>
    public class OperateFriendInviteAdd : AbstractRedisOperate
    {
        int pcUid;
        int inviteUid;
        float nowTimestamp;
        public OperateFriendInviteAdd(int pcUid, int inviteUid, float nowTimestamp)
        {
            this.pcUid = pcUid;
            this.inviteUid = inviteUid;
            this.nowTimestamp = nowTimestamp;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //添加到好友邀请请求列表
                string key = MakeKey(ListKeyConst.FriendInviteList, pcUid);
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

    public class OperateFriendInvietDel : AbstractRedisOperate
    {
        int pcUid;
        int friendId;

        public OperateFriendInvietDel(int pcUid, int friendId)
        {
            this.pcUid = pcUid;
            this.friendId = friendId;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string key = MakeKey(ListKeyConst.FriendInviteList, pcUid);
                redis.ListRemoveAsync(key, friendId);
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

    public class OperateGetFriendInviteInfoList : AbstractRedisOperate
    {
        int pcUid;

        public Dictionary<int, FriendInfo> Characters;

        private int count;
        public OperateGetFriendInviteInfoList(int pcUid,int count)
        {
            this.pcUid = pcUid;
            this.count = count;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(ListKeyConst.FriendInviteList, pcUid);
                RedisValue[] entrys = redis.ListRange(key,0,count);
                redis.ListTrimAsync(key, 0, count);

                var batch = redis.CreateBatch();
                List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                foreach (var item in entrys)
                {
                    string pckey = MakeKey(HashKeyConst.PlayerInfo, item);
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


    public class OperateGetFriendInviteList : AbstractRedisOperate
    {
        int pcUid;

        public List<int> Characters;
        private int count;

        public OperateGetFriendInviteList(int pcUid,int count)
        {
            this.pcUid = pcUid;
            this.count = count;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(ListKeyConst.FriendInviteList, pcUid);
                RedisValue[] entrys = redis.ListRange(key,0,count);
                Characters = new List<int>();
                foreach (var item in entrys)
                {
                    Characters.Add((int)item);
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

    public class OperateClearFriendInviteList : AbstractRedisOperate
    {
        int pcUid;

        public OperateClearFriendInviteList(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(ListKeyConst.FriendInviteList, pcUid);
                redis.KeyDelete(key);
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
