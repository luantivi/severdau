using System;

namespace RedisUtility
{
    public class OperateHuntingResearch : AbstractRedisOperate
    {
        int pcUid, research;

        public OperateHuntingResearch(int pcUid, int huntingResearch)
        {
            this.pcUid = pcUid;
            this.research = huntingResearch;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid);
                redis.HashSet(key, HashField_Character.RESEARCH, research);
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

    //--------------------------------------------优雅的分割线------------------------------------------------------------------




}
