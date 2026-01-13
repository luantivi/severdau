using CommonUtility;
using DataProperty;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{

    public class CharacterInfo
    {
        public int Uid;
        private bool isOnline = false;
        public int MainId;
        public bool IsOnline
        {
            get { return isOnline; }
            set { isOnline = value; }
        }
        public ShowInfo showInfo;
        //public GeographyPosition geo;
    }

    public class OperateCreatePlayer : AbstractRedisOperate
    {
        int pcUid;
        CharacterInfo info;

        public OperateCreatePlayer(int pcUid, CharacterInfo info)
        {
            this.pcUid = pcUid;
            this.info = info;
        }
        public override bool Execute()
        {
            try
            {
                if (info != null)
                {
                    var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                    string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());
                    HashEntry hUid = new HashEntry(HashField_Character.UID, info.Uid);
                    HashEntry hName = new HashEntry(HashField_Character.NAME, info.showInfo.Name);
                    HashEntry hFaceIcon = new HashEntry(HashField_Character.ICON, info.showInfo.FaceIcon);
                    HashEntry hShowFaceJpg = new HashEntry(HashField_Character.SHOWDIYICON, info.showInfo.ShowFaceJpg);
                    HashEntry faceFrame = new HashEntry(HashField_Character.ICONFRAME, info.showInfo.FaceFrame);
                    HashEntry heroId = new HashEntry(HashField_Character.HEROID, info.showInfo.HeroId);
                    HashEntry hSex = new HashEntry(HashField_Character.SEX, info.showInfo.Sex);
                    HashEntry job = new HashEntry(HashField_Character.JOB, info.showInfo.Job);
                    HashEntry curTitle = new HashEntry(HashField_Character.CURTITLE, info.showInfo.CurTitle);

                    HashEntry isOnline = new HashEntry(HashField_Character.ISONLINE, info.IsOnline);
                    HashEntry lastLogoutTime = new HashEntry(HashField_Character.LASTLOGOUTTIME, 0);

                    HashEntry campId = new HashEntry(HashField_Character.CAMPID, info.showInfo.CampId);
                    HashEntry hisPrestige = new HashEntry(HashField_Character.HISTORYPRESTIGE, info.showInfo.HistoryPrestige);
                    HashEntry lastCampRewardPeriod = new HashEntry(HashField_Character.LASTCAMPREWARDPERIOD, 0);

                    HashEntry level = new HashEntry(HashField_Character.LEVEL, info.showInfo.Level);
                    HashEntry battlePower = new HashEntry(HashField_Character.BATTLEPOWER, 0);
                    HashEntry ladderScore = new HashEntry(HashField_Character.ARENASCORE, info.showInfo.LadderScore);
                    HashEntry ladderLevel = new HashEntry(HashField_Character.ARENALEVEL, info.showInfo.LadderLevel);
                    HashEntry crossLevel = new HashEntry(HashField_Character.CROSSLEVEL, info.showInfo.CrossLevel);
                    HashEntry crossStar = new HashEntry(HashField_Character.CROSSSCORE, info.showInfo.CrossStar);
                    HashEntry godType = new HashEntry(HashField_Character.GODTYPE, info.showInfo.GodType);

                    ////人物模型
                    //HashEntry weapon = new HashEntry(HashField_Character.WEAPON, info.showInfo.Weapon);
                    //HashEntry head = new HashEntry(HashField_Character.HEAD, info.showInfo.Head);
                    //HashEntry face = new HashEntry(HashField_Character.FACE, info.showInfo.Face);
                    //HashEntry clothes = new HashEntry(HashField_Character.CLOTHES, info.showInfo.Clothes);
                    //HashEntry back = new HashEntry(HashField_Character.BACK, info.showInfo.Back);
                    //HashEntry main = new HashEntry(HashField_Character.BACK, info.showInfo.Back);
                    //HashEntry familyname = new HashEntry(HashField_Character.FAMILYNAME, info.showInfo.FamilyName);
                    //HashEntry exp = new HashEntry(HashField_Character.EXP, info.showInfo.Exp);
                    //HashEntry ladderHistoryMaxScore = new HashEntry(HashField_Character.LADDERHISTORYMAXSCORE, info.showInfo.LadderHistoryMaxScore);
                    //HashEntry ladderWinNum = new HashEntry(HashField_Character.LADDERTOTALWINNUM, info.showInfo.LadderTotalWinNum);
                    //HashEntry curQueue = new HashEntry(HashField_Character.CURQUEUE, info.showInfo.CurQueueName);
                    //HashEntry heroCount = new HashEntry(HashField_Character.HEROCOUNT, info.showInfo.HeroCount);
                    //HashEntry skinCount = new HashEntry(HashField_Character.SKINCOUNT, info.showInfo.SkinCount);
                    //HashEntry fashionCount = new HashEntry(HashField_Character.FASHIONCOUNT, info.showInfo.FashionCount);
                    //HashEntry historyPopScore = new HashEntry(HashField_Character.HIGHESTPOPSCORE, info.showInfo.HighestPopScore);
                    //HashEntry brithday = new HashEntry(HashField_Character.BRITHDAY, info.showInfo.Birthday);
                    //HashEntry signature = new HashEntry(HashField_Character.SIGNATURE, info.showInfo.Signature);
                    //HashEntry showVoice = new HashEntry(HashField_Character.SHOWVOICE, info.showInfo.ShowVoice);
                    //HashEntry qNum = new HashEntry(HashField_Character.QNUM, 0);
                    //HashEntry wNum = new HashEntry(HashField_Character.WNUM, 0);
                    //HashEntry infoshow = new HashEntry(HashField_Character.INFOSHOWTYPE, 0);
                    //HashEntry pveLevel = new HashEntry(HashField_Character.PVELEVEL, info.showInfo.PVELevel);
                    //HashEntry title = new HashEntry(HashField_Character.TITLE, info.showInfo.Title);

                    HashEntry[] hashFields = new HashEntry[]
                    {
                           hUid,
                           hName,
                           hFaceIcon,
                           hShowFaceJpg,
                           faceFrame,

                           isOnline,
                           lastLogoutTime,
            
                           heroId,
                           hSex,
                           job,
                           curTitle,

                           campId,
                           hisPrestige,
                           lastCampRewardPeriod,

                           level,
                           battlePower,
                           ladderLevel,
                           ladderScore,
                           crossLevel,
                           crossStar,
                           godType,


                           //weapon,
                           //head,
                           //face,
                           //clothes,
                           //back,
                           //familyname,
                           //exp,
                           //ladderHistoryMaxScore,
                           //ladderWinNum,
                           //curQueue,
                           //heroCount,
                           //skinCount,
                           //fashionCount,
                           //historyPopScore,
                           //pveLevel,
                           //brithday,
                           //signature,
                           //showVoice,
                           //qNum,
                           //wNum,
                           //infoshow,
                           //title,


                    };

                    redis.HashSet(key, hashFields);
                }
                else
                {
                    m_result = -1;
                    return false;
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
