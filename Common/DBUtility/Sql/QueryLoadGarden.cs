using System;
using ServerModels;

namespace DBUtility
{
    public class QueryLoadGarden : AbstractDBQuery
    {
        private int uid;

        public GardenInfo GardenInfo { get; set; }

        public QueryLoadGarden(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT score, seedInfo,scoreReward FROM `garden` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                GardenInfo = new GardenInfo();
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    GardenInfo.Score = reader.GetInt32(0);
                    GardenInfo.SeedInfos = reader.GetString(1);
                    GardenInfo.ScoreReward = reader.GetString(2);
                    GardenInfo.Parse();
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

    public class QueryUpdateGardenInfo : AbstractDBQuery
    {
        int uid;
        GardenInfo gardenInfo;

        public QueryUpdateGardenInfo(int uid, GardenInfo gardenInfo)
        {
            this.uid = uid;
            this.gardenInfo = gardenInfo;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `garden` SET `score`=@score,`seedInfo`=@seedInfo, `scoreReward` = @scoreReward WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@score", gardenInfo.Score);
            cmd.Parameters.AddWithValue("@seedInfo", gardenInfo.GetSeedInfo());
            cmd.Parameters.AddWithValue("@scoreReward", gardenInfo.GetScoreRewardInfo());
            cmd.Parameters.AddWithValue("@uid", uid);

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
