using CommonUtility;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadCarnivalBoss : AbstractDBQuery
    {
        public CarnivalBossInfo Info = new CarnivalBossInfo();
        private int uid;

        public QueryLoadCarnivalBoss(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT level, degree, rewardedDegree, gotRankReward FROM carnival_boss WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Info.Level = reader.GetInt32(0);
                    Info.Degree = reader.GetDouble(1);
                    string rewardedDegreeStr = reader.GetString(2);
                    string[] rewardedDegrees = StringSplit.GetArray("|", rewardedDegreeStr);
                    foreach (var item in rewardedDegrees)
                    {
                        Info.RewardedDegreeList.Add(int.Parse(item));
                    }
                    Info.GotRankReward = reader.GetInt32(3);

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

    public class QueryUpdateCarnivalBossDegree : AbstractDBQuery
    {
        private int uid;
        private double degree;
        public QueryUpdateCarnivalBossDegree(int uid, double degree)
        {
            this.uid = uid;
            this.degree = degree;
        }
        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `carnival_boss` SET `degree`=@degree WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@degree", degree);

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

    public class QueryUpdateCarnivalBossRewardInfo : AbstractDBQuery
    {
        private int uid;
        private int level;
        private double degree;
        private List<int> rewardDegrees = new List<int>();
        public QueryUpdateCarnivalBossRewardInfo(int uid, int level, double degree, List<int> rewardDegrees)
        {
            this.uid = uid;
            this.level = level;
            this.degree = degree;
            if (rewardDegrees != null)
            {
                this.rewardDegrees = rewardDegrees;
            }            
        }
        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `carnival_boss` SET `level`=@level, `degree`=@degree, `rewardedDegree`=@rewardedDegree WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@level", level);
            cmd.Parameters.AddWithValue("@degree", degree);
            string rewardDegreeStr = string.Join("|", rewardDegrees);
            cmd.Parameters.AddWithValue("@rewardedDegree", rewardDegreeStr);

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

    public class QueryClearCarnivalBoss : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `carnival_boss` SET `level`=1,`degree`=0.00, `rewardedDegree`='', `gotRankReward`=0;");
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

    public class QueryUpdateCarnivalBossRankRewardGetInfo : AbstractDBQuery
    {
        private int uid;
        private int gotRankReward;
        public QueryUpdateCarnivalBossRankRewardGetInfo(int uid, int gotRankReward)
        {
            this.uid = uid;
            this.gotRankReward = gotRankReward;
        }
        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `carnival_boss` SET `gotRankReward`=@gotRankReward WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@gotRankReward", gotRankReward);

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
