using CommonUtility;
using EnumerateUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using ServerShared;
using System;
using System.Collections.Generic;


namespace DBUtility
{
    public class QueryLoadPlayerBasic : AbstractDBQuery
    {
        private int uid;
        //private string tableName;

        public string AccountName;
        public string CharName;
        public string SDKUuid = "default";
        public int Level;
        public int Job;
        public int Sex;
        public int HeroId;
        public int GodType;
        public int FaceIcon;
        public bool ShowFaceJpg;
        public int Follower;
        public int FashionId;
        public int Camp;
        public int Gm;
        public int BattlePower;

        public int MainId;
        public int SourceMain;
        public int MapId;
        public int Channel;
        public float PosX;
        public float PosY;

        public int GuideId;
        public int MainTaskId;
        public int MainLineId;
        public List<int> BranchTaskIds = new List<int>();

        public int HisPrestige;
        public int BagSpace;
        //public int HunrtingCount;

        //public DateTime LastPhyRecoveryTime = DateTime.MaxValue;
        public DateTime CreateTime;
        public DateTime LastRefreshTime;
        public DateTime LastOfflineTime;
        public DateTime LastLevelUpTime;
        public DateTime SilenceTime = DateTime.MinValue;
        public string SilenceReason = string.Empty;
        public FreezeState FreezeState;
        public string FreezeReason = string.Empty;
        public DateTime FreezeTime = DateTime.MinValue;
        public DateTime TimeCreated = DateTime.MinValue;
        public DateTime IntegralBossLastTime = DateTime.MinValue;

        //public int PassCardLevel;
        //public int PasscardExp;

        public int PowerLimit;
        public DateTime PowerRecoryLastTime = DateTime.MinValue;
        public List<int> BenefitDungeon = new List<int>();

        public int AcroessOceanDiff;

        public int ResonanceLevel;
        public DateTime LastLoginTime;
        public int CumulateDays;
        public int CumulateOnlineTime;

