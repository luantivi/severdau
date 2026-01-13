using ServerModels;
using System;

namespace DBUtility
{
    public class QueryLoadTrident : AbstractDBQuery
    {
        private readonly int uid;
        public TridentDbInfo TridentDbInfo;
        public QueryLoadTrident(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT pullTotalNum,tier,gotReward,tierReward,totalGotReward,shovelNum FROM `trident` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    TridentDbInfo = new TridentDbInfo()
                    {
                        PullTotalNum = reader.GetInt32(0),
                        Tier = reader.GetInt32(1),
                        GotRewardList = reader.GetString(2).ToList('|'),
                        IsTierReward = reader.GetBoolean(3),
                        TotalGotRewardList = reader.GetString(4).ToList('|'),
                        ShovelNum = reader.GetInt32(5),
                    };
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

    public class QueryClearTrident : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `trident` SET `pullTotalNum`=0,`tier` = 0, `gotReward`='', `tierReward`=0,`totalGotReward`='',`shovelNum`=0 WHERE `uid`>0;");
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

    public class QueryUpdateTrident : AbstractDBQuery
    {
        private int uid;
        private TridentDbInfo info;

        public QueryUpdateTrident(int uid, TridentDbInfo info)
        {
            this.uid = uid;
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `trident` SET pullTotalNum=@pullTotalNum,tier=@tier,gotReward=@gotReward,tierReward=@tierReward,totalGotReward=@totalGotReward,shovelNum=@shovelNum WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@pullTotalNum", info.PullTotalNum);
            cmd.Parameters.AddWithValue("@tier", info.Tier);
            cmd.Parameters.AddWithValue("@gotReward", info.GotRewardList.ToString("|"));
            cmd.Parameters.AddWithValue("@totalGotReward", info.TotalGotRewardList.ToString("|"));
            cmd.Parameters.AddWithValue("@tierReward", info.IsTierReward);
            cmd.Parameters.AddWithValue("@shovelNum", info.ShovelNum);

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
}
