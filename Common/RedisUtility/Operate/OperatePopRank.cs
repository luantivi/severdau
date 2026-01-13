using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    //public class OperateAddPop : AbstractRedisOperate
    //{
    //    public int pcUid;
    //    int score;
    //    public double HistoryScore;
    //    public double CurHighestScore;

    //    public OperateAddPop(int pcUid, int score)
    //    {
    //        this.pcUid = pcUid;
    //        this.score = score;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            double curScore =  redis.SortedSetIncrement(SortedSetKeyConst.PopRank, pcUid ,score);

    //            //维护hash值，当前pop值
    //            string charkey = MakeKey(HashKeyConst.CharacterInfo, pcUid);
    //            redis.HashSetAsync(charkey, HashField_Character.POPSCORE, curScore, When.Always, CommandFlags.FireAndForget);

    //            //维护hash值，当前历史最高pop值
    //            double historyScore = 0;
    //            RedisValue tempRV = redis.HashGet(charkey, HashField_Character.HIGHESTPOPSCORE);
    //            if (tempRV.IsNullOrEmpty)
    //            {
    //                historyScore = 0;
    //            }
    //            else
    //            {
    //                historyScore = (double)tempRV;
    //            }
    //            if (curScore > historyScore)
    //            {
    //                CurHighestScore = curScore;
    //                redis.HashSetAsync(charkey, HashField_Character.HIGHESTPOPSCORE, curScore, When.Always, CommandFlags.FireAndForget);
    //            }
    //            else
    //            {
    //                CurHighestScore = historyScore;
    //            }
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

    //public class OperateGetPopScore : AbstractRedisOperate
    //{
    //    int pcUid;
    //    public double? score;

    //    public OperateGetPopScore(int pcUid)
    //    {
    //        this.pcUid = pcUid;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            score = redis.SortedSetScore(SortedSetKeyConst.PopRank, pcUid);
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

    //public class OperateSetHighestPopScore : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int score;

    //    public OperateSetHighestPopScore(int pcUid, int score)
    //    {
    //        this.pcUid = pcUid;
    //        this.score = score;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());
    //            redis.HashSet(key, HashField_Character.HIGHESTPOPSCORE,score);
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

    //public class OperateLoadPopRank : AbstractRedisOperate
    //{
    //    int start;
    //    int stop;
    //    public SortedSetEntry[] ids = null;

    //    public OperateLoadPopRank(int start,int stop)
    //    {
    //        this.start = start;
    //        this.stop = stop;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            ids = redis.SortedSetRangeByRankWithScores(SortedSetKeyConst.PopRank,start,stop,Order.Descending);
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

    //public class PopRankPlayer
    //{
    //    public int Uid;
    //    public string Name;
    //    public int FaceIcon;
    //    public bool ShowFaceJpg;
    //    public int FaceFrame;
    //    public int Level;
    //    public int Pop;
    //    public string FamilyName = "tempName";
    //    public int Score;
    //    public int LadderLevel;
    //}


    //public class OperateGetRankPlayersInfo : AbstractRedisOperate
    //{
    //    int start;
    //    int stop;
    //    private RedisValue[] rankPlayerInfoHashFields = new RedisValue[]
    //    {
    //        HashField_Character.UID,
    //        HashField_Character.NAME,
    //        HashField_Character.FACEICON,
    //        HashField_Character.SHOWFACEJPG,
    //        HashField_Character.FACEFRAME,
    //        HashField_Character.LEVEL,
    //        HashField_Character.FAMILYNAME
    //    };
    //    public OperateGetRankPlayersInfo(int start, int stop)
    //    {
    //        this.start = start;
    //        this.stop = stop;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            SortedSetEntry[] ids = redis.SortedSetRangeByRankWithScores(RedisKeysConst.PopRank, start, stop, Order.Descending);
    //            IBatch batch = redis.CreateBatch();
    //            List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();

    //            foreach (var item in ids)
    //            {
    //                string key = MakeKey(RedisKeysConst.GameInfo, item.ToString());
    //                Task<RedisValue[]> task = batch.HashGetAsync(key, rankPlayerInfoHashFields);
    //                tasks.Add(task);
    //            }
    //            batch.Execute();
    //            var taskAll = Task.WhenAll(tasks);
    //            RedisValue[][] infos = taskAll.Result;
    //            List<PopRankPlayer> list = new List<PopRankPlayer>();
    //            for (int i = 0; i < ids.Length; i++)
    //            {
    //                if (infos[i][0].IsNullOrEmpty)
    //                {
    //                    continue;
    //                }
    //                PopRankPlayer character = new PopRankPlayer();
    //                character.Uid = (int)infos[i][0];
    //                character.Name = infos[i][1];
    //                character.FaceIcon = (int)infos[i][2];
    //                character.ShowFaceJpg = (bool)infos[i][3];
    //                character.FaceFrame = (int)infos[i][4];
    //                character.Level = (int)infos[i][5];
    //                character.FamilyName = infos[i][6];
    //                list.Add(character);
    //            }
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

    //public class OperateGetRankPlayersInfo : AbstractRedisOperate
    //{
    //    int start;
    //    int stop;

    //    public List<PopRankPlayer> List;

    //    private RedisValue[] rankPlayerInfoHashFields = new RedisValue[]
    //    {
    //        HashField_Character.UID,
    //        HashField_Character.NAME,
    //        HashField_Character.ICON,
    //        HashField_Character.SHOWDIYICON,
    //        HashField_Character.ICONFRAME,
    //        HashField_Character.LEVEL,
    //        HashField_Character.FAMILYNAME,
    //        HashField_Character.LADDERLEVEL,
    //    };
    //    public OperateGetRankPlayersInfo(int start, int stop)
    //    {
    //        this.start = start;
    //        this.stop = stop;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            SortedSetEntry[] setEntrys = redis.SortedSetRangeByRankWithScores(SortedSetKeyConst.PopRank, start, stop, Order.Descending);

    //            IBatch batch = redis.CreateBatch();
    //            List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();

    //            foreach (var item in setEntrys)
    //            {
    //                string key = MakeKey(HashKeyConst.CharacterInfo, item.Element);
    //                Task<RedisValue[]> task = batch.HashGetAsync(key, rankPlayerInfoHashFields);
    //                tasks.Add(task);
    //            }
    //            batch.Execute();
    //            var taskAll = Task.WhenAll(tasks);
    //            RedisValue[][] infos = taskAll.Result;
    //            List = new List<PopRankPlayer>();

    //            for (int i = 0; i < setEntrys.Length; i++)
    //            {
    //                if (infos[i][0].IsNullOrEmpty)
    //                {
    //                    continue;
    //                }
    //                PopRankPlayer character = new PopRankPlayer();
    //                character.Uid = (int)infos[i][0];
    //                character.Name = infos[i][1];
    //                character.FaceIcon = (int)infos[i][2];
    //                character.ShowFaceJpg = (bool)infos[i][3];
    //                character.FaceFrame = (int)infos[i][4];
    //                character.Level = (int)infos[i][5];
    //                character.FamilyName = infos[i][6];
    //                character.Score =(int) setEntrys[i].Score;
    //                character.LadderLevel = (int)infos[i][7];
    //                List.Add(character);
    //            }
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

    //public class OperateClearPopRank: AbstractRedisOperate
    //{
    //    public OperateClearPopRank()
    //    {
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            redis.SortedSetRemoveRangeByRank(SortedSetKeyConst.PopRank,0,-1);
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
}
