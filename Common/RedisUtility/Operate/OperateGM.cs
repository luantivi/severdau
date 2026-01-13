using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility.Operate
{
    //public class OperateGMCharacter : AbstractRedisOperate
    //{
    //    int pcUid;
    //    public bool Online;
    //    public int HeroCount;
    //    public int SkinCount;
    //    public int FashionCount;

    //    private RedisValue[] hashFields = new RedisValue[]
    //     {
    //        HashField_Character.ISONLINE,
    //        HashField_Character.HEROCOUNT,
    //        HashField_Character.SKINCOUNT,
    //        HashField_Character.FASHIONCOUNT,
    //     };

    //    public OperateGMCharacter(int pcUid)
    //    {
    //        this.pcUid = pcUid;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string pckey = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());
    //            RedisValue[] info = redis.HashGet(pckey, hashFields);
    //            if (info[0].IsNullOrEmpty)
    //            {
    //                m_result = -1;
    //                return false;
    //            }
    //            else
    //            {
    //                Online = (bool)info[0];
    //                HeroCount = (int)info[1];
    //                SkinCount = (int)info[2];
    //                FashionCount = (int)info[3];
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
