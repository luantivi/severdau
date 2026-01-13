using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class ShowInfo
    {
        #region 游戏信息
        public string Name = string.Empty;
        public int FaceIcon = 0;//头像
        public bool ShowFaceJpg = false;//自定义头像是否显示
        public int FaceFrame = 0;//头像框

        public int HeroId = 0;
        public int Job = 0;
        public int Sex = 0;
        public int CurTitle = 0;

        public int CampId = 0;
        public int HistoryPrestige = 0;

        public int Level = 0;
        public int LadderScore = 0;
        public int LadderLevel = 0;
        public int CrossStar = 0;
        public int CrossLevel = 1;
        public int GodType = 0;

        #endregion

        #region 空间信息
        //public int LadderHistoryMaxScore = 0;
        //public int LadderTotalWinNum = 0;
        //public int Exp = 0;
        //public int PVELevel = 0;
        ///// <summary>
        ///// 公会名字
        ///// </summary>
        //public string FamilyName = string.Empty;
        //public string CurQueueName = string.Empty;
        //public string CurQueueHero = string.Empty;
        //public string CurQueueSkill = string.Empty;
        //public int HeroCount = 0;
        //public int SkinCount = 0;
        //public int FashionCount = 0;

        //#region 人物模型
        ///// 头
        //public int ModelHead = 0;
        ////身体
        //public int ModelBody = 0;
        ////武器
        //public int Weapon = 0;
        ////头饰
        //public int Head = 0;
        ////面饰
        //public int Face = 0;
        ////服饰
        //public int Clothes = 0;
        ////背饰
        //public int Back = 0;
        //#endregion

        //public int SpaceSex = 0;
        //public string Birthday = string.Empty;
        //public string Signature = string.Empty;
        ///// <summary>
        ///// 有音频文件
        ///// </summary>
        //public bool ShowVoice = false;
        ///// <summary>
        ///// 经纬度
        ///// </summary>
        //public double Longitude = 0;
        //public double Latitude = 0;
        ///// <summary>
        ///// 热度 
        ///// </summary>
        //public int PopScore = 0;
        //public int HighestPopScore = 0;

        #endregion
        //展示的信息字段
        public RedisValue[] characterShowInfoHashFields = new RedisValue[]
        {
            HashField_Character.NAME,
            HashField_Character.ICON,
            HashField_Character.ICONFRAME,
            HashField_Character.SHOWDIYICON,
      
            HashField_Character.HEROID,
            HashField_Character.JOB,
            HashField_Character.SEX,
            HashField_Character.CURTITLE,

            HashField_Character.CAMPID,
            HashField_Character.HISTORYPRESTIGE,

            HashField_Character.LEVEL,
            HashField_Character.ARENASCORE,
            HashField_Character.ARENALEVEL,
            HashField_Character.CROSSSCORE,
            HashField_Character.CROSSLEVEL,
            HashField_Character.GODTYPE,
        };

        public void SetShowInfo(RedisValue[] infos)
        {
            this.Name = infos[0];
            this.FaceIcon = (int)infos[1];
            this.FaceFrame = (int)infos[2];
            this.ShowFaceJpg = (bool)infos[3];

            this.HeroId = (int)infos[4];
            this.Job = (int)infos[5];
            this.Sex = (int)infos[6];
            this.CurTitle = (int)infos[8];

            this.CampId = (int)infos[9];
            this.HistoryPrestige = (int)infos[10];

            this.Level = (int)infos[11];
            this.LadderScore = (int)infos[12];
            this.LadderLevel = (int)infos[13];
            this.CrossStar = (int)infos[14];
            this.CrossLevel = (int)infos[15];
            this.GodType = (int)infos[16];
        }
    }

    //public class OperateCharacterShow : AbstractRedisOperate
    //{
    //    int pcUid;
    //    public ShowInfo Info=new ShowInfo();

    //    public OperateCharacterShow(int pcUid)
    //    {
    //        this.pcUid = pcUid;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var db = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string charkey = MakeKey(HashKeyConst.CharacterInfo, pcUid.ToString());

    //            RedisValue[] infos = db.HashGet(charkey, Info.characterShowInfoHashFields);
    //            if (infos.Count()>0)
    //            {
    //                Info.SetShowInfo(infos);
    //            }

    //            string popRank = MakeKey(SortedSetKeyConst.PopRank, pcUid);

    //            int tempScore = 0;
    //            double? score = db.SortedSetScore(popRank, pcUid);
    //            if (score == null)
    //            {
    //                tempScore = 0;
    //            }
    //            else
    //            {
    //                tempScore = (int)score;
    //            }
    //            if (Info.PopScore != tempScore)
    //            {
    //                Info.PopScore = tempScore;
    //                db.HashSetAsync(charkey, HashField_Character.POPSCORE, tempScore, When.Always, CommandFlags.FireAndForget);
    //            }
    //            if (Info.PopScore > Info.HighestPopScore)
    //            {
    //                Info.HighestPopScore = Info.PopScore;
    //                db.HashSetAsync(charkey, HashField_Character.HIGHESTPOPSCORE, Info.HighestPopScore, When.Always, CommandFlags.FireAndForget);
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

    //public class LoadSpaceInfoModel
    //{
    //    public int SpaceSex = 0;
    //    public string Birthday = string.Empty;
    //    public string Signature = string.Empty;
    //    public bool ShowVoice = false;
    //    public int PopScore = 0;
    //    public int HighestPopScore = 0;
    //    public string GeoHash = string.Empty;
    //    public double Latitude = 0;
    //    public double Longitude = 0;
    //    public string QNum = string.Empty;
    //    public string WNum = string.Empty;

    //    public int CurTitle = 0;

    //    //展示的信息字段
    //    public RedisValue[] lodaPlayerInfoHashFields = new RedisValue[]
    //     {
    //        HashField_Character.UID,
    //        HashField_Character.SIGNATURE,
    //        HashField_Character.SEX,
    //        HashField_Character.BRITHDAY,
    //        HashField_Character.SHOWVOICE,
    //        HashField_Character.HIGHESTPOPSCORE,
    //        HashField_Character.GEOHASHSTR,
    //        HashField_Character.LATITUDE,
    //        HashField_Character.LONGITUDE,
    //        HashField_Character.QNUM,
    //        HashField_Character.WNUM,
    //        HashField_Character.POPSCORE,
    //        HashField_Character.CURTITLE
    //     };

    //    public void SetInfo(RedisValue[] infos)
    //    {
    //        this.Signature = infos[1];
    //        this.SpaceSex = (int)infos[2];
    //        this.Birthday = infos[3];
    //        this.ShowVoice = (bool)infos[4];
    //        this.HighestPopScore = (int)infos[5];
    //        this.GeoHash = infos[6];
    //        this.Latitude = (double)infos[7];
    //        this.Longitude = (double)infos[8];
    //        this.QNum = infos[9];
    //        this.WNum = infos[10];
    //        this.PopScore = (int)infos[11];
    //        this.CurTitle = (int)infos[12];
    //    }

    //}

    //public class OperateLoadCharacterSpaceInfo : AbstractRedisOperate
    //{
    //    int pcUid;
    //    public LoadSpaceInfoModel Info = new LoadSpaceInfoModel();

    //    public string GiftMsg = "";
    //    public OperateLoadCharacterSpaceInfo(int pcUid)
    //    {
    //        this.pcUid = pcUid;
    //    }
    //    public override bool Execute()
    //    {
    //        try
    //        {
    //            var db = Conn.GetDatabase(RedisConfigOptions.DbNum);
    //            string charkey = MakeKey(HashKeyConst.CharacterInfo, pcUid);
    //            string popRank = MakeKey(SortedSetKeyConst.PopRank, pcUid);

    //            string giftRecordKey = MakeKey(ListKeyConst.GiftRecord, pcUid);
    //            RedisValue[] GiftRecords = db.ListRange(giftRecordKey, 0, 0);
    //            if (GiftRecords!=null&&GiftRecords.Length==1)
    //            {
    //                GiftMsg = GiftRecords[0];
    //            }

    //            RedisValue[] infos = db.HashGet(charkey, Info.lodaPlayerInfoHashFields);
    //            if (infos.Count()>0)
    //            {
    //                Info.SetInfo(infos);
    //            }

    //            int tempScore = 0;
    //            double? score = db.SortedSetScore(popRank, pcUid);
    //            if (score == null)
    //            {
    //                tempScore = 0;
    //            }
    //            else
    //            {
    //                tempScore = (int)score;
    //            }

    //            if (Info.PopScore != tempScore)
    //            {
    //                Info.PopScore = tempScore;
    //                db.HashSetAsync(charkey, HashField_Character.POPSCORE, tempScore, When.Always, CommandFlags.FireAndForget);
    //            }

    //            if (Info.PopScore > Info.HighestPopScore)
    //            {
    //                Info.HighestPopScore = Info.PopScore;
    //                db.HashSetAsync(charkey, HashField_Character.HIGHESTPOPSCORE, Info.HighestPopScore, When.Always, CommandFlags.FireAndForget);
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
