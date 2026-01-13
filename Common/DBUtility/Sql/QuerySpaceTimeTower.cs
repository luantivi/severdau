using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadSpaceTimeTower : AbstractDBQuery
    {
        private int uid;
        public SpaceTimeTowerInfo Info;

        public QueryLoadSpaceTimeTower(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `towerLevel`, `passedTopLevel`, `heroPool`, `cardPoolRefreshNum`, `eventType`, `param`, `startTime`, `getAwardId`, `failCount`, `consumeCoins`, `shopProductId`, `currProductBuyNum`, `guideSoulRestCounts`, `optionalGuideSoulItems`, `started`, `period`, `passed`, `periodPassedBefore`, `stageRewardPeriod`, `pastRewardsState` FROM `space_time_tower` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Info = new SpaceTimeTowerInfo(reader.GetInt32(0),
                        reader.GetInt32(1),
                        reader.GetString(2).ToDictionary('|', ':'),
                        reader.GetInt32(3),
                        reader.GetInt32(4),
                        reader.GetString(5).ToList('|'),
                        reader.GetDateTime(6),
                        reader.GetString(7).ToList('|'),
                        reader.GetInt32(8),
                        reader.GetInt32(9),
                        reader.GetString(10).ToList('|'),
                        reader.GetString(11).ToDictionary('|', ':'),
                        reader.GetString(12).ToDictionary('|', ':'),
                        reader.GetString(13).ToDictionary('|', ':'),
                        reader.GetBoolean(14),
                        reader.GetInt32(15),
                        reader.GetBoolean(16),
                        reader.GetInt32(17),
                        reader.GetInt32(18),
                        reader.GetBoolean(19));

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

    public class QueryLoadSpaceTimeHero : AbstractDBQuery
    {
        private int uid;
        SpaceTimeHeroInfo info;
        public List<SpaceTimeHeroInfo> List = new List<SpaceTimeHeroInfo>();

        public QueryLoadSpaceTimeHero(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `heroId`, `stepLevel`, `godType`, `positionNum` FROM `space_time_hero` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    info = new SpaceTimeHeroInfo(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3));
                    List.Add(info);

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

    public class QueryUpdateSpaceTimeTower: AbstractDBQuery
    {
        private int uid;
        private string heroPool;
        private int towerLevel;
        private int cardPoolRefreshNum;
        private int eventType;
        private string eventParam;
        private DateTime startTime;
        private string getAwardId;
        private int failCount;
        private int consumeCoins;
        private int passedTopLevel;
        private string shopProductId;
        private string currProductBuyNum;
        private string optionalGuideSoulItems;
        private bool started;
        private int stageRewardPeriod;
        private bool pastRewardsState;

        public QueryUpdateSpaceTimeTower(int uid, string heroPool, int iTowerLevel, int iRefreshNum, int eventType, 
            string eventParam, DateTime startTime, string getAwardId, int failCount, int consumeCoins, int passedTopLevel,
            string strProductId, string strProductBuyNum, string optionalGuideSoulItems, bool started, int stageRewardPeriod, bool pastRewardsState)
        {
            this.uid = uid;
            this.heroPool = heroPool;
            this.cardPoolRefreshNum = iRefreshNum;
            towerLevel = iTowerLevel;
            this.eventType = eventType;
            this.eventParam = eventParam;
            this.startTime = startTime;
            this.getAwardId = getAwardId;
            this.failCount = failCount;
            this.consumeCoins = consumeCoins;
            this.passedTopLevel = passedTopLevel;
            this.shopProductId = strProductId;
            this.currProductBuyNum = strProductBuyNum;
            this.optionalGuideSoulItems = optionalGuideSoulItems;
            this.started = started;
            this.stageRewardPeriod = stageRewardPeriod;
            this.pastRewardsState = pastRewardsState;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `space_time_tower` SET towerLevel = @iTowerLevel, passedTopLevel = @passedTopLevel, heroPool = @heroPool, 
                              cardPoolRefreshNum = @iRefreshNum, eventType=@eventType, param=@eventParam, startTime=@startTime, getAwardId=@getAwardId, 
                              failCount=@failCount, consumeCoins=@consumeCoins, shopProductId=@shopProductId, currProductBuyNum=@currProductBuyNum,
                              optionalGuideSoulItems=@optionalGuideSoulItems, started=@started, stageRewardPeriod=@stageRewardPeriod, pastRewardsState=@pastRewardsState WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@heroPool", heroPool);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@iRefreshNum", cardPoolRefreshNum);
            cmd.Parameters.AddWithValue("@iTowerLevel", towerLevel);
            cmd.Parameters.AddWithValue("@eventType", eventType);
            cmd.Parameters.AddWithValue("@eventParam", eventParam);
            cmd.Parameters.AddWithValue("@startTime", startTime);
            cmd.Parameters.AddWithValue("@getAwardId", getAwardId);
            cmd.Parameters.AddWithValue("@failCount", failCount);
            cmd.Parameters.AddWithValue("@consumeCoins", consumeCoins);
            cmd.Parameters.AddWithValue("@passedTopLevel", passedTopLevel);
            cmd.Parameters.AddWithValue("@shopProductId", shopProductId);
            cmd.Parameters.AddWithValue("@currProductBuyNum", currProductBuyNum);
            cmd.Parameters.AddWithValue("@optionalGuideSoulItems", optionalGuideSoulItems);
            cmd.Parameters.AddWithValue("@started", started);
            cmd.Parameters.AddWithValue("@stageRewardPeriod", stageRewardPeriod);
            cmd.Parameters.AddWithValue("@pastRewardsState", pastRewardsState);

            try
            {
                m_result = 1;
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryInsertSpaceTimeHero : AbstractDBQuery
    {
        private int pcUid;
        private SpaceTimeHeroInfo heroInfo;

        public QueryInsertSpaceTimeHero(int pcUid, SpaceTimeHeroInfo heroInfo)
        {
            this.pcUid = pcUid;
            this.heroInfo = heroInfo;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `space_time_hero` (`uid`, `heroId`, `stepLevel`,`godType`,`positionNum`) VALUES (@pcUid,@heroId,@stepLevel,@godType,@positionNum);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@heroId", heroInfo.Id);
            cmd.Parameters.AddWithValue("@stepLevel", heroInfo.StepLevel);
            cmd.Parameters.AddWithValue("@godType", heroInfo.GodType);
            cmd.Parameters.AddWithValue("@positionNum", heroInfo.PositionNum);

            try
            {
                m_result = 1;
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateSpaceTimeHero : AbstractDBQuery
    {
        private int uid;
        private SpaceTimeHeroInfo heroInfo;
        public QueryUpdateSpaceTimeHero(int uid, SpaceTimeHeroInfo heroInfo)
        {
            this.uid = uid;
            this.heroInfo = heroInfo;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `space_time_hero` SET stepLevel = @stepLevel, godType=@godType, positionNum=@postionNum WHERE uid=@uid AND heroId=@heroId;";

            cmd.Parameters.AddWithValue("@stepLevel", heroInfo.StepLevel);
            cmd.Parameters.AddWithValue("@godType", heroInfo.GodType);
            cmd.Parameters.AddWithValue("@positionNum", heroInfo.PositionNum);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroInfo.Id);

            try
            {
                m_result = 1;
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryDeleteSpaceTimeHero : AbstractDBQuery
    {
        int uid, heroId;

        public QueryDeleteSpaceTimeHero(int uid, int heroId)
        {
            this.uid = uid;
            this.heroId = heroId;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"DELETE FROM `space_time_hero` WHERE uid=@uid AND heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            m_result = null;
            return true;
        }
    }

    public class QueryUpdateSpaceTimeHeros : AbstractDBQuery
    {
        private List<SpaceTimeHeroInfo> list = new List<SpaceTimeHeroInfo>();
        private int uid;

        public QueryUpdateSpaceTimeHeros(int pcUid, List<SpaceTimeHeroInfo> list)
        {
            uid = pcUid;
            if (list != null)
            {
                this.list = list;
            }
        }

        public override bool Execute()
        {
            string text = "";
            foreach (var hero in list)
            {
                text += $"UPDATE `space_time_hero` SET `stepLevel`={hero.StepLevel}, `godType`={hero.GodType}, positionNum={hero.PositionNum} WHERE uid={uid} and heroId={hero.Id};";
            }
            cmd.CommandText = text;
            cmd.CommandType = System.Data.CommandType.Text;
            try
            {
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryDeleteSpaceTimeAllHeros : AbstractDBQuery
    {
        int uid;

        public QueryDeleteSpaceTimeAllHeros(int uid)
        {
            this.uid = uid;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"DELETE FROM `space_time_hero` WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            m_result = null;
            return true;
        }
    }
    
    public class QueryLoadSpaceTimeMonster : AbstractDBQuery
    {
        public int Period;
        public bool Passed;

        public override bool Execute()
        {
            cmd.Parameters.Clear();
            m_result = -1;

            cmd.CommandText = "SELECT `period`, `passed` FROM `space_time_monster` where `id`= 1;";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Period = reader.GetInt32(0);
                    Passed = reader.GetBoolean(1);
                }
                m_result = 1;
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
            }
            return true;
        }
    }
    
    public class QueryUpdateSpaceTimeMonster : AbstractDBQuery
    {
        private int period;
        private bool passed;
        public QueryUpdateSpaceTimeMonster(int period, bool passed)
        {
            this.period = period;
            this.passed = passed;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `space_time_monster` SET period = @period, passed=@passed WHERE id = 1;";

            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@passed", passed);

            try
            {
                m_result = 1;
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }
    
    public class QueryUpdateGuideSoulRestCounts : AbstractDBQuery
    {
        private int uid;
        private string guideSoulRestCounts;
        public QueryUpdateGuideSoulRestCounts(int uid, string guideSoulRestCounts)
        {
            this.uid = uid;
            this.guideSoulRestCounts = guideSoulRestCounts;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `space_time_tower` SET guideSoulRestCounts = @guideSoulRestCounts WHERE uid=@uid;";
            
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@guideSoulRestCounts", guideSoulRestCounts);

            try
            {
                m_result = 1;
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }
    
    public class QueryUpdateSpaceTimeTowerPersonalPeriod : AbstractDBQuery
    {
        private int uid, period, periodPassedBefore;
        private bool passed;
        public QueryUpdateSpaceTimeTowerPersonalPeriod(int uid, int period, int periodPassedBefore, bool passed)
        {
            this.uid = uid;
            this.period = period;
            this.periodPassedBefore = periodPassedBefore;
            this.passed = passed;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `space_time_tower` SET period = @period, passed=@passed, periodPassedBefore=@periodPassedBefore  WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@passed", passed);
            cmd.Parameters.AddWithValue("@periodPassedBefore", periodPassedBefore);

            try
            {
                m_result = 1;
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }
}
