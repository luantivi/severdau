using CommonUtility;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadCanoeInfo : AbstractDBQuery
    {
        private int uid;
        public CanoeInfo Info = new CanoeInfo();

        public QueryLoadCanoeInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `curDistance`, `score`,`matchRewards`,`trainCount` FROM `canoe` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Info.CurDistance = reader.GetInt32(0);
                    Info.Score = reader.GetInt32(1);
                    string rewardsStr = reader.GetString(2);
                    string[] rewardsArr = StringSplit.GetArray("|", rewardsStr);
                    foreach (var rewardId in rewardsArr)
                    {
                        Info.MatchRewards.Add(int.Parse(rewardId));
                    }
                    Info.TrainCount = reader.GetInt32(3);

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

    public class QueryUpdateCanoeInfo : AbstractDBQuery
    {
        private int uid, distance, score;       
        public QueryUpdateCanoeInfo(int uid, int distance, int score)
        {
            this.uid = uid;
            this.distance = distance;
            this.score = score;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `canoe` SET curDistance = @curDistance, score = @score WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@curDistance", distance);
            cmd.Parameters.AddWithValue("@score", score);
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

    public class QueryUpdateCanoeTrainCount : AbstractDBQuery
    {
        private int uid, trainCount;
        public QueryUpdateCanoeTrainCount(int uid, int trainCount)
        {
            this.uid = uid;
            this.trainCount = trainCount;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `canoe` SET trainCount = @trainCount WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@trainCount", trainCount);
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

    public class QueryUpdateCanoeMatchRewards : AbstractDBQuery
    {
        private int uid;
        private string rewards;
        public QueryUpdateCanoeMatchRewards(int uid, string rewards)
        {
            this.uid = uid;
            this.rewards = rewards;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `canoe` SET matchRewards = @matchRewards WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@matchRewards", rewards);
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

    public class QueryClearCanoe : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `canoe` SET `curDistance`=0,`score`=0, `matchRewards`='', `trainCount`=0;");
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
