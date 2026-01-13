using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadShrekland : AbstractDBQuery
    {
        private int uid;
        public ShreklandInfo Info { get; private set; }

        public QueryLoadShrekland(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `rewardLevel`, `stepIndex`, `score`, `gridRewards`, `scoreRewards` FROM `shrekland` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int rewardLevel = reader.GetInt32(0);
                    int stepIndex = reader.GetInt32(1);
                    int score = reader.GetInt32(2);
                    List<int> gridRewards = reader.GetString(3).ToList('|');
                    List<int> scoreRewards = reader.GetString(4).ToList('|');
                    Info = new ShreklandInfo(rewardLevel, stepIndex, score, gridRewards, scoreRewards);
                  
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

    public class QueryUpdateShreklandInfo : AbstractDBQuery
    {
        private int uid, rewardLevel, stepIndex, score;
        private string gridRewards, scoreRewards;
        public QueryUpdateShreklandInfo(int uid, int rewardLevel, int stepIndex, int score, string gridRewards, string scoreRewards)
        {
            this.uid = uid;
            this.rewardLevel = rewardLevel;
            this.stepIndex = stepIndex;
            this.score = score;
            this.gridRewards = gridRewards;
            this.scoreRewards = scoreRewards;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `shrekland` SET rewardLevel = @rewardLevel, stepIndex = @stepIndex, score = @score, gridRewards = @gridRewards, scoreRewards = @scoreRewards WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@rewardLevel", rewardLevel);
            cmd.Parameters.AddWithValue("@stepIndex", stepIndex);
            cmd.Parameters.AddWithValue("@score", score);
            cmd.Parameters.AddWithValue("@gridRewards", gridRewards);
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

    public class QueryUpdateShreklandGridRewards : AbstractDBQuery
    {
        private int uid;
        private string gridRewards;
        public QueryUpdateShreklandGridRewards(int uid, string gridRewards)
        {
            this.uid = uid;
            this.gridRewards = gridRewards;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `shrekland` SET gridRewards = @gridRewards WHERE uid=@uid;";
            cmd.Parameters.AddWithValue("@gridRewards", gridRewards);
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

    public class QueryUpdateShreklandScoreRewards : AbstractDBQuery
    {
        private int uid;
        private string scoreRewards;
        public QueryUpdateShreklandScoreRewards(int uid, string scoreRewards)
        {
            this.uid = uid;
            this.scoreRewards = scoreRewards;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `shrekland` SET scoreRewards = @scoreRewards WHERE uid=@uid;";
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

    public class QueryClearShreklandInfo : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `shrekland` SET `rewardLevel`=1, `stepIndex`=0, `score`=0, `gridRewards`='', `scoreRewards`='';");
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
