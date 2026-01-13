using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateCampBattleAnnoucementAdd : AbstractRedisOperate
    {
        int serverId;
        string strMsg;

        public OperateCampBattleAnnoucementAdd(int serverId, string strMsg)
        {
            this.serverId = serverId;
            this.strMsg = strMsg;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //添加到好友列表
                string key = MakeKey(ListKeyConst.CampBattleAnnouncementList, serverId);

                redis.ListLeftPush(key, strMsg);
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

    //public class OperateCampBattleAnnoucementClear : AbstractRedisOperate
    //{
    //    int serverId;

    //    public OperateCampBattleAnnoucementClear(int serverId)
    //    {
    //        this.serverId = serverId;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

    //            string pckey = MakeKey(ListKeyConst.CampBattleAnnouncementList, serverId);
    //            redis.ListTrim(pckey, 0,30);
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


    public class OperateCampBattleAnnoucementList : AbstractRedisOperate
    {
        int serverId;
        int count;

        public RedisValue[] CampBattleAnnoucementList;

        public OperateCampBattleAnnoucementList(int serverId,int count)
        {
            this.serverId = serverId;
            this.count = count;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(ListKeyConst.CampBattleAnnouncementList, serverId);
                CampBattleAnnoucementList = redis.ListRange(key,0, count);
                redis.ListTrimAsync(key, 0, count);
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