        public QueryLoadPlayerBasic(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;
            cmd.CommandText = @"SELECT `accountName`,`charName`,`level`,`job`,`sex`,`hero`,`camp`,`faceIcon`,`showFaceJpg`,`follower`,`fashionId`,
                                            `main`,`gm`, `mapId`,`channel`,`posX`,`posY`,`bagSpace`,`guideId`,`taskId`,`mainLine`,`branchTaskIds`,
                                            `lastRefreshTime`,`lastOfflineTime`,`silenceReason`,`silenceTime`,`freezeState`,`freezeReason`,`freezeTime`,`createdTime`,
                                            `integralBossLastTime`,`hisPrestige`,`PowerLimit`,`powerRecoryLastTime`,`benefitDungeon`,`AcroessOceanDiff`,`sdkUuid`,`resonanceLevel`,`godType`,`lastLevelUpTime`,`battlePower`,`sourceMain`,`lastLoginTime`,`cumulateDays`,`cumulateOnlineTime`
                                    FROM `character` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    AccountName = reader.GetString(0);
                    CharName = reader.GetString(1);
                    Level = reader.GetInt32(2);
                    Job = reader.GetInt32(3);
                    Sex = reader.GetInt32(4);

                    string[] heroInfo = StringSplit.GetArray("|", reader.GetString(5));
                    if (heroInfo.Length > 0)
                    {
                        HeroId = int.Parse(heroInfo[0]);
                    }

                    Camp = reader.GetInt32(6);
                    FaceIcon = reader.GetInt32(7);
                    ShowFaceJpg = reader.GetBoolean(8);
                    Follower = reader.GetInt32(9);
                    FashionId = reader.GetInt32(10);
                    MainId = reader.GetInt32(11);
                    Gm = reader.GetInt32(12);

                    MapId = reader.GetInt32(13);
                    Channel = reader.GetInt32(14);
                    PosX = reader.GetFloat(15);
                    PosY = reader.GetFloat(16);
                    BagSpace = reader.GetInt32(17);

                    GuideId = reader.GetInt32(18);
                    MainTaskId = reader.GetInt32(19);
                    MainLineId = reader.GetInt32(20);

                    string[] branchIdString = StringSplit.GetArray("|", reader.GetString(21));
                    foreach (var branchId in branchIdString)
                    {
                        int id = int.Parse(branchId);
                        if (!BranchTaskIds.Contains(id))
                        {
                            BranchTaskIds.Add(id);
                        }
                    }

                    LastRefreshTime = reader.GetDateTime(22);
                    LastOfflineTime = reader.GetDateTime(23);
                    SilenceReason = reader.GetString(24);
                    SilenceTime = reader.GetDateTime(25);
                    FreezeState = (FreezeState)reader.GetInt32(26);
                    FreezeReason = reader.GetString(27);
                    FreezeTime = reader.GetDateTime(28);
                    TimeCreated = reader.GetDateTime(29);
                    //LastPhyRecoveryTime = reader.GetDateTime(30);
                    IntegralBossLastTime = reader.GetDateTime(30);

                    HisPrestige = reader.GetInt32(31);
                    //HunrtingCount = reader.GetInt32(33);

                    PowerLimit = reader.GetInt32(32);
                    PowerRecoryLastTime = reader.GetDateTime(33);

                    string benefitDungeonIds = reader.GetString(34);
                    if (!string.IsNullOrEmpty(benefitDungeonIds))
                    {
                        BenefitDungeon.AddRange(StringSplit.GetInts(benefitDungeonIds));
                    }

                    AcroessOceanDiff = reader.GetInt32(35);
                    SDKUuid= reader.GetString(36);
                    ResonanceLevel= reader.GetInt32(37);
                    GodType = reader.GetInt32(38);
                    LastLevelUpTime = reader.GetDateTime(39);
                    BattlePower = reader.GetInt32(40);
                    SourceMain = reader.GetInt32(41);
                    LastLoginTime = reader.GetDateTime(42);
                    CumulateDays = reader.GetInt32(43);
                    CumulateOnlineTime = reader.GetInt32(44);
                    m_result = 1;
                }
                else
                {
                    m_result = 0;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryLoadBattlePlayerBasic : AbstractDBQuery
    {
        private int uid;
        public int Level;
        public int Job;
        public int Sex;
        public int HeroId;
        public int GodType;
        public int FaceIcon;
        public bool ShowFaceJpg;
        public int FashionId;
        public int Camp;
        public int BagSpace;
        public int ResonanceLevel;
        public string CharName;
        public int MainTaskId;
        public int MainLineId;
        public List<int> BranchTaskIds = new List<int>();

        public bool FindPlayer;
        public QueryLoadBattlePlayerBasic(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;
            cmd.CommandText = @"SELECT `level`,`job`,`sex`,`hero`,`camp`,`faceIcon`,`showFaceJpg`,`fashionId`,`bagSpace`, 
                                    `resonanceLevel`,`godType`,`charName`,`taskId`,`mainLine`,`branchTaskIds`  FROM `character` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Level = reader.GetInt32(0);
                    Job = reader.GetInt32(1);
                    Sex = reader.GetInt32(2);

                    string[] heroInfo = StringSplit.GetArray("|", reader.GetString(3));
                    if (heroInfo.Length > 0)
                    {
                        HeroId = int.Parse(heroInfo[0]);
                    }

                    Camp = reader.GetInt32(4);
                    FaceIcon = reader.GetInt32(5);
                    ShowFaceJpg = reader.GetBoolean(6);
                    FashionId = reader.GetInt32(7);
                    BagSpace = reader.GetInt32(8);
                    ResonanceLevel = reader.GetInt32(9);
                    GodType = reader.GetInt32(10);
                    CharName = reader.GetString(11);
                    MainTaskId = reader.GetInt32(12);
                    MainLineId = reader.GetInt32(13);

                    string[] branchIdString = StringSplit.GetArray("|", reader.GetString(14));
                    foreach (var branchId in branchIdString)
                    {
                        int id = int.Parse(branchId);
                        if (!BranchTaskIds.Contains(id))
                        {
                            BranchTaskIds.Add(id);
                        }
                    }
                    FindPlayer = true;
                    m_result = 1;
                }
                else
                {
                    m_result = 0;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryLoadPlayerResource : AbstractDBQuery
    {
        private int uid;
        public Dictionary<CurrenciesType, int> Currencies = new Dictionary<CurrenciesType, int>();
        //public int Exp;
        //public int Diamond;
        //public int Gold;
        //public int SoulPower;
        //public int SoulCrystal;
        //public int SoulDust;
        //public int SoulBreath;
        //public int FriendlyHeart;

        public QueryLoadPlayerResource(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;

            string sqlString = CurrenciesLibrary.GetSelectSql();
            cmd.CommandText = @"SELECT " + sqlString + " FROM `character_resource` WHERE `uid` = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    for (int i = 0; i < CurrenciesLibrary.Ids.Count; i++)
                    {
                        int key = CurrenciesLibrary.Ids[i];
                        int value = reader.GetInt32(i);
                        Currencies.Add((CurrenciesType)key, value);
                    }
                    //Exp = reader.GetInt32(0);
                    //Gold = reader.GetInt32(1);
                    //Diamond = reader.GetInt32(2);
                    //SoulPower = reader.GetInt32(3);
                    //SoulCrystal = reader.GetInt32(4);
                    //SoulDust = reader.GetInt32(5);
                    //SoulBreath = reader.GetInt32(6);
                    //FriendlyHeart = reader.GetInt32(7);
                    m_result = 1;
                }
                else
                {
                    m_result = 0;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }
            return true;
        }
        
    }

    public class QueryLoadPlayerCounter : AbstractDBQuery
    {
        private int uid;

        public Dictionary<CounterType, Counter> CounterList = new Dictionary<CounterType, Counter>();

        //public int HeartGiveCount;
        //public int HeartTakeCount;
        //public int CampBlessingCount;
        //public int BenefitsGold;
        //public int BenefitsGoldBuy;
        //public int BenefitsExp;
        //public int BenefitsExpBuy;
        //public int BenefitsSoulPower;
        //public int BenefitsSoulPowerBuy;
        //public int BenefitsSoulBreath;
        //public int BenefitsSoulBreathBuy;
        //public int HuntingBuy;
        //public int HuntingRes; 
        //public int IntegralBoss; 
        //public int IntegralBossBuy;
        //public int TeamHelpCount;

        public QueryLoadPlayerCounter(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            try
            {
                string sqlString = CounterLibrary.GetSelectSql();

                cmd.CommandText = @"SELECT " + sqlString + "  FROM `game_counter` WHERE `uid` = @uid ;";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@uid", uid);

                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    for (int i = 0; i < CounterLibrary.Ids.Count; i++)
                    {
                        int key = CounterLibrary.Ids[i];
                        CounterType type = (CounterType)key;
                        int value = reader.GetInt32(i);
                        Counter counter = new Counter(type, value);
                        CounterList.Add(type, counter);
                    }

                    //HeartGiveCount = reader.GetInt32(0);
                    //HeartTakeCount = reader.GetInt32(1);
                    //CampBlessingCount = reader.GetInt32(2);
                    //BenefitsGold = reader.GetInt32(3);
                    //BenefitsGoldBuy = reader.GetInt32(4);
                    //BenefitsExp = reader.GetInt32(5);
                    //BenefitsExpBuy = reader.GetInt32(6);
                    //BenefitsSoulPower = reader.GetInt32(7);
                    //BenefitsSoulPowerBuy = reader.GetInt32(8);
                    //BenefitsSoulBreath = reader.GetInt32(9);
                    //BenefitsSoulBreathBuy = reader.GetInt32(10);
                    //HuntingBuy = reader.GetInt32(11);
                    //HuntingRes = reader.GetInt32(12);
                    //IntegralBoss = reader.GetInt32(13);
                    //IntegralBossBuy = reader.GetInt32(14);
                    //TeamHelpCount = reader.GetInt32(15);


                    m_result = 1;
                }
                else
                {
                    m_result = 0;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryLoadPlayerCounterTime : AbstractDBQuery
    {
        private int uid;

        public Dictionary<CounterType, int> TimeList = new Dictionary<CounterType, int>();

        public QueryLoadPlayerCounterTime(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            try
            {
                string sqlString = CounterLibrary.GetSelectSql();

                cmd.CommandText = @"SELECT `CounterTimeList`  FROM `game_counter_time` WHERE `uid` = @uid ;";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@uid", uid);

                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string[] timeString = StringSplit.GetArray("|", reader.GetString(0));
                    foreach (var timeitem in timeString)
                    {
                        string[] timeInfo = StringSplit.GetArray(":", timeitem);

                        int key = int.Parse(timeInfo[0]);
                        CounterType type = (CounterType)key;
                        TimeList[type] = int.Parse(timeInfo[1]);
                    }
                    m_result = 1;
                }
                else
                {
                    m_result = 0;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryLoadRankReward : AbstractDBQuery
    {
        private int uid;

        public List<int> idList = new List<int>();

        public QueryLoadRankReward(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            try
            {
                string sqlString = CounterLibrary.GetSelectSql();

                cmd.CommandText = @"SELECT `rewardId`  FROM `rank_reward` WHERE `uid` = @uid ;";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@uid", uid);

                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    idList.Add(reader.GetInt32(0));
                    m_result = 1;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryLoadPlayerWarehouseResource : AbstractDBQuery
    {
        private int uid;
        public Dictionary<CurrenciesType, long> Currencies = new Dictionary<CurrenciesType, long>();

        public QueryLoadPlayerWarehouseResource(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;

            string sqlString = CurrenciesLibrary.GetWarehouseResourceSelectSql();
            cmd.CommandText = @"SELECT " + sqlString + " FROM `warehouse_resource` WHERE `uid` = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    List<int> ids = CurrenciesLibrary.GetCurrencyIds();
                    for (int i = 0; i < ids.Count; i++)
                    {
                        int key = ids[i];
                        long value = reader.GetInt64(i);
                        Currencies.Add((CurrenciesType)key, value);
                    }
                    m_result = 1;
                }
                else
                {
                    m_result = 0;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }
            return true;
        }
    }
}
