using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    //public class GeographyPosition
    //{
    //    public double Longitude = 0;
    //    public double Latitude = 0;
    //}

    //public class OperateUpdateGeography : AbstractRedisOperate
    //{
    //    int pcUid;
    //    double longitude;
    //    double latitude;
    //    string geohash;
    //    string oldGeohash;
    //    public OperateUpdateGeography(int pcUid, double longitude, double latitude, string geohash,string oldGeohash)
    //    {
    //        this.pcUid = pcUid;
    //        this.longitude = longitude;
    //        this.latitude = latitude;
    //        this.geohash = geohash;
    //        this.oldGeohash = oldGeohash;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            string strPoistionKey = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());
    //            HashEntry longitudeHF = new HashEntry(HashField_Character.LONGITUDE, longitude.ToString("F4"));
    //            HashEntry latitudeHF = new HashEntry(HashField_Character.LATITUDE, latitude.ToString("F4"));
    //            HashEntry geohashHF = new HashEntry(HashField_Character.GEOHASHSTR, geohash);
    //            HashEntry[] hashFields = new HashEntry[] { longitudeHF, latitudeHF, geohashHF };

    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

    //            var batch = redis.CreateBatch();
    //            batch.HashSetAsync(strPoistionKey, hashFields, CommandFlags.FireAndForget);

    //            //需要删除strOldGeographyKey区域内 uid
    //            string strOldGeographyKey = MakeKey(SetKeyConst.GeoHash, oldGeohash);
    //            batch.SetRemoveAsync(strOldGeographyKey, pcUid, CommandFlags.FireAndForget);
    //            //并添加uid到新的GeographyKey
    //            string strGeographyKey = MakeKey(SetKeyConst.GeoHash, geohash);
    //            batch.SetAddAsync(strGeographyKey, pcUid, CommandFlags.FireAndForget);

    //            batch.Execute();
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

    //public class OperateSetGeography : AbstractRedisOperate
    //{
    //    int pcUid;
    //    double longitude;
    //    double latitude;

    //    public OperateSetGeography(int pcUid, double longitude, double latitude)
    //    {
    //        this.pcUid = pcUid;
    //        this.longitude = longitude;
    //        this.latitude = latitude;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

    //            HashEntry longitudeHF = new HashEntry(HashField_Character.LONGITUDE, longitude.ToString("F4"));
    //            HashEntry latitudeHF = new HashEntry(HashField_Character.LATITUDE, latitude.ToString("F4"));
    //            HashEntry[] hashFields = new HashEntry[] { longitudeHF, latitudeHF };
    //            string strPoistionKey = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());
    //            redis.HashSetAsync(strPoistionKey, hashFields);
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

    //class OperateGetGeography : AbstractRedisOperate
    //{
    //    int pcUid;
    //    Dictionary<int, BlackListInfo> characters;

    //    private RedisValue[] geoHashFields = new RedisValue[]
    //    {
    //        HashField_Character.LONGITUDE,
    //        HashField_Character.LATITUDE,
    //    };
    //    public OperateGetGeography(int pcUid)
    //    {
    //        this.pcUid = pcUid;
    //        characters = new Dictionary<int, BlackListInfo>();
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

    //            string pckey = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            RedisValue [] result = redis.HashGet(pckey, geoHashFields);

    //            GeographyPosition geography = new GeographyPosition();
    //            if (result == null || result.Length == 0)
    //            {
    //                geography = null;
    //            }
    //            else
    //            {
    //                RedisValue[] redisValue = result;
    //                if (redisValue.Length ==2)
    //                {
    //                    geography.Longitude = double.Parse(redisValue[0]);
    //                    geography.Latitude = double.Parse(redisValue[1]);
    //                }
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

    //public class OperateGetGeoHashIds: AbstractRedisOperate
    //{
    //    string geoHash;
    //    long count;
    //    public List<RedisValue> Ids;

    //    int pcUid=0;
    //    List<int> black = new List<int>();
    //    List<int> friend=new List<int>();

    //    public OperateGetGeoHashIds(int uid, string geoHash, long count, List<int> black, List<int> friend)
    //    {
    //        this.geoHash = geoHash;
    //        this.count = count;
    //        this.pcUid = uid;
    //        this.black = black;
    //        this.friend = friend;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(SetKeyConst.GeoHash, geoHash);
    //            Ids = new List<RedisValue>();
    //            RecommendRand(redis, key);

    //            if (Ids.Count < count)
    //            {
    //                RecommendRand(redis,key);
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

    //    private void RecommendRand(IDatabase redis, string key)
    //    {
    //        RedisValue[] list = redis.SetRandomMembers(key, count * 2);
    //        foreach (var item in list)
    //        {
    //            if (item.IsNullOrEmpty)
    //            {
    //                continue;
    //            }
    //            int id = (int)item;
    //            if (pcUid == id || black.Contains(id) || friend.Contains(id))
    //            {
    //            }
    //            else
    //            {
    //                if (!Ids.Contains(item))
    //                {
    //                    Ids.Add(item);
    //                }
    //            }
    //            if (Ids.Count >= count)
    //            {
    //                break;
    //            }
    //        }
    //    }
    //}

}
