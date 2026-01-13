using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadNineTest : AbstractDBQuery
    {
        private int uid;
        public NineTestInfo Info { get; private set; }

        public QueryLoadNineTest(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `score`, `curRewards`, `indexRewards`, `scoreRewards` FROM `nine_test` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Info = new NineTestInfo();
                    Info.Score = reader.GetInt32(0);
                    Info.CurRewards = reader.GetString(1).ToList('|');
                    Info.IndexRewards = reader.GetString(2).ToDictionary('|', ':');
                    Info.ScoreRewards = reader.GetString(3).ToList('|');
                    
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

    public class QueryUpdateNineTestRewardInfo : AbstractDBQuery
    {
        private int uid, score;
        private string curRewards, indexRewards;
        public QueryUpdateNineTestRewardInfo(int uid, int score, string curRewards, string indexRewards)
        {
            this.uid = uid;
            this.score = score;
            this.curRewards = curRewards;
            this.indexRewards = indexRewards;          
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `nine_test` SET score = @score, curRewards = @curRewards, indexRewards = @indexRewards WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@score", score);
            cmd.Parameters.AddWithValue("@curRewards", curRewards);
            cmd.Parameters.AddWithValue("@indexRewards", indexRewards);         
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

    public class QueryUpdateNineTestScoreRewards : AbstractDBQuery
    {
        private int uid;
        private string scoreRewards;
        public QueryUpdateNineTestScoreRewards(int uid, string scoreRewards)
        {
            this.uid = uid;
            this.scoreRewards = scoreRewards;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `nine_test` SET scoreRewards = @scoreRewards  WHERE uid=@uid;";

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

     public class QueryClearNineTest : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `nine_test` SET `score`=0, `curRewards`='', `indexRewards`='', `scoreRewards`='';");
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
