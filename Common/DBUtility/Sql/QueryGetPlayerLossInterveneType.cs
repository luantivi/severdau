using System;

namespace DBUtility
{
    public class QueryGetPlayerLossInterveneType : AbstractDBQuery
    {
        private int uid;
        public int Type { get; private set; }

        public QueryGetPlayerLossInterveneType(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = -1;
            cmd.CommandText = "SELECT type FROM `user_growth_churn_pred_user` WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    if (reader.Read())
                    {
                        Type = reader.GetInt32(0);
                    }
                }
            }
            catch (Exception e)
            {
                m_result = -2;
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

    public class QueryGetSdkRecommendGift : AbstractDBQuery
    {
        private int uid, action;
        public int GiftId { get; private set; }

        public QueryGetSdkRecommendGift(int uid, int action)
        {
            this.uid = uid;
            this.action = action;
        }

        public override bool Execute()
        {
            m_result = -1;
            cmd.CommandText = "SELECT giftid FROM `recommend_gift` WHERE `role_id`=@uid AND `action`=@action order by `timestemp` DESC;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@action", action);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    if (reader.Read())
                    {
                        GiftId = reader.GetInt32(0);
                    }
                }
            }
            catch (Exception e)
            {
                m_result = -2;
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
}