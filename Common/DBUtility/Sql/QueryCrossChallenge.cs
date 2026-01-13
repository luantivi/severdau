
using CommonUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using ServerModels.Arena;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryLoadCrossChallenge : AbstractDBQuery
    {
        private int uid;
        public CrossChallengeManagerInfo Info = new CrossChallengeManagerInfo();

        public QueryLoadCrossChallenge(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `rank`,`level`,`star`,`fightTotal`,`winTotal`,`serverReward`,`historyMaxStar`,
                                `historyMaxRank`,`activeReward`,`preliminaryReward`,`dailyFight`,`seasonFight`,  
                                 `timeKey`,`battleTeam`  FROM `cross_challenge` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);


            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Info.Rank = reader.GetInt32(0);
                    Info.Level = reader.GetInt32(1);
                    Info.Star = reader.GetInt32(2);
                    Info.FightTotal = reader.GetInt32(3);
                    Info.WinTotal = reader.GetInt32(4);
                    Info.ServerReward = reader.GetInt32(5);
                    Info.HistoryMaxStar = reader.GetInt32(6);
                    Info.HistoryMaxRank = reader.GetInt32(7);
                    Info.ActiveReward = reader.GetInt32(8);
                    Info.PreliminaryReward = reader.GetInt32(9);
                    Info.DailyFight = reader.GetInt32(10);
                    Info.SeasonFight = reader.GetInt32(11);
                    Info.LastFinalsRank = reader.GetInt32(12);
                    Info.BattleTeam = reader.GetInt32(13);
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

    public class QueryUpdateCrossChallengeRank : AbstractDBQuery
    {
        private int uid;
        private int rank;

        public QueryUpdateCrossChallengeRank(int uid, int rank)
        {
            this.uid = uid;
            this.rank = rank;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `cross_challenge` SET `rank`=@rank WHERE `uid`=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@rank", rank);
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

    public class QueryUpdateCrossChallengeServerReward : AbstractDBQuery
    {
        private int uid;
        private int serverReward;

        public QueryUpdateCrossChallengeServerReward(int uid, int serverReward)
        {
            this.uid = uid;
            this.serverReward = serverReward;
        }

        public override bool Execute()
        {
            if (uid > 0)
            {
                cmd.CommandText = string.Format(@"UPDATE `cross_challenge` SET `serverReward`=@serverReward WHERE `uid`=@uid;");
                cmd.Parameters.AddWithValue("@uid", uid);
            }
            else
            {
                cmd.CommandText = string.Format(@"UPDATE `cross_challenge` SET `serverReward`=@serverReward ;");
            }
            cmd.Parameters.AddWithValue("@serverReward", serverReward);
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


    public class QueryUpdateCrossChallengeReward : AbstractDBQuery
    {
        private int uid;
        private int activeReward;
        private int preliminaryReward;
        public QueryUpdateCrossChallengeReward(int uid, int activeReward, int preliminaryReward)
        {
            this.uid = uid;
            this.activeReward = activeReward;
            this.preliminaryReward = preliminaryReward;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `cross_challenge` SET `activeReward`=@activeReward,`preliminaryReward`=@preliminaryReward WHERE `uid`=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@activeReward", activeReward);
            cmd.Parameters.AddWithValue("@preliminaryReward", preliminaryReward);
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

    public class QueryUpdateCrossChallengeActiveReward : AbstractDBQuery
    {
        private int uid;
        private int activeReward;
        private int dailyFight;

        public QueryUpdateCrossChallengeActiveReward(int uid, int activeReward, int dailyFight)
        {
            this.uid = uid;
            this.activeReward = activeReward;
            this.dailyFight = dailyFight;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `cross_challenge` SET `activeReward`=@activeReward,`dailyFight`=@dailyFight WHERE `uid`=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@activeReward", activeReward);
            cmd.Parameters.AddWithValue("@dailyFight", dailyFight);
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


    public class QueryUpdateCrossChallengeResult : AbstractDBQuery
    {
        private int uid;
        private CrossChallengeManagerInfo info;

        public QueryUpdateCrossChallengeResult(int uid, CrossChallengeManagerInfo info)
        {
            this.uid = uid;
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `cross_challenge` SET `level`=@level,`star`=@star,`fightTotal`=@fightTotal,`winTotal`=@winTotal,
                       `historyMaxRank`=@historyMaxRank,`historyMaxStar`=@historyMaxStar,`dailyFight`=@dailyFight,
                        `seasonFight`=@seasonFight WHERE `uid`=@uid;";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@level", info.Level);
            cmd.Parameters.AddWithValue("@star", info.Star);
            cmd.Parameters.AddWithValue("@fightTotal", info.FightTotal);
            cmd.Parameters.AddWithValue("@winTotal", info.WinTotal);
            cmd.Parameters.AddWithValue("@historyMaxStar", info.HistoryMaxStar);
            cmd.Parameters.AddWithValue("@dailyFight", info.DailyFight);
            cmd.Parameters.AddWithValue("@seasonFight", info.SeasonFight);
            cmd.Parameters.AddWithValue("@historyMaxRank", info.HistoryMaxRank);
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


    public class QueryRefreshAllCrossChallengeResult : AbstractDBQuery
    {

        public QueryRefreshAllCrossChallengeResult()
        {
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `cross_challenge` SET `level`=@level,`star`=@star,
                       `activeReward`=@activeReward,`preliminaryReward`=@preliminaryReward,`dailyFight`=@dailyFight,
                        `battleTeam`=@battleTeam,`seasonFight`=@seasonFight;";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@level", 1);
            cmd.Parameters.AddWithValue("@star", 0);
            cmd.Parameters.AddWithValue("@activeReward", 0);
            cmd.Parameters.AddWithValue("@preliminaryReward", 0);
            cmd.Parameters.AddWithValue("@dailyFight", 0);
            cmd.Parameters.AddWithValue("@seasonFight", 0);
            cmd.Parameters.AddWithValue("@battleTeam", 0);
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
    public class QueryClearCrossChallengeTimeKey : AbstractDBQuery
    {
        public QueryClearCrossChallengeTimeKey()
        {
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `cross_challenge` SET `timeKey`=@timeKey WHERE `timeKey`> 0;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@timeKey", 0);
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

    public class QueryUpdaateCrossChallengeTimeKey : AbstractDBQuery
    {
        int uid;
        int timeKey;
        public QueryUpdaateCrossChallengeTimeKey(int uid, int timeKey)
        {
            this.uid = uid;
            this.timeKey = timeKey;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `cross_challenge` SET `timeKey`=@timeKey WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@timeKey", timeKey);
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

    public class QueryUpdaateCrossChallengeTeamId : AbstractDBQuery
    {
        int uid;
        int battleTeam;
        public QueryUpdaateCrossChallengeTeamId(int uid, int battleTeam)
        {
            this.uid = uid;
            this.battleTeam = battleTeam;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `cross_challenge` SET `battleTeam`=@battleTeam WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@battleTeam", battleTeam);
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
}
