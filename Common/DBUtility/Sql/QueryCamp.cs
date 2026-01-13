using EnumerateUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryInsertCampActivityInfo : AbstractDBQuery
    {
        //CampActivityInfo info;
        int phaseNum;
        public QueryInsertCampActivityInfo(int phaseNum=0)
        {
            this.phaseNum = phaseNum;
        }
        public override bool Execute()
        {
            m_result = 1;
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO `camp_activity` (phaseNum) VALUES (@phaseNum);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@phaseNum", phaseNum);
            //cmd.Parameters.AddWithValue("@buildBeginTime", info.BuildBeginTime);
            //cmd.Parameters.AddWithValue("@buildRewardTime", info.BuildRewardTime);
            //cmd.Parameters.AddWithValue("@buildEndTime", info.BuildEndTime);
            //cmd.Parameters.AddWithValue("@battleBeginTime", info.BattleBeginTime);
            //cmd.Parameters.AddWithValue("@battleEndTime", info.BattleEndTime);
            //cmd.Parameters.AddWithValue("@battleFinalBeginTime", info.BattleFinalBeginTime);

            try
            {
                cmd.ExecuteNonQuery();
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
            }

            return true;
        }

    }
    public class QueryLoadCampActivityInfo : AbstractDBQuery
    {
       public CampActivityInfo activityInfo = new CampActivityInfo();

        public QueryLoadCampActivityInfo()
        {

        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();
            m_result = -1;

            cmd.CommandText = "SELECT `phaseNum` FROM `camp_activity`;";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    activityInfo.PhaseNum = reader.GetInt32(0);
                    //activityInfo.BuildBeginTime = reader.GetDateTime(1);
                    //activityInfo.BuildRewardTime = reader.GetDateTime(2);
                    //activityInfo.BuildEndTime = reader.GetDateTime(3);
                    //activityInfo.BuildingValue = reader.GetInt32(4);
                    //activityInfo.BattleBeginTime = reader.GetDateTime(5);
                    //activityInfo.BattleEndTime = reader.GetDateTime(6);
                    //activityInfo.BattleFinalBeginTime = reader.GetDateTime(7);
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

    public class QueryUpdateCampActivityInfo : AbstractDBQuery
    {
        CampActivityInfo info;
        public QueryUpdateCampActivityInfo(CampActivityInfo info)
        {
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `camp_activity` SET phaseNum=@phaseNum;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@phaseNum", info.PhaseNum);
            //cmd.Parameters.AddWithValue("@buildBeginTime", info.BuildBeginTime);
            //cmd.Parameters.AddWithValue("@buildRewardTime", info.BuildRewardTime);
            //cmd.Parameters.AddWithValue("@buildEndTime", info.BuildEndTime);
            //cmd.Parameters.AddWithValue("@battleBeginTime", info.BattleBeginTime);
            //cmd.Parameters.AddWithValue("@battleEndTime", info.BattleEndTime);
            //cmd.Parameters.AddWithValue("@battleFinalBeginTime", info.BattleFinalBeginTime);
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

    public class QueryUpdateCampActivityPhase : AbstractDBQuery
    {
        int phase;
        public QueryUpdateCampActivityPhase(int phase)
        {
            this.phase = phase;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `camp_activity` SET phaseNum=@phaseNum;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@phaseNum",phase);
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