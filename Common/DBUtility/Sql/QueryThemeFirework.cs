using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadThemeFirework : AbstractDBQuery
    {
        private int uid;
        public ThemeFireworkInfo Info { get; private set; }

        public QueryLoadThemeFirework(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `score`, `highestUseCount`, `scoreRewards`, `highestUseCountRewards` FROM `theme_firework` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Info = new ThemeFireworkInfo();
                    Info.Score = reader.GetInt32(0);
                    Info.HighestUseCount = reader.GetInt32(1);                   
                    Info.ScoreRewards = reader.GetString(2).ToList('|');
                    Info.HighestUseCountRewards = reader.GetString(3).ToList('|');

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

    public class QueryUpdateThemeFireworkUseInfo : AbstractDBQuery
    {
        private int uid, score, highestUseCount;      
        public QueryUpdateThemeFireworkUseInfo(int uid, int score, int highestUseCount)
        {
            this.uid = uid;
            this.score = score;
            this.highestUseCount = highestUseCount;        
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `theme_firework` SET score = @score, highestUseCount = @highestUseCount  WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@score", score);
            cmd.Parameters.AddWithValue("@highestUseCount", highestUseCount);
            cmd.Parameters.AddWithValue("@uid", uid);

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

    public class QueryUpdateThemeFireworkScoreRewards : AbstractDBQuery
    {
        private int uid;
        private string scoreRewards;
        public QueryUpdateThemeFireworkScoreRewards(int uid, string scoreRewards)
        {
            this.uid = uid;
            this.scoreRewards = scoreRewards;         
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `theme_firework` SET scoreRewards = @scoreRewards WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@scoreRewards", scoreRewards);
            cmd.Parameters.AddWithValue("@uid", uid);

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

    public class QueryUpdateThemeFireworkUseCountRewards : AbstractDBQuery
    {
        private int uid;
        private string useCountRewards;
        public QueryUpdateThemeFireworkUseCountRewards(int uid, string useCountRewards)
        {
            this.uid = uid;
            this.useCountRewards = useCountRewards;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `theme_firework` SET highestUseCountRewards = @highestUseCountRewards WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@highestUseCountRewards", useCountRewards);
            cmd.Parameters.AddWithValue("@uid", uid);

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

    public class QueryClearThemeFirework : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `theme_firework` SET `score`=0, `highestUseCount`=0, `scoreRewards`='', `highestUseCountRewards`='';");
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
}
