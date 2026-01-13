using MySql.Data.MySqlClient;
using ServerModels;
using ServerModels.Arena;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryLoadDraw : AbstractDBQuery
    {
        private int uid;
        //public ArenaManagerInfo Info = new ArenaManagerInfo();
        public string HeroDraw = string.Empty;
        public string HeroCombo = string.Empty;
        public string Constellation = string.Empty;
        public QueryLoadDraw(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `heroDraw`,`heroCombo`,`constellation` FROM `draw` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    HeroDraw = reader.GetString(0);
                    HeroCombo = reader.GetString(1);
                    Constellation = reader.GetString(2);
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

    public class QueryUpdatHeroDraw : AbstractDBQuery
    {
        private int uid;
        private string heroDraw;
        private string constellation;

        public QueryUpdatHeroDraw(int uid, string heroDraw, string constellation)
        {
            this.uid = uid;
            this.heroDraw = heroDraw;
            this.constellation = constellation;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `draw` SET `heroDraw`=@heroDraw, `constellation`=@constellation WHERE `uid`=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroDraw", heroDraw);
            cmd.Parameters.AddWithValue("@constellation", constellation);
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

    public class QueryUpdatHeroCombo : AbstractDBQuery
    {
        private int uid;
        private string heroCombo;

        public QueryUpdatHeroCombo(int uid, string heroCombo)
        {
            this.uid = uid;
            this.heroCombo = heroCombo;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `draw` SET `heroCombo`=@heroCombo WHERE `uid`=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroCombo", heroCombo);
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
    //public class QueryLoadArenaRank : AbstractDBQuery
    //{
    //    //public Dictionary<int, int> RankList = new Dictionary<int, int>();
    //    public List<ArenaRankInfo> Ranks = new List<ArenaRankInfo>();
    //    public override bool Execute()
    //    {
    //        m_result = 0;
    //        this.cmd.Parameters.Clear();

    //        cmd.CommandText = @"SELECT `uid`,`rank` FROM `arena` WHERE `rank` > 0 ;";
    //        cmd.CommandType = System.Data.CommandType.Text;

    //        try
    //        {
    //            reader = this.cmd.ExecuteReader();
    //            while (reader.Read())
    //            {
    //                ArenaRankInfo info = new ArenaRankInfo();
    //                info.Uid = reader.GetInt32(0);
    //                info.Rank = reader.GetInt32(1);
    //                //info.HistoryRank = reader.GetInt32(2);

    //                Ranks.Add(info);

    //                m_result = 1;
    //            }
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //            if (reader != null)
    //            {
    //                reader.Close();
    //            }
    //           //conn.Close();
    //        }
    //        return true;
    //    }

    //}



    //public class QueryUpdateArenaAllRank : AbstractDBQuery
    //{
    //    private int uid;
    //    private int rank;
    //    private int historyRank;
    //    public QueryUpdateArenaAllRank(int uid, int rank, int historyRank)
    //    {
    //        this.uid = uid;
    //        this.rank = rank;
    //        this.historyRank = historyRank;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `arena` SET `rank`=@rank,`historyMaxRank`=@historyRank WHERE `uid`=@uid;");
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        cmd.Parameters.AddWithValue("@rank", rank);
    //        cmd.Parameters.AddWithValue("@historyRank", historyRank);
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

    //public class QueryUpdateArenaDefensive : AbstractDBQuery
    //{
    //    private int uid;
    //    private string defensive;

    //    public QueryUpdateArenaDefensive(int uid, string defensive)
    //    {
    //        this.uid = uid;
    //        this.defensive = defensive;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `arena` SET `defensive`=@defensive WHERE `uid`=@uid;");
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        cmd.Parameters.AddWithValue("@defensive", defensive);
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
    //public class QueryUpdateArenaFightTime : AbstractDBQuery
    //{
    //    private int uid;
    //    private string time;

    //    public QueryUpdateArenaFightTime(int uid, string time)
    //    {
    //        this.uid = uid;
    //        this.time = time;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `arena` SET `fightTime`=@fightTime WHERE `uid`=@uid;");
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        cmd.Parameters.AddWithValue("@fightTime", time);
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

    //public class QueryUpdateLevelReward : AbstractDBQuery
    //{
    //    private int uid;
    //    private string levelReward;

    //    public QueryUpdateLevelReward(int uid, string levelReward)
    //    {
    //        this.uid = uid;
    //        this.levelReward = levelReward;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `arena` SET `levelReward`=@levelReward WHERE `uid`=@uid;");
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        cmd.Parameters.AddWithValue("@levelReward", levelReward);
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

    //public class QueryUpdateArenaFightResult : AbstractDBQuery
    //{
    //    private int uid;
    //    private int level;
    //    private int score;
    //    private int historyMaxScore;
    //    private int fightTotal;
    //    private int winTotal;
    //    private int winStreak;
    //    private int historyWinStreak;
    //    private string time;

    //    public QueryUpdateArenaFightResult(int uid, int level, int score, int historyMaxScore, int fightTotal, int winTotal,
    //        int winStreak, int historyWinStreak, string time)
    //    {
    //        this.uid = uid;
    //        this.level = level;
    //        this.score = score;
    //        this.historyMaxScore = historyMaxScore;
    //        this.fightTotal = fightTotal;
    //        this.winTotal = winTotal;
    //        this.winStreak = winStreak;
    //        this.historyWinStreak = historyWinStreak;
    //        this.time = time;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `arena` SET `level`=@level,`score`=@score,`historyMaxScore`=@historyMaxScore,`fightTotal`=@fightTotal,
    //                            `winTotal`=@winTotal,`winStreak`=@winStreak,`historyWinStreak`=@historyWinStreak,`fightTime`=@fightTime WHERE `uid`=@uid;");
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        cmd.Parameters.AddWithValue("@level", level);
    //        cmd.Parameters.AddWithValue("@score", score);
    //        cmd.Parameters.AddWithValue("@historyMaxScore", historyMaxScore);
    //        cmd.Parameters.AddWithValue("@fightTotal", fightTotal);
    //        cmd.Parameters.AddWithValue("@winTotal", winTotal);
    //        cmd.Parameters.AddWithValue("@winStreak", winStreak);
    //        cmd.Parameters.AddWithValue("@historyWinStreak", historyWinStreak);
    //        cmd.Parameters.AddWithValue("@fightTime", time);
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

    //public class QueryUpdateArenaMaxRankReward : AbstractDBQuery
    //{
    //    private int uid;
    //    private int id;
    //    public QueryUpdateArenaMaxRankReward(int uid, int id)
    //    {
    //        this.uid = uid;
    //        this.id = id;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `arena` SET `maxRankReward` = CONCAT(`maxRankReward`, '{0}|') WHERE `uid`=@uid;", id);
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        //cmd.Parameters.AddWithValue("@rank", rank);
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

    //public class QueryUpdateArenaDailyRankReward : AbstractDBQuery
    //{
    //    //private int uid;
    //    private int id;
    //    private int rankMin;
    //    private int rankMax;
    //    public QueryUpdateArenaDailyRankReward(int id, int rankMin, int rankMax)
    //    {
    //        //this.uid = uid;
    //        this.id = id;
    //        this.rankMin = rankMin;
    //        this.rankMax = rankMax;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `arena` SET dailyRankReward = CONCAT(`dailyRankReward`, '{0}|') where  CHAR_LENGTH(dailyRankReward) <= 900 AND `rank`>={1} AND `rank`<={2};", id, rankMin, rankMax);
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        //cmd.Parameters.AddWithValue("@uid", uid);
    //        //cmd.Parameters.AddWithValue("@rank", rank);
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

    //public class QueryClearArenaDailyRankReward : AbstractDBQuery
    //{
    //    private int uid;
    //    public QueryClearArenaDailyRankReward(int uid)
    //    {
    //        this.uid = uid;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = string.Format(@"UPDATE `arena` SET `dailyRankReward` = '' WHERE `uid`=@uid;");
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        //cmd.Parameters.AddWithValue("@rank", rank);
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
