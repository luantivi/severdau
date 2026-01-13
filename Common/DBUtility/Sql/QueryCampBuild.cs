using EnumerateUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{

    public class QueryLoadCampInfo : AbstractDBQuery
    {
        public int CurGridId = 0;
        public int FlagCount = 0;
        public int StepCount = 0;
        public int DoubleLeftCount = 0;
        public int DoubleItemCount = 0;
        public int PcUid = 0;
        public int BuildBoxCount = 0;
        public int CampScore = 0;
        public int HistoricalMaxCampScore = 0;
        public int CampFight = 0;
        public int CampCollection = 0;
        public string GridInfos = string .Empty;
        public int PhaseNum { get; set; }

        int uid;

        public QueryLoadCampInfo(int uid)
        {
            this.uid = uid;
        }



        public override bool Execute()
        {
            cmd.Parameters.Clear();
            m_result = -1;

            cmd.CommandText = "SELECT `pcUid`,`phaseNum`,`curGridId`,`flagCount`,`stepCount`,`doubleLeftCount`,`doubleItemCount`,`buildBoxCount`,`gridInfos`, `campScore`, `campFight`, `campCollection` ,`historicalMaxCampScore` FROM `camp` where pcUid = @pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    PcUid = reader.GetInt32(0);
                    PhaseNum = reader.GetInt32(1);
                    CurGridId = reader.GetInt32(2);
                    FlagCount = reader.GetInt32(3);
                    StepCount = reader.GetInt32(4);
                    DoubleLeftCount = reader.GetInt32(5);
                    DoubleItemCount = reader.GetInt32(6);
                    BuildBoxCount = reader.GetInt32(7);
                    GridInfos = reader.GetString(8);
                    CampScore = reader.GetInt32(9);
                    CampFight = reader.GetInt32(10);
                    CampCollection = reader.GetInt32(11);
                    HistoricalMaxCampScore = reader.GetInt32(12);
                }
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = 0;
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

    public class QueryUpdateCampBuildInfo : AbstractDBQuery
    {
        int pcUid;
        int curGridId;
        int flagCount;
        int stepCount;
        int doubleLeftCount;
        int doubleItemCount;
        int buildBoxCount;
        string gridInfos;
        int phaseNum;
        

        public QueryUpdateCampBuildInfo(int pcUid, int curGridId, int flagCount, int stepCount,int doubleLeftCount,int doubleItemCount,int buildBoxCount,string gridInfos,int phaseNum)
        {
            this.pcUid = pcUid;
            this.curGridId = curGridId;
            this.flagCount = flagCount;
            this.stepCount = stepCount;
            this.doubleLeftCount = doubleLeftCount;
            this.doubleItemCount = doubleItemCount;
            this.buildBoxCount = buildBoxCount;
            this.gridInfos = gridInfos;
            this.phaseNum = phaseNum;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `camp` SET phaseNum=@phaseNum,curGridId=@curGridId,flagCount=@flagCount,stepCount=@stepCount,doubleLeftCount=@doubleLeftCount,doubleItemCount=@doubleItemCount,buildBoxCount =@buildBoxCount,gridInfos = @gridInfos WHERE pcUid=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@curGridId", curGridId);
            cmd.Parameters.AddWithValue("@flagCount", flagCount);
            cmd.Parameters.AddWithValue("@stepCount", stepCount);
            cmd.Parameters.AddWithValue("@doubleLeftCount", doubleLeftCount);
            cmd.Parameters.AddWithValue("@doubleItemCount", doubleItemCount);
            cmd.Parameters.AddWithValue("@buildBoxCount", buildBoxCount);
            cmd.Parameters.AddWithValue("@gridInfos", gridInfos);
            cmd.Parameters.AddWithValue("@phaseNum", phaseNum);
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

    public class QueryInsertCampBuildInfo : AbstractDBQuery
    {
        int pcUid;

        public QueryInsertCampBuildInfo(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO `camp` (`pcUid`) VALUES (@pcUid);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            return true;
        }
    }

    public class QueryUpdateCampBuildValue : AbstractDBQuery
    {
        int pcUid;
        int campBuildValue;


        public QueryUpdateCampBuildValue(int pcUid, int campBuildValue)
        {
            this.pcUid = pcUid;
            this.campBuildValue = campBuildValue;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `camp` SET campBuildValue=@campBuildValue WHERE pcUid=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@campBuildValue", campBuildValue);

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



    public class QueryUpdateCampScore : AbstractDBQuery
    {
        int pcUid;      
        int campScore;
        int historicalMaxCampScore;
        

        public QueryUpdateCampScore(int pcUid, int campScore,int historicalMaxCampScore = 0)
        {
            this.pcUid = pcUid;
            this.campScore = campScore;
            this.historicalMaxCampScore = historicalMaxCampScore;
        }

        public override bool Execute()
        {
            if (historicalMaxCampScore == 0)
            {
                cmd.CommandText = @"UPDATE `camp` SET campScore=@campScore WHERE pcUid=@pcUid;";
            }
            else
            {
                cmd.CommandText = @"UPDATE `camp` SET campScore=@campScore, historicalMaxCampScore = @historicalMaxCampScore WHERE pcUid=@pcUid;";
            }

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@campScore", campScore);
            cmd.Parameters.AddWithValue("@historicalMaxCampScore", historicalMaxCampScore);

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


    public class QueryLoadCampBattleScore : AbstractDBQuery
    {
        public Dictionary<int, int> uidScoreList = new Dictionary<int, int>();
        private int scoreMin;
        public QueryLoadCampBattleScore(int scoreMin)
        {
            this.scoreMin = scoreMin;
        }
        public override bool Execute()
        {
            m_result = 0;
            this.cmd.Parameters.Clear();

            cmd.CommandText = string.Format(@"SELECT `pcUid`,`campScore` FROM `camp` WHERE `campScore` >= {0} ;", scoreMin);
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = this.cmd.ExecuteReader();
                while (reader.Read())
                {
                    int uid = reader.GetInt32(0);
                    int score = reader.GetInt32(1);
                    uidScoreList.Add(uid, score);
                }
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = null;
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

    public class QueryCampBattleClear : AbstractDBQuery
    {
        string key;
        public QueryCampBattleClear(RankType rankType)
        {
            switch (rankType)
            {
                case RankType.CampBattleScore:
                    key = "campScore";
                    break;
                case RankType.CampBattleCollection:
                    key = "campCollection";
                    break;
                case RankType.CampBuild:
                    key = "campBuildValue";
                    break;
                //case RankType.CampBattleFight:
                //    key = "campFight";
                //    break;
                default:
                    break;
            }

        }
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `camp` SET `{0}`=0 WHERE `{0}` > 0;", key);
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

    public class QueryCampBuildCounter : AbstractDBQuery
    {
        int counter;
        public QueryCampBuildCounter(int counter)
        {
            this.counter = counter;
        }
        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `game_counter` SET `CampBuildRefreshDiceCount`=@counter WHERE `CampBuildRefreshDiceCount` <> @counter;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@counter", counter);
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

    public class QueryUpdateCampFight : AbstractDBQuery
    {
        int pcUid;
        int campFight;


        public QueryUpdateCampFight(int pcUid, int campFight)
        {
            this.pcUid = pcUid;
            this.campFight = campFight;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `camp` SET campFight=@campFight WHERE pcUid=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@campFight", campFight);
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

    public class QueryUpdateCampCollection : AbstractDBQuery
    {
        int pcUid;
        int campCollection;


        public QueryUpdateCampCollection(int pcUid, int campCollection)
        {
            this.pcUid = pcUid;
            this.campCollection = campCollection;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `camp` SET campCollection=@campCollection WHERE pcUid=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@campCollection", campCollection);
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
    //public class QueryUpdateCampBattleScoreReward : AbstractDBQuery
    //{
    //    private int uid;
    //    private int id;
    //    public QueryUpdateCampBattleScoreReward(int uid, int id)
    //    {
    //        this.uid = uid;
    //        this.id = id;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `camp` SET scoreReward = CONCAT(`scoreReward`, '{0}|') where 
    //                                                `uid`=@uid AND CHAR_LENGTH(scoreReward) <= 900;", id);
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryUpdateCampBattleCollectionReward : AbstractDBQuery
    //{
    //    private int uid;
    //    private int id;
    //    public QueryUpdateCampBattleCollectionReward(int uid, int id)
    //    {
    //        this.uid = uid;
    //        this.id = id;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `camp` SET collectionReward = CONCAT(`collectionReward`, '{0}|') where 
    //                                                `uid`=@uid AND CHAR_LENGTH(collectionReward) <= 900;", id);
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryUpdateCampBattleFightReward : AbstractDBQuery
    //{
    //    private int uid;
    //    private int id;
    //    public QueryUpdateCampBattleFightReward(int uid, int id)
    //    {
    //        this.uid = uid;
    //        this.id = id;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `camp` SET fightReward = CONCAT(`fightReward`, '{0}|') where 
    //                                                `uid`=@uid AND CHAR_LENGTH(fightReward) <= 900;", id);
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}
    //public class QueryUpdateCampBattleScoreReward : AbstractDBQuery
    //{
    //    //private int uid;
    //    private int id;
    //    private int scoreMin;
    //    private int scoreMax;
    //    public QueryUpdateCampBattleScoreReward(int id, int scoreMin, int scoreMax)
    //    {
    //        //this.uid = uid;
    //        this.id = id;
    //        this.scoreMin = scoreMin;
    //        this.scoreMax = scoreMax;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `camp` SET scoreReward = CONCAT(`scoreReward`, '{0}|') where  CHAR_LENGTH(scoreReward) <= 900 AND 
    //                                            `score`>={1} AND `score`<={2};", id, scoreMin, scoreMax);
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryClearCampBattleScoreReward : AbstractDBQuery
    //{
    //    private int uid;
    //    public QueryClearCampBattleScoreReward(int uid)
    //    {
    //        this.uid = uid;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `camp` SET `scoreReward` = '' WHERE `uid`=@uid;");
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryClearCampBattleCollectionReward : AbstractDBQuery
    //{
    //    private int uid;
    //    public QueryClearCampBattleCollectionReward(int uid)
    //    {
    //        this.uid = uid;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `camp` SET `collectionReward` = '' WHERE `uid`=@uid;");
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryClearCampBattleFightReward : AbstractDBQuery
    //{
    //    private int uid;
    //    public QueryClearCampBattleFightReward(int uid)
    //    {
    //        this.uid = uid;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `camp` SET `fightReward` = '' WHERE `uid`=@uid;");
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}
}