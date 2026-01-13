using EnumerateUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryInsertContributionInfo : AbstractDBQuery
    {
        //CampActivityInfo info;
        int phaseNum;
        public QueryInsertContributionInfo(int phaseNum)
        {
            this.phaseNum = phaseNum;
        }
        public override bool Execute()
        {
            m_result = 1;
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO `server_contribution` (id,phaseNum) VALUES (1,@phaseNum);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@phaseNum", phaseNum);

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
    public class QueryLoadContribution : AbstractDBQuery
    {
        public int phaseNum;
        public int currentValue;

        public override bool Execute()
        {
            cmd.Parameters.Clear();
            m_result = -1;

            cmd.CommandText = "SELECT `phaseNum`,`currentValue` FROM `server_contribution` where id = 1;";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    phaseNum = reader.GetInt32(0);
                    currentValue = reader.GetInt32(1);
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
            }
            return true;
        }
       
    }

    public class QueryUpdateContribution : AbstractDBQuery
    {
        int phaseNum;
        int currentValue;
        public QueryUpdateContribution(int phaseNum, int currentValue)
        {
            this.phaseNum = phaseNum;
            this.currentValue = currentValue;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `server_contribution` SET phaseNum=@phaseNum,currentValue=@currentValue where id = 1;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@phaseNum", phaseNum);
            cmd.Parameters.AddWithValue("@currentValue", currentValue);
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