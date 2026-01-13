using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateUpdateRadioAllRank : AbstractRedisOperate
    {
        int anchorId;
        ulong addScore;
        public OperateUpdateRadioAllRank(int anchorId, ulong addScore)
        {
            this.anchorId = anchorId;
            this.addScore = addScore;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SortedSetKeyConst.RadioAllList);
                redis.SortedSetIncrement(key, anchorId, addScore);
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

    public class OperateUpdateRadioContributionRank : AbstractRedisOperate
    {
        int pcUid;
        ulong addScore;
        public OperateUpdateRadioContributionRank(int pcUid, ulong addScore)
        {
            this.pcUid = pcUid;
            this.addScore = addScore;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SortedSetKeyConst.RadioAllContributionList);
                redis.SortedSetIncrement(key, pcUid, addScore);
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

    public class OperateUpdateRadioAnchorRank : AbstractRedisOperate
    {
        int pcUid;
        int anchorId;
        ulong addScore;
        public OperateUpdateRadioAnchorRank(int pcUid, int anchorId, ulong addScore)
        {
            this.pcUid = pcUid;
            this.anchorId = anchorId;
            this.addScore = addScore;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SortedSetKeyConst.RadioAnchorList, anchorId.ToString());
                redis.SortedSetIncrement(key, pcUid, addScore);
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

    public class OperateGetRadioAllRankInfos : AbstractRedisOperate
    {
        public Dictionary<int, ulong> List;

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SortedSetKeyConst.RadioAllList);
                SortedSetEntry[] setEntrys = redis.SortedSetRangeByRankWithScores(key, 0, -1, Order.Descending);

                List = new Dictionary<int, ulong>();
                foreach (var item in setEntrys)
                {
                    if (item.Element.IsNullOrEmpty)
                    {
                        continue;
                    }
                    int Uid = (int)item.Element;
                    ulong Score = (ulong)item.Score;
                    List.Add(Uid, Score);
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

    public class OperateGetRadioContributionRankInfos : AbstractRedisOperate
    {
        public Dictionary<int, ulong> List;

        int start;
        int stop;

        public OperateGetRadioContributionRankInfos(int start, int stop)
        {
            this.start = start;
            this.stop = stop;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SortedSetKeyConst.RadioAllContributionList);
                SortedSetEntry[] setEntrys = redis.SortedSetRangeByRankWithScores(key, start, stop, Order.Descending);

                List = new Dictionary<int, ulong>();
                foreach (var item in setEntrys)
                {
                    if (item.Element.IsNullOrEmpty)
                    {
                        continue;
                    }
                    int Uid = (int)item.Element;
                    ulong Score = (ulong)item.Score;
                    List.Add(Uid, Score);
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

    public class OperateGetRadioAnchorRankInfos : AbstractRedisOperate
    {
        public Dictionary<int, ulong> List;
        public ulong score;
        public int rank;

        int anchorId;
        int start;
        int stop;
        int pcUid;
        public OperateGetRadioAnchorRankInfos(int anchorId, int start, int stop, int pcUid)
        {
            this.anchorId = anchorId;
            this.start = start;
            this.stop = stop;
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(SortedSetKeyConst.RadioAnchorList, anchorId.ToString());
                SortedSetEntry[] setEntrys = redis.SortedSetRangeByRankWithScores(key, start, stop, Order.Descending);

                List = new Dictionary<int, ulong>();
                foreach (var item in setEntrys)
                {
                    if (item.Element.IsNullOrEmpty)
                    {
                        continue;
                    }
                    int Uid = (int)item.Element;
                    ulong Score = (ulong)item.Score;
                    List.Add(Uid, Score);
                }

                if (!List.ContainsKey(pcUid))
                {
                    double? tempScore = redis.SortedSetScore(key, pcUid);
                    if (tempScore == null)
                    {
                        score = 0;
                    }
                    else
                    {
                        score = (ulong)tempScore;
                    }

                    //long? tempRank = redis.SortedSetRank(key, pcUid);
                    //if (tempRank == null)
                    //{
                    //    rank = 0;
                    //}
                    //else
                    //{
                    //    rank = (int)tempRank;
                    //}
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
