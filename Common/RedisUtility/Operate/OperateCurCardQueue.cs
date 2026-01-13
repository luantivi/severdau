using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    //public class OperateAddHeroQueue : AbstractRedisOperate
    //{
    //    int pcUid;
    //    MemoryStream content;
    //    string curQueueName;

    //    public OperateAddHeroQueue(int pcUid,string curQueueName, MemoryStream content)
    //    {
    //        this.pcUid = pcUid;
    //        this.curQueueName = curQueueName;
    //        this.content = content;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            byte[] arr = content.ToArray();
    //            string info = Convert.ToBase64String(arr);
    //            string Key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());
    //            redis.HashSetAsync(Key, HashField_Character.CURQUEUEHERO, info);
    //            redis.HashSetAsync(Key, HashField_Character.CURQUEUE, curQueueName);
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

    //public class OperateAddSkillQueue : AbstractRedisOperate
    //{
    //    int pcUid;
    //    MemoryStream content;

    //    public OperateAddSkillQueue(int pcUid, MemoryStream content)
    //    {
    //        this.pcUid = pcUid;
    //        this.content = content;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            byte[] arr = content.ToArray();
    //            string info = Convert.ToBase64String(arr);
    //            string Key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());
    //            redis.HashSetAsync(Key, HashField_Character.CURQUEUESKILL, info);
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

    //public class CurQueuesInfo
    //{
    //    public string CurQueueHero;
    //    public string CurQueueSkill;
    //}

    //public class OperateGetCurQueue : AbstractRedisOperate
    //{
    //    int pcUid;
    //    public CurQueuesInfo infos=null;

    //    private RedisValue[] curQueueHashFields = new RedisValue[]
    //     {
    //        HashField_Character.CURQUEUEHERO,
    //        HashField_Character.CURQUEUESKILL,
    //     };

    //    public OperateGetCurQueue(int pcUid)
    //    {
    //        this.pcUid = pcUid;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string pckey = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());
    //            RedisValue[] info = redis.HashGet(pckey, curQueueHashFields);
    //            if (info[0].IsNullOrEmpty)
    //            {
    //                m_result = -1;
    //                return false;
    //            }
    //            else
    //            {
    //                infos = new CurQueuesInfo();
    //                infos.CurQueueHero = info[0];
    //                infos.CurQueueSkill = info[1];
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
}
