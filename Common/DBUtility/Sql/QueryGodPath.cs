using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryLoadGodPath : AbstractDBQuery
    {
        private readonly int uid;
        public Dictionary<int, GodPathDBInfo> GodPathHero = new Dictionary<int, GodPathDBInfo>();

        public QueryLoadGodPath(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT heroId, stage, affinity, huntingCount, secretAreaTier, assignFight,sevenFightStage,
                                                sevenFightWinCount,trainBodyHP,trainBodyStage,currStageState,sevenFightState,sevenFightHP,trainBodyBuy,
                                                heartDailyCount,heartBuyCount,heartUseCount,heartCurrentValue,heartState,heartRewards,
                                                tridentBuyCount,tridentUseCount,tridentCurrentValue,tridentState,acroessOceanPuzzle FROM `god_path` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    GodPathDBInfo hero = new GodPathDBInfo()
                    {
                        HeroId = reader.GetInt32(0),
                        Stage = reader.GetInt32(1),
                        Affinity = reader.GetInt32(2),
                        HuntingCount = reader.GetInt32(3),
                        SecretAreaTier = reader.GetInt32(4),
                        AssignFight = reader.GetBoolean(5),
                        SevenFightStage = reader.GetInt32(6),
                        SevenFightWinCount = reader.GetInt32(7),
                        TrainBodyHP = reader.GetInt32(8),
                        TrainBodyStage = reader.GetInt32(9),
                        CurrStageState = reader.GetInt32(10),
                        SevenFightState = reader.GetInt32(11),
                        SevenFightHP = reader.GetInt32(12),
                        TrainBodyBuy = reader.GetBoolean(13),

                        HeartDailyCount = reader.GetInt32(14),
                        HeartBuyCount = reader.GetInt32(15),
                        HeartUseCount = reader.GetInt32(16),
                        HeartCurrentValue = reader.GetInt32(17),
                        HeartState = reader.GetInt32(18),
                        HeartRewards = reader.GetString(19),

                        TridentBuyCount = reader.GetInt32(20),
                        TridentUseCount = reader.GetInt32(21),
                        TridentCurrentValue = reader.GetInt32(22),
                        TridentState = reader.GetInt32(23),
                        AcroessOceanPuzzle = reader.GetString(24),
                    };

                    GodPathHero[hero.HeroId] = hero;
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
                //conn.Close();
            }
            return true;
        }

        
    }

    public class QueryInsertGodPath : AbstractDBQuery
    {
        readonly int uid;
        readonly GodPathDBInfo info;

        public QueryInsertGodPath(int uid, GodPathDBInfo info)
        {
            this.uid = uid;
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `god_path` (`uid`,`heroId`,`stage`,`affinity`,`huntingCount`,`secretAreaTier`,`assignFight`,`sevenFightStage`,`sevenFightState`,
                                `sevenFightWinCount`,`trainBodyHP`,`trainBodyStage`,`currStageState`,`sevenFightHP`,`trainBodyBuy`,heartDailyCount,heartBuyCount,heartUseCount,
                                heartCurrentValue,heartState,heartRewards,tridentBuyCount,tridentUseCount,tridentCurrentValue,tridentState,acroessOceanPuzzle) 
                                VALUES   (@uid,@heroId,@stage,@affinity,@huntingCount,@secretAreaTier,@assignFight,@sevenFightStage,@sevenFightState,
                                @sevenFightWinCount,@trainBodyHP,@trainBodyStage,@currStageState,@sevenFightHP,@trainBodyBuy,@heartDailyCount,@heartBuyCount,@heartUseCount,
                                @heartCurrentValue,@heartState,@heartRewards,@tridentBuyCount,@tridentUseCount,@tridentCurrentValue,@tridentState,@acroessOceanPuzzle;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", info.HeroId);
            cmd.Parameters.AddWithValue("@stage", info.Stage);
            cmd.Parameters.AddWithValue("@affinity", info.Affinity);
            cmd.Parameters.AddWithValue("@huntingCount", info.HuntingCount);
            cmd.Parameters.AddWithValue("@secretAreaTier", info.SecretAreaTier);
            cmd.Parameters.AddWithValue("@assignFight", info.AssignFight);
            cmd.Parameters.AddWithValue("@sevenFightStage", info.SevenFightStage);
            cmd.Parameters.AddWithValue("@sevenFightState", info.SevenFightState);
            cmd.Parameters.AddWithValue("@sevenFightWinCount", info.SevenFightWinCount);
            cmd.Parameters.AddWithValue("@trainBodyHP", info.TrainBodyHP);
            cmd.Parameters.AddWithValue("@trainBodyStage", info.TrainBodyStage);
            cmd.Parameters.AddWithValue("@currStageState", info.CurrStageState);
            cmd.Parameters.AddWithValue("@sevenFightHP", info.SevenFightHP);
            cmd.Parameters.AddWithValue("@trainBodyBuy", info.TrainBodyBuy);

            cmd.Parameters.AddWithValue("@heartDailyCount", info.HeartDailyCount);
            cmd.Parameters.AddWithValue("@heartBuyCount", info.HeartBuyCount);
            cmd.Parameters.AddWithValue("@heartUseCount", info.HeartUseCount);
            cmd.Parameters.AddWithValue("@heartCurrentValue", info.HeartCurrentValue);
            cmd.Parameters.AddWithValue("@heartState", info.HeartState);
            cmd.Parameters.AddWithValue("@heartRewards", info.HeartRewards);

            cmd.Parameters.AddWithValue("@tridentBuyCount", info.TridentBuyCount);
            cmd.Parameters.AddWithValue("@tridentUseCount", info.TridentUseCount);
            cmd.Parameters.AddWithValue("@tridentCurrentValue", info.TridentCurrentValue);
            cmd.Parameters.AddWithValue("@tridentState", info.TridentState);
            cmd.Parameters.AddWithValue("@acroessOceanPuzzle", info.AcroessOceanPuzzle);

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
      
            return true;
        }
    }

    public class QueryUpdateGodHeroInfo : AbstractDBQuery
    {
        int uid;
        GodPathDBInfo info;

        public QueryUpdateGodHeroInfo(int uid, GodPathDBInfo info)
        {
            this.uid = uid;
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `god_path` SET stage=@stage,affinity=@affinity,huntingCount=@huntingCount,secretAreaTier=@secretAreaTier,assignFight=@assignFight,
                                sevenFightStage=@sevenFightStage,sevenFightState=@sevenFightState,sevenFightWinCount=@sevenFightWinCount,trainBodyHP=@trainBodyHP,
                                trainBodyStage=@trainBodyStage,currStageState=@currStageState,sevenFightHP=@sevenFightHP,trainBodyBuy=@trainBodyBuy,heartDailyCount=@heartDailyCount,
                                heartBuyCount=@heartBuyCount,heartUseCount=@heartUseCount,heartCurrentValue=@heartCurrentValue,heartState=@heartState,heartRewards=@heartRewards,
                                tridentBuyCount=@tridentBuyCount,tridentUseCount=@tridentUseCount,tridentCurrentValue=@tridentCurrentValue,tridentState=@tridentState,
                                acroessOceanPuzzle=@acroessOceanPuzzle WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", info.HeroId);
            cmd.Parameters.AddWithValue("@stage", info.Stage);
            cmd.Parameters.AddWithValue("@affinity", info.Affinity);
            cmd.Parameters.AddWithValue("@huntingCount", info.HuntingCount);
            cmd.Parameters.AddWithValue("@secretAreaTier", info.SecretAreaTier);
            cmd.Parameters.AddWithValue("@assignFight", info.AssignFight);
            cmd.Parameters.AddWithValue("@sevenFightStage", info.SevenFightStage);
            cmd.Parameters.AddWithValue("@sevenFightState", info.SevenFightState);
            cmd.Parameters.AddWithValue("@sevenFightWinCount", info.SevenFightWinCount);
            cmd.Parameters.AddWithValue("@trainBodyHP", info.TrainBodyHP);
            cmd.Parameters.AddWithValue("@trainBodyStage", info.TrainBodyStage);
            cmd.Parameters.AddWithValue("@currStageState", info.CurrStageState);
            cmd.Parameters.AddWithValue("@sevenFightHP", info.SevenFightHP);
            cmd.Parameters.AddWithValue("@trainBodyBuy", info.TrainBodyBuy);

            cmd.Parameters.AddWithValue("@heartDailyCount", info.HeartDailyCount);
            cmd.Parameters.AddWithValue("@heartBuyCount", info.HeartBuyCount);
            cmd.Parameters.AddWithValue("@heartUseCount", info.HeartUseCount);
            cmd.Parameters.AddWithValue("@heartCurrentValue", info.HeartCurrentValue);
            cmd.Parameters.AddWithValue("@heartState", info.HeartState);
            cmd.Parameters.AddWithValue("@heartRewards", info.HeartRewards);

            cmd.Parameters.AddWithValue("@tridentBuyCount", info.TridentBuyCount);
            cmd.Parameters.AddWithValue("@tridentUseCount", info.TridentUseCount);
            cmd.Parameters.AddWithValue("@tridentCurrentValue", info.TridentCurrentValue);
            cmd.Parameters.AddWithValue("@tridentState", info.TridentState);
            cmd.Parameters.AddWithValue("@acroessOceanPuzzle", info.AcroessOceanPuzzle);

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

    public class QueryUpdateGodHeroAffinity : AbstractDBQuery
    {
        int uid, heroId, affinity, state;

        public QueryUpdateGodHeroAffinity(int uid, int heroId, int affinity, int state)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.affinity = affinity;
            this.state = state;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `god_path` SET affinity=@affinity, currStageState=@currStageState WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@affinity", affinity);
            cmd.Parameters.AddWithValue("@currStageState", state);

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

    public class QueryUpdateGodHeroStageFinished : AbstractDBQuery
    {
        int uid, heroId,state;

        public QueryUpdateGodHeroStageFinished(int uid, int heroId, int state)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.state = state;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `god_path` SET currStageState=@currStageState WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@currStageState", state);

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
 
            return true;
        }
    }

    public class QueryUpdateGodHeroHuntingCount : AbstractDBQuery
    {
        int uid, heroId, count;

        public QueryUpdateGodHeroHuntingCount(int uid, int heroId, int count)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.count = count;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `god_path` SET huntingCount=@huntingCount WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@huntingCount", count);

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


    public class QueryUpdateGodHeroSecretAreaTire : AbstractDBQuery
    {
        int uid, heroId, count;

        public QueryUpdateGodHeroSecretAreaTire(int uid, int heroId, int count)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.count = count;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `god_path` SET secretAreaTier=@secretAreaTier WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@secretAreaTier", count);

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

    public class QueryUpdateGodHeroAssignFight : AbstractDBQuery
    {
        int uid, heroId;
        bool finished;

        public QueryUpdateGodHeroAssignFight(int uid, int heroId, bool finished)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.finished = finished;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `god_path` SET assignFight=@assignFight WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@assignFight", finished ? 1 : 0);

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

    public class QueryUpdateGodHeroSevenFight : AbstractDBQuery
    {
        int uid, heroId, stage, winCount, state,hp;

        public QueryUpdateGodHeroSevenFight(int uid, int heroId, int stage, int winCount, int state, int hp)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.stage = stage;
            this.winCount = winCount;
            this.state = state;
            this.hp = hp;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `god_path` SET sevenFightStage=@sevenFightStage, sevenFightState=@sevenFightState, sevenFightWinCount = @sevenFightWinCount," +
                "sevenFightHP=@sevenFightHP WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@sevenFightStage", stage);
            cmd.Parameters.AddWithValue("@sevenFightState", state);
            cmd.Parameters.AddWithValue("@sevenFightWinCount", winCount);
            cmd.Parameters.AddWithValue("@sevenFightHP", hp);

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


    public class QueryUpdateGodHeroTrainBody : AbstractDBQuery
    {
        int uid, heroId, hp, stage;
        bool buy;

        public QueryUpdateGodHeroTrainBody(int uid, int heroId, int hp, int stage, bool buy)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.hp = hp;
            this.stage = stage;
            this.buy = buy;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `god_path` SET trainBodyHP=@trainBodyHP, trainBodyStage = @trainBodyStage,trainBodyBuy = @trainBodyBuy WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@trainBodyHP", hp);
            cmd.Parameters.AddWithValue("@trainBodyStage", stage);
            cmd.Parameters.AddWithValue("@trainBodyBuy", buy);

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

    public class QueryUpdateGodHeroTrainBodyHP : AbstractDBQuery
    {
        int uid, heroId, hp;

        public QueryUpdateGodHeroTrainBodyHP(int uid, int heroId, int hp)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.hp = hp;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `god_path` SET trainBodyHP=@trainBodyHP WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@trainBodyHP", hp);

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

    public class QueryUpdateGodHeroTrainBodyStage : AbstractDBQuery
    {
        int uid, heroId, stage;
        bool buy;

        public QueryUpdateGodHeroTrainBodyStage(int uid, int heroId, int stage, bool buy)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.stage = stage;
            this.buy = buy;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `god_path` SET trainBodyStage=@trainBodyStage,trainBodyBuy = @trainBodyBuy WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId); 
            cmd.Parameters.AddWithValue("@trainBodyStage", stage);
            cmd.Parameters.AddWithValue("@trainBodyBuy", buy);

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

    public class QueryUpdateGodHeroOceanHeart : AbstractDBQuery
    {
        int uid, heroId, dailyCount, buyCount, useCount, currentValue, state;
        string rewards;

        public QueryUpdateGodHeroOceanHeart(int uid, int heroId, int dailyCount, int buyCount, int useCount, int currentValue, int state, string rewards)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.dailyCount = dailyCount;
            this.buyCount = buyCount;
            this.useCount = useCount;
            this.currentValue = currentValue;
            this.state = state;
            this.rewards = rewards;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `god_path` SET heartDailyCount=@dailyCount, heartBuyCount=@buyCount, heartUseCount = @useCount," +
                "heartCurrentValue=@currentValue, heartState=@state, heartRewards=@rewards WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@dailyCount", dailyCount);
            cmd.Parameters.AddWithValue("@buyCount", buyCount);
            cmd.Parameters.AddWithValue("@useCount", useCount);
            cmd.Parameters.AddWithValue("@currentValue", currentValue);
            cmd.Parameters.AddWithValue("@state", state);
            cmd.Parameters.AddWithValue("@rewards", rewards);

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

    public class QueryUpdateGodHeroTrident : AbstractDBQuery
    {
        int uid, heroId, buyCount, useCount, currentValue, state;

        public QueryUpdateGodHeroTrident(int uid, int heroId, int buyCount, int useCount, int currentValue, int state)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.buyCount = buyCount;
            this.useCount = useCount;
            this.currentValue = currentValue;
            this.state = state;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `god_path` SET tridentBuyCount=@buyCount, tridentUseCount=@useCount, tridentCurrentValue=@currentValue,tridentState=@state
                                WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@buyCount", buyCount);
            cmd.Parameters.AddWithValue("@useCount", useCount);
            cmd.Parameters.AddWithValue("@currentValue", currentValue);
            cmd.Parameters.AddWithValue("@state", state);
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

    public class QueryUpdateGodHeroAcrossOceanDiff : AbstractDBQuery
    {
        int uid, acroessOceanDiff;

        public QueryUpdateGodHeroAcrossOceanDiff(int uid, int acroessOceanDiff)
        {
            this.uid = uid;
            this.acroessOceanDiff = acroessOceanDiff;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET acroessOceanDiff=@acroessOceanDiff WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@acroessOceanDiff", acroessOceanDiff);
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

    public class QueryUpdateGodHeroAcrossOceanPuzzle : AbstractDBQuery
    {
        int uid, heroId;
        string acroessOceanPuzzle;

        public QueryUpdateGodHeroAcrossOceanPuzzle(int uid, int heroId, string acroessOceanPuzzle)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.acroessOceanPuzzle = acroessOceanPuzzle;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `god_path` SET acroessOceanPuzzle=@acroessOceanPuzzle WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@acroessOceanPuzzle", acroessOceanPuzzle);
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
