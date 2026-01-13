using ServerModels;
using System;

namespace DBUtility
{
    public class QueryLoadIslandHigh : AbstractDBQuery
    {
        private readonly int uid;
        public IslandHighDbInfo IslandHighDbInfo;
        public QueryLoadIslandHigh(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT gridIndex,stageReward,totalReward FROM `islandhigh` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    IslandHighDbInfo = new IslandHighDbInfo(reader.GetInt32(0), reader.GetString(1), reader.GetString(2));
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


    public class QueryUpdateIslandHigh: AbstractDBQuery
    {
        private int uid;
        private IslandHighDbInfo info;

        public QueryUpdateIslandHigh(int uid, IslandHighDbInfo info)
        {
            this.uid = uid;
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `islandhigh` SET gridIndex=@gridIndex,stageReward=@stageReward,totalReward=@totalReward WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@gridIndex", info.GridIndex);
            cmd.Parameters.AddWithValue("@stageReward", info.StageRewardList.ToString("|"));
            cmd.Parameters.AddWithValue("@totalReward", info.TotalRewardList.ToString("|"));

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

    public class QueryClearIslandHighInfo : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `islandhigh` SET gridIndex=0, `stageReward`='',`totalReward`='' WHERE `uid`>0;");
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
            return true;
        }
    }
}
