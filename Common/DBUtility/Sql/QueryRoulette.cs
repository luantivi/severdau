using System;
using ServerModels;

namespace DBUtility
{
    public class QueryLoadRoulette : AbstractDBQuery
    {
        int uid;

        public RouletteInfo Info { get; private set; }

        public QueryLoadRoulette(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = $"SELECT score,idList,rewardList FROM roulette WHERE uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Info = new RouletteInfo
                    {
                        Score = reader.GetInt32(0),
                        IdList = reader.GetString(1).ToList('|'),
                        RewardList = reader.GetString(2).ToList('|'),
                    };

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
            }
            return true;
        }
    }

    public class QueryUpdateRoulette : AbstractDBQuery
    {
        private int uid;
        private RouletteInfo info;

        public QueryUpdateRoulette(int uid, RouletteInfo info)
        {
            this.uid = uid;
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `roulette` SET score=@score,idList=@idList,rewardList=@rewardList WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@score", info.Score);
            cmd.Parameters.AddWithValue("@idList", info.IdList.ToString("|"));
            cmd.Parameters.AddWithValue("@rewardList", info.RewardList.ToString("|"));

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

    public class QueryClearRouletteInfo : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `roulette` SET score=0, `idList`='',`rewardList`='' WHERE `uid`>0;");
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
