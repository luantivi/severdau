using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public struct HashField_SoulRing
    {
        //hashFields 
        public const string UID = "Uid";
        public const string EQUIPHEROUID = "EquipHeroUid";
        public const string ABSORBFINISHTIME = "AbsorbFinishTime";
        public const string ABSORBHELPLIST = "AbsorbHelpList";
        public const string OLDSOULRINGUID = "OldSoulRingUid"; 
        public const string NEWSOULRINGUID = "NewSoulRingUid";
    }
}
