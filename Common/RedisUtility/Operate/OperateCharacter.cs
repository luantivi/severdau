using CommonUtility;
using DataProperty;
using ServerModels;
using ServerShared;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateSetFaceFrame : AbstractRedisOperate
    {
        int pcUid;
        int faceFrameId;
        public OperateSetFaceFrame(int pcUid, int faceFrameId)
        {
            this.pcUid = pcUid;
            this.faceFrameId = faceFrameId;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());
                bool b = redis.HashSet(key, HashField_Character.ICONFRAME, faceFrameId);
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

    //public class OperateSetChatFrame : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int chatFrameId;
    //    public OperateSetChatFrame(int pcUid, int chatFrameId)
    //    {
    //        this.pcUid = pcUid;
    //        this.chatFrameId = chatFrameId;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());
    //            bool b = redis.HashSet(key, HashField_Character.CHATFRAME, chatFrameId);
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

    //public class OperateSetFashion : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int fashionId;
    //    bool isEquip;

    //    public OperateSetFashion(int pcUid, int fashionId,bool isEquip)
    //    {
    //        this.pcUid = pcUid;
    //        this.fashionId = fashionId;
    //        this.isEquip = isEquip;

    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());
               
    //            Data itemData = BagLibrary.GetFashionModelData(fashionId);
    //            if (itemData == null)
    //            {
    //                m_result = -1;
    //                return false;
    //            }
    //            else
    //            {
    //                int type = itemData.GetInt("SonType");
    //                string hashField = string.Empty;
    //                switch ((FashionType)type)
    //                {
    //                    case FashionType.Weapon:
    //                        hashField = HashField_Character.WEAPON;
    //                        break;
    //                    case FashionType.Head:
    //                        hashField = HashField_Character.HEAD;
    //                        break;
    //                    case FashionType.Face:
    //                        hashField = HashField_Character.FACE;
    //                        break;
    //                    case FashionType.Clothes:
    //                        hashField = HashField_Character.CLOTHES;
    //                        break;
    //                    case FashionType.Back:
    //                        hashField = HashField_Character.BACK;
    //                        break;
    //                    default:
    //                        break;
    //                }

    //                if (hashField == string.Empty)
    //                {
    //                    m_result = -1;
    //                    return false;
    //                }
    //                else
    //                {
    //                    int tempId = 0;
    //                    if (isEquip)
    //                    {
    //                        tempId = fashionId;
    //                    }
    //                    else
    //                    {
    //                    }
    //                    bool b = redis.HashSet(key, hashField, tempId);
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

    public class OperateSetFaceIcon : AbstractRedisOperate
    {
        int pcUid;
        int faceIcon;
        bool showFaceJpg;
        public OperateSetFaceIcon(int pcUid, int faceIcon, bool showFaceJpg)
        {
            this.pcUid = pcUid;
            this.faceIcon = faceIcon;
            this.showFaceJpg = showFaceJpg;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());
                if (showFaceJpg)
                {
                    redis.HashSet(key, HashField_Character.SHOWDIYICON, showFaceJpg);
                }
                else
                {
                    HashEntry faceIconHash = new HashEntry(HashField_Character.ICON, faceIcon);
                    HashEntry showFaceJpcHash = new HashEntry(HashField_Character.SHOWDIYICON, showFaceJpg);
                    HashEntry[] hashFields = new HashEntry[] { faceIconHash, showFaceJpcHash };
                    redis.HashSet(key, hashFields, CommandFlags.FireAndForget);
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

    public class OperateSetGodType : AbstractRedisOperate
    {
        int pcUid;
        int godType;
        public OperateSetGodType(int pcUid, int godType)
        {
            this.pcUid = pcUid;
            this.godType = godType;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());
                redis.HashSet(key, HashField_Character.GODTYPE, godType);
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

    public class OperateSetHeroGod : AbstractRedisOperate
    {
        int pcUid;
        string godInfo;
        public OperateSetHeroGod(int pcUid, string godInfo)
        {
            this.pcUid = pcUid;
            this.godInfo = godInfo;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());
                redis.HashSet(key, HashField_Character.HEROGOD, godInfo);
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

    //public class OperateSetVoice : AbstractRedisOperate
    //{
    //    int pcUid;
    //    bool showVoice;
    //    public OperateSetVoice(int pcUid, bool showVoice)
    //    {
    //        this.pcUid = pcUid;
    //        this.showVoice = showVoice;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            redis.HashSet(key, HashField_Character.SHOWVOICE, showVoice);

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

    public class OperateSetName : AbstractRedisOperate
    {
        int pcUid;
        string name;
        public OperateSetName(int pcUid, string name)
        {
            this.pcUid = pcUid;
            this.name = name;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());

                redis.HashSet(key, HashField_Character.NAME, name);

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

    public class OperateUpdateHeroId : AbstractRedisOperate
    {
        int pcUid;
        int heroId;
        public OperateUpdateHeroId(int pcUid, int heroId)
        {
            this.pcUid = pcUid;
            this.heroId = heroId;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());

                redis.HashSet(key, HashField_Character.HEROID, heroId);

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

    //public class OperateSetSignature : AbstractRedisOperate
    //{
    //    int pcUid;
    //    string signature;
    //    public OperateSetSignature(int pcUid, string signature)
    //    {
    //        this.pcUid = pcUid;
    //        this.signature = signature;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            redis.HashSet(key, HashField_Character.SIGNATURE, signature);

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

    //public class SocialNumModel
    //{
    //    public string WNum=string.Empty;
    //    public string QNum =string.Empty;
    //    public int InfoShowType=0;
    //}

    //public class OperateGetSocialNum : AbstractRedisOperate
    //{
    //    int pcUid;
    //    public SocialNumModel info = null;

    //    RedisValue[] hashFields = new RedisValue[]
    //    {
    //        HashField_Character.INFOSHOWTYPE, HashField_Character.QNUM, HashField_Character.WNUM
    //    };

    //    public OperateGetSocialNum(int pcUid)
    //    {
    //        this.pcUid = pcUid;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());
    //            RedisValue [] r =  redis.HashGet(key, hashFields);
    //            if (r[0].IsNullOrEmpty)
    //            {
    //                m_result = -1;
    //                return false;
    //            }
    //            else
    //            {
    //                if (r.Length== hashFields.Length)
    //                {
    //                    info = new SocialNumModel();
    //                    info.InfoShowType = (int)r[0];
    //                    info.QNum = r[1];
    //                    info.WNum = r[2];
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

    //public class OperateSetSocialNum : AbstractRedisOperate
    //{
    //    int pcUid;
    //    string wNum;
    //    string qNum;
    //    int showType;

    //    public OperateSetSocialNum(int pcUid, string wNum, string qNum, int showType)
    //    {
    //        this.pcUid = pcUid;
    //        this.wNum = wNum;
    //        this.qNum = qNum;
    //        this.showType = showType;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            HashEntry wNumHash = new HashEntry(HashField_Character.WNUM, wNum);
    //            HashEntry qNumHash = new HashEntry(HashField_Character.QNUM, qNum);
    //            HashEntry showTypeHash = new HashEntry(HashField_Character.INFOSHOWTYPE, showType);
    //            HashEntry[] hashFields = new HashEntry[] { wNumHash, qNumHash, showTypeHash };

    //            redis.HashSet(key, hashFields);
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

    public class OperateSetSpaceSex : AbstractRedisOperate
    {
        int pcUid;
        int spaceSex;

        public OperateSetSpaceSex(int pcUid, int spaceSex)
        {
            this.pcUid = pcUid;
            this.spaceSex = spaceSex;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());

                redis.HashSet(key, HashField_Character.SEX,spaceSex);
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

    //public class OperateSetBrithday : AbstractRedisOperate
    //{
    //    int pcUid;
    //    string birthday;

    //    public OperateSetBrithday(int pcUid, string birthday)
    //    {
    //        this.pcUid = pcUid;
    //        this.birthday = birthday;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            redis.HashSet(key, HashField_Character.BRITHDAY, birthday);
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

    public class OperateSetCurTitle : AbstractRedisOperate
    {
        int pcUid;
        int curTitle;

        public OperateSetCurTitle(int pcUid, int curTitle)
        {
            this.pcUid = pcUid;
            this.curTitle = curTitle;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());

                redis.HashSet(key, HashField_Character.CURTITLE, curTitle);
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

    public class OperateUpdateLevel : AbstractRedisOperate
    {
        int pcUid;
        int level;

        public OperateUpdateLevel(int pcUid, int level)
        {
            this.pcUid = pcUid;
            this.level = level;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());

                redis.HashSet(key, HashField_Character.LEVEL, level);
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

    //public class OperateUpdatePVELevel : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int pveLevel;

    //    public OperateUpdatePVELevel(int pcUid, int pveLevel)
    //    {
    //        this.pcUid = pcUid;
    //        this.pveLevel = pveLevel;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            redis.HashSet(key, HashField_Character.PVELEVEL, pveLevel);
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

    //public class OperateUpdateExp : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int exp;

    //    public OperateUpdateExp(int pcUid, int exp)
    //    {
    //        this.pcUid = pcUid;
    //        this.exp = exp;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            redis.HashSet(key, HashField_Character.EXP, exp);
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


    //public class OperateUpdateLadderScore : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int ladderScore;

    //    public OperateUpdateLadderScore(int pcUid, int ladderScore)
    //    {
    //        this.pcUid = pcUid;
    //        this.ladderScore = ladderScore;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            redis.HashSet(key, HashField_Character.LADDERSCORE, ladderScore);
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

    public class OperateUpdateLadderLevel : AbstractRedisOperate
    {
        int pcUid;
        int ladderLevel;

        public OperateUpdateLadderLevel(int pcUid, int ladderLevel)
        {
            this.pcUid = pcUid;
            this.ladderLevel = ladderLevel;
        }
        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());

                redis.HashSet(key, HashField_Character.ARENALEVEL, ladderLevel);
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

    //public class OperateUpdateLadderHistoryMaxScore : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int ladderScore;

    //    public OperateUpdateLadderHistoryMaxScore(int pcUid, int ladderScore)
    //    {
    //        this.pcUid = pcUid;
    //        this.ladderScore = ladderScore;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            redis.HashSet(key, HashField_Character.LADDERHISTORYMAXSCORE, ladderScore);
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

    //public class OperateUpdatLadderTotalWinNum : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int num;

    //    public OperateUpdatLadderTotalWinNum(int pcUid, int num)
    //    {
    //        this.pcUid = pcUid;
    //        this.num = num;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            redis.HashSet(key, HashField_Character.LADDERTOTALWINNUM, num);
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

    //public class OperateIncrementSkinCount : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int num;

    //    public OperateIncrementSkinCount(int pcUid, int num=1)
    //    {
    //        this.pcUid = pcUid;
    //        this.num = num;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            redis.HashIncrement(key, HashField_Character.SKINCOUNT, num, CommandFlags.FireAndForget);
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

    //public class OperateDecrementSkinCount : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int num;

    //    public OperateDecrementSkinCount(int pcUid, int num = 1)
    //    {
    //        this.pcUid = pcUid;
    //        this.num = num;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            redis.HashDecrement(key, HashField_Character.SKINCOUNT, num, CommandFlags.FireAndForget);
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

    //public class OperateIncrementCharFashionCount : AbstractRedisOperate
    //{
    //    int PcUid;
    //    int count;

    //    public OperateIncrementCharFashionCount(int pcUid, int count = 1)
    //    {
    //        PcUid = pcUid;
    //        this.count = count;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, PcUid.ToString());
    //            redis.HashIncrement(key, HashField_Character.FASHIONCOUNT, count, CommandFlags.FireAndForget);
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

    //public class OperateDecrementCharFashionCount : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int num;

    //    public OperateDecrementCharFashionCount(int pcUid, int num = 1)
    //    {
    //        this.pcUid = pcUid;
    //        this.num = num;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            redis.HashDecrement(key, HashField_Character.FASHIONCOUNT, num, CommandFlags.FireAndForget);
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

    public class OperateRecommendPlayersNew : AbstractRedisOperate
    {
        int mainId;
        int count = 10;
        public HashSet<RedisValue> Ids;
        int pcUid = 0;
        List<int> black = new List<int>();
        List<int> friend = new List<int>();
        int level = 0;
        int levelMax = 0;
        int levelMin = 0;
        int levelDelta = 10;
        //右侧显示最多12条玩家信息
        //A、已在玩家好友列表中的玩家不会被推荐
        //B、双方存在黑名单关系的玩家不会被推荐
        //C、离线玩家不会被推荐

        //1、先推荐±10级内，若超过10个可推荐的玩家，则按顺序选取10名玩家进行推荐
        //2、若可推荐的数量≤10个时，则扩大等级范围，直到补满10个推荐位
        //3、可推荐的玩家等级范围限定在【5，100】之间，上下限值可配置


        public OperateRecommendPlayersNew(int pcUid,int mainId, int count, List<int> black, List<int> friend, int level,int levelMax,int levelMin,int levelDelta =10)
        {
            this.count = count;
            this.pcUid = pcUid;
            this.black = black;
            this.friend = friend;
            this.level = level;
            this.mainId = mainId;
            this.levelMax = levelMax;
            this.levelMin = levelMin;
            this.levelDelta = levelDelta;
        }

        public override bool Execute()
        {
            try
            {
                Ids = new HashSet<RedisValue>();
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                int start = Math.Max(level - levelDelta, levelMin);
                int stop = Math.Max(level + levelDelta, levelMax);

                string key = MakeKey(SortedSetKeyConst.OnlineLevelSort, mainId);
                RedisValue[] values = redis.SortedSetRangeByScore(key, start, stop);

                if (values.Length > count)
                {
                    List<RedisValue> list = values.ToList();
                    int idsCount = RecommendRand(list);
                    if (idsCount < count)
                    {
                        idsCount = RecommendRand(list);
                    }
                }
                else
                {
                    foreach (var item in values)
                    {
                        if (item.IsNullOrEmpty)
                        {
                            continue;
                        }
                        int id = (int)item;
                        if (pcUid == id || black.Contains(id) || friend.Contains(id))
                        {
                        }
                        else
                        {
                            Ids.Add(item);
                        }
                    }

                    RedisValue[] values1 = redis.SortedSetRangeByScore(key, levelMin, levelMax);

                    if (values1.Length > count - values.Length)
                    {
                        List<RedisValue> list = values1.ToList();
                        int idsCount = RecommendRand(list);
                        if (idsCount < count - values.Length)
                        {
                            idsCount = RecommendRand(list);
                        }
                    }
                    else
                    {
                        foreach (var item in values1)
                        {
                            if (item.IsNullOrEmpty)
                            {
                                continue;
                            }
                            int id = (int)item;
                            if (pcUid == id || black.Contains(id) || friend.Contains(id))
                            {
                            }
                            else
                            {
                                Ids.Add(item);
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

        private int RecommendRand(List<RedisValue> list)
        {
            for (int i = 0; i < count; i++)
            {
                if (list.Count == 0)
                {
                    break;
                }
                int k = NewRAND.Next(0, list.Count - 1);
                if (!list[k].IsNullOrEmpty)
                {
                    int id = (int)list[k];
                    if (pcUid == id || black.Contains(id) || friend.Contains(id))
                    {
                    }
                    else
                    {
                        if (!Ids.Contains(list[k]))
                        {
                            Ids.Add(list[k]);
                        }
                    }
                    list.RemoveAt(k);
                    if (Ids.Count >= count)
                    {
                        break;
                    }
                }
            }
            return Ids.Count;
        }
    }

    public class OperateRecommendPlayers : AbstractRedisOperate
    {
        int mainId;
        int count = 10;
        public HashSet <RedisValue> Ids;
        int pcUid=0;
        List<int> black = new List<int>();
        List<int> friend = new List<int>();
        int level = 0;
        //右侧显示最多12条玩家信息
        //A、已在玩家好友列表中的玩家不会被推荐

        //B、双方存在黑名单关系的玩家不会被推荐
        //C、离线玩家不会被推荐
        //D、若玩家等级为X，则会推荐【X - 10，X + 10】等级的玩家
        //   当玩家等级不足10级时，会推荐【0，X + 10】级的玩家
        //   当玩家等级高于90级时，会推荐【X - 10,100】级的玩家


        //1、先推荐±10级内，若超过10个可推荐的玩家，则按顺序选取10名玩家进行推荐
        //2、若可推荐的数量≤10个时，则扩大等级范围，直到补满10个推荐位
        //3、可推荐的玩家等级范围限定在【5，100】之间，上下限值可配置


        public OperateRecommendPlayers(int pcUid,int count,List<int>black, List<int>friend,int level,int mainId)
        {
            this.count = count;
            this.pcUid = pcUid;
            this.black = black;
            this.friend = friend;
            this.level = level;
            this.mainId = mainId;
        }

        public override bool Execute()
        {
            try
            {
                Ids = new HashSet<RedisValue>();
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);

                int start = Math.Max(level - 10, 10);
                int stop = level + 10;

                if (start <0)
                {
                    start = 0;
                }
                if (stop >100)
                {
                    stop = 100;
                }

                string key = MakeKey(SortedSetKeyConst.OnlineLevelSort, mainId);
                RedisValue[] values = redis.SortedSetRangeByScore(key, start,stop);

                List<RedisValue> list = values.ToList();

                if (list.Count >count)
                {
                    int idsCount = RecommendRand(list);
                    if (idsCount < count)
                    {
                        idsCount = RecommendRand(list);
                    }
                }
                else
                {
                    foreach (var item in list)
                    {
                        if (item.IsNullOrEmpty)
                        {
                            continue;
                        }
                        int id = (int)item;
                        if (pcUid == id || black.Contains(id) || friend.Contains(id))
                        {
                        }
                        else
                        {
                            Ids.Add(item);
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

        private int RecommendRand(List<RedisValue> list)
        {
            for (int i = 0; i < count; i++)
            {
                if (list.Count == 0)
                {
                    break;
                }
                int k = NewRAND.Next(0, list.Count - 1);
                if (list[k].IsNullOrEmpty)
                {
                }
                else
                {
                    int id = (int)list[k];
                    if (pcUid == id || black.Contains(id) || friend.Contains(id))
                    {
                    }
                    else
                    {
                        Ids.Add(list[k]);

                    }
                    list.RemoveAt(k);
                    if (Ids.Count >= count)
                    {
                        break;
                    }
                }
            }
            return Ids.Count;
        }
    }

    //public class OperateIncrementCharHeroCount : AbstractRedisOperate
    //{
    //    int PcUid;
    //    int count;

    //    public OperateIncrementCharHeroCount(int pcUid, int count = 1)
    //    {
    //        PcUid = pcUid;
    //        this.count = count;
    //    }

    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, PcUid.ToString());
    //            redis.HashIncrement(key, HashField_Character.HEROCOUNT, count, CommandFlags.FireAndForget);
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

    //public class OperateDecrementCharHeroCount : AbstractRedisOperate
    //{
    //    int pcUid;
    //    int num;

    //    public OperateDecrementCharHeroCount(int pcUid, int num = 1)
    //    {
    //        this.pcUid = pcUid;
    //        this.num = num;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string key = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            redis.HashDecrement(key, HashField_Character.HEROCOUNT, num,CommandFlags.FireAndForget);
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


    public class OperateGetNameById : AbstractRedisOperate
    {
        int pcUid;
        public string Name = "";
        public OperateGetNameById(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string pckey = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());
                RedisValue rvName = redis.HashGet(pckey, HashField_Character.NAME);
                if (rvName.IsNullOrEmpty)
                {
                    Name = "";
                }
                else
                {
                    Name = rvName;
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

    public class OperateUpdateDefensive : AbstractRedisOperate
    {
        public int PcUid;
        public string Defensive;

        public OperateUpdateDefensive(int pcUid, string defensive)
        {
            PcUid = pcUid;
            Defensive = defensive;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                //
                string charkey = MakeKey(HashKeyConst.PlayerInfo, PcUid);
                //redis.HashSetAsync(charkey, HashField_Character.PRESTIGE, curScore, When.Always, CommandFlags.FireAndForget);
                redis.HashSet(charkey, HashField_Character.DEFENSIVE, Defensive);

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
