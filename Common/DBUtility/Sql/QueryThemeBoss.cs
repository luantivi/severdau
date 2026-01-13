using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadThemeBoss : AbstractDBQuery
    {
        private int uid;
        public int Period;
        public int Level;
        public double Degree;
        public string RewardedDegree;

        public QueryLoadThemeBoss(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT period, level, degree, rewardedDegree FROM theme_boss WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Period = reader.GetInt32(0);
                    Level = reader.GetInt32(1);
                    Degree = reader.GetDouble(2);
                    RewardedDegree = reader.GetString(3);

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

    public class QueryInsertThemeBossInfo : AbstractDBQuery
    {
        private int uid;
        private int period;

        public QueryInsertThemeBossInfo(int uid, int period)
        {
            this.uid = uid;
            this.period = period;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `theme_boss` (uid, period) VALUES (@uid,@period);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);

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

    public class QueryUpdateThemeBossDegree : AbstractDBQuery
    {
        private int uid;
        private double degree;
        public QueryUpdateThemeBossDegree(int uid, double degree)
        {
            this.uid = uid;
            this.degree = degree;
        }
        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `theme_boss` SET `degree`=@degree WHERE uid=@uid;";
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

    public class QueryUpdateThemeBossRewardInfo : AbstractDBQuery
    {
        private int uid;
        private int level;
        private double degree;
        private string rewardedDegree;
        public QueryUpdateThemeBossRewardInfo(int uid, int level, double degree, string rewardedDegree)
        {
            this.uid = uid;
            this.level = level;
            this.degree = degree;
            this.rewardedDegree = rewardedDegree;
        }
        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `theme_boss` SET `level`=@level, `degree`=@degree, `rewardedDegree`=@rewardedDegree WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@level", level);
            cmd.Parameters.AddWithValue("@degree", degree);
            cmd.Parameters.AddWithValue("@rewardedDegree", rewardedDegree);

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

    public class QueryUpdateThemeBossInfo : AbstractDBQuery
    {
        private int uid;
        private int period;
        private int level;
        private double degree;
        private string rewardedDegree;
        public QueryUpdateThemeBossInfo(int uid, int period, int level, double degree, string rewardedDegree)
        {
            this.uid = uid;
            this.period = period;
            this.level = level;
            this.degree = degree;
            this.rewardedDegree = rewardedDegree;
        }
        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `theme_boss` SET `period`=@period, `level`=@level, `degree`=@degree, `rewardedDegree`=@rewardedDegree WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@level", level);
            cmd.Parameters.AddWithValue("@degree", degree);
            cmd.Parameters.AddWithValue("@rewardedDegree", rewardedDegree);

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
