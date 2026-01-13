using CommonUtility;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{

    public class AbsorbInfo
    {
        public int Uid = 0;
        public int EquipHeroId = 0;
        public DateTime AbsorbFinishTime = DateTime.MinValue;
        public List<int> AbsorbHelpList = new List<int>();

        public ulong OldSoulRingUid = 0;
        public ulong NewSoulRingUid = 0;

        public static RedisValue[] absorbInfoHashField = new RedisValue[]
         {
            HashField_SoulRing.UID,
            HashField_SoulRing.EQUIPHEROUID,
            HashField_SoulRing.ABSORBFINISHTIME,
            HashField_SoulRing.ABSORBHELPLIST,
            HashField_SoulRing.OLDSOULRINGUID,
            HashField_SoulRing.NEWSOULRINGUID,
        };

        public bool SetInfo(RedisValue[] info)
        {
            this.Uid = (int)info[0];
            this.EquipHeroId = (int)info[1];
            if (info[2] == 0)
            {

            }
            else
            {
                this.AbsorbFinishTime = Timestamp.TimeStampToDateTime((int)info[2]);
            }
            string strList = info[3];
            string[] arr = strList.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
            AbsorbHelpList.Clear();
            foreach (var item in arr)
            {
                AbsorbHelpList.Add(item.ToInt());
            }
            this.OldSoulRingUid = ulong.Parse(info[4]);
            this.NewSoulRingUid = ulong.Parse(info[5]);

            return true;
        }
    }


    public class OperateUpdateSoulRingAbsorbInfo : AbstractRedisOperate
    {
        int pcUid;
        int heroId;
        ulong newSoulRingUid;
        ulong oldSoulRingUid;
        int abFinishTime;
        List<int> helpList;

        public OperateUpdateSoulRingAbsorbInfo(int pcUid, int heroId, ulong newSoulRingUid, int abFinishTime = 0, ulong oldSoulRingUid = 0, List<int> helpList = null)
        {
            this.pcUid = pcUid;
            this.heroId = heroId;
            this.newSoulRingUid = newSoulRingUid;
            this.oldSoulRingUid = oldSoulRingUid;
            this.abFinishTime = abFinishTime;
            this.helpList = helpList;
        }
        public override bool Execute()
        {
            try
            {
                var db = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string absorbKey = MakeKey(HashKeyConst.Absorb, pcUid, heroId);

                db.HashSet(absorbKey, HashField_SoulRing.UID, pcUid);
                db.HashSet(absorbKey, HashField_SoulRing.EQUIPHEROUID, heroId);
                db.HashSet(absorbKey, HashField_SoulRing.NEWSOULRINGUID, newSoulRingUid.ToString());
                db.HashSet(absorbKey, HashField_SoulRing.OLDSOULRINGUID, oldSoulRingUid.ToString());
                db.HashSet(absorbKey, HashField_SoulRing.ABSORBFINISHTIME, abFinishTime);
                string strIds = string.Empty;
                if (helpList == null)
                {
                }
                else
                {
                    foreach (var id in helpList)
                    {
                        strIds += $"{id}|";
                    }
                }

                db.HashSet(absorbKey, HashField_SoulRing.ABSORBHELPLIST, strIds);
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

    public class OperateGetSoulRingAbsorbInfo : AbstractRedisOperate
    {
        int pcUid;
        int heroId;

        public AbsorbInfo Info;

        public OperateGetSoulRingAbsorbInfo(int pcUid, int heroId)
        {
            this.pcUid = pcUid;
            this.heroId = heroId;
        }

        public override bool Execute()
        {
            try
            {
                var db = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string absorbKey = MakeKey(HashKeyConst.Absorb, pcUid, heroId);
                RedisValue[] info = db.HashGet(absorbKey, AbsorbInfo.absorbInfoHashField);
                if (info[0].IsNullOrEmpty)
                {
                    m_result = -1;
                    return false;
                }

                Info = new AbsorbInfo();
                Info.Uid = pcUid;
                Info.SetInfo(info);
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

    public class OperateGetSoulRingAbsorbInfoList : AbstractRedisOperate
    {
        int pcUid;
        List<int> heroIds;

        public Dictionary<int,AbsorbInfo> Infos;

        public OperateGetSoulRingAbsorbInfoList(int pcUid, List<int> heroIds)
        {
            this.pcUid = pcUid;
            this.heroIds = heroIds;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var batch = redis.CreateBatch();

                List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                foreach (var id in heroIds)
                {
                    string key = MakeKey(HashKeyConst.Absorb, pcUid, id);
                    Task<RedisValue[]> task = batch.HashGetAsync(key, AbsorbInfo.absorbInfoHashField);
                    tasks.Add(task);
                }

                batch.Execute();
                var taskAll = Task.WhenAll(tasks);
                taskAll.Wait();
                RedisValue[][] infos = taskAll.Result;

                Infos = new Dictionary<int, AbsorbInfo>();

                for (int i = 0; i < infos.GetLength(0); i++)
                {
                    AbsorbInfo abInfo = new AbsorbInfo();
                    if (infos[i][0].IsNullOrEmpty)
                    {
                        //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的，这里第一个数据选择为uid) 
                        continue;
                    }
                    else
                    {
                        abInfo.Uid = pcUid;
                        if (abInfo.SetInfo(infos[i]))
                        {
                            if (!Infos.ContainsKey(abInfo.EquipHeroId))
                            {
                                Infos.Add(abInfo.EquipHeroId,abInfo);
                            }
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


    public class OperateGetAbsorbFriendInfoListByIds : AbstractRedisOperate
    {
        int pcUid;
        IEnumerable<RedisValue> Ids;

        public Dictionary<int, FriendInfo> Characters;

        public OperateGetAbsorbFriendInfoListByIds(int pcUid, IEnumerable<RedisValue> ids)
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

                //友好度key
                string frScoreKey1 = MakeKey(HashKeyConst.FriendScore, pcUid);

                Characters = new Dictionary<int, FriendInfo>();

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
