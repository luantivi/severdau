using System;
using ServerModels;

namespace DBUtility
{
    public class QueryLoadWishLantern : AbstractDBQuery
    {
        int uid;

        public WishLanternInfo Info { get; private set; }

        public QueryLoadWishLantern(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = @"SELECT boxIndex,resetCount,lanternIndex,rewardBoxIndex FROM wish_lantern WHERE uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Info = new WishLanternInfo
                    {
                        Uid = uid,
                        BoxIndex = reader.GetInt32(0),
                        ResetCount = reader.GetInt32(1),
                        LanternIndex = reader.GetString(2).ToList('|'),
                        RewardBoxIndex = reader.GetString(3).ToList('|')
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

    public class QueryUpdateWishLantern: AbstractDBQuery
    {
        private int uid;
        private WishLanternInfo info;

        public QueryUpdateWishLantern(int uid, WishLanternInfo info)
        {
            this.uid = uid;
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `wish_lantern` SET boxIndex=@boxIndex,resetCount=@resetCount,lanternIndex=@lanternIndex,rewardBoxIndex=@rewardBoxIndex WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@boxIndex", info.BoxIndex);
            cmd.Parameters.AddWithValue("@resetCount", info.ResetCount);
            cmd.Parameters.AddWithValue("@lanternIndex", info.LanternIndex.ToString("|"));
            cmd.Parameters.AddWithValue("@rewardBoxIndex", info.RewardBoxIndex.ToString("|"));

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

    public class QueryClearWishLantern: AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `wish_lantern` SET boxIndex=0,resetCount=0,`lanternIndex`='',`rewardBoxIndex`='';");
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