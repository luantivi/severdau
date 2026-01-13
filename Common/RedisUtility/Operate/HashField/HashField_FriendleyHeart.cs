using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public struct HashField_FriendleyHeart
    {
        //hashFields 
        public const string UID = "Uid";
        public const string TAKECOUNT = "TakeCount";
        public const string TAKELASTFRESHTIME = "TakeLastFreshTime";
        public const string GIVECOUNT = "GiveCount";
        public const string GIVELASTFRESHTIME = "GiveLastFreshTime";
        public const string TIMINIGLASTFRESHTIME = "TiminigLastFreshTime";
    }
}
