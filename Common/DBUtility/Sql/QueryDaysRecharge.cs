using ServerModels;
using System;

namespace DBUtility
{
    public class QueryLoadDaysRecharge : AbstractDBQuery
    {
        private readonly int uid;
        public DaysRechargeInfo Info;
        public QueryLoadDaysRecharge(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT rechargeId FROM `days_recharge` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Info = new DaysRechargeInfo()
                    {
                        Uid = uid,
                        RechargeId = reader.GetString(0).ToList('|'),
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

    public class QueryClearDaysRecharge : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `days_recharge` SET `rechargeId`='' WHERE `uid`>0;");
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

    public class QueryUpdateDaysRecharge : AbstractDBQuery
    {
        private int uid;
        private DaysRechargeInfo info;

        public QueryUpdateDaysRecharge(int uid, DaysRechargeInfo info)
        {
            this.uid = uid;
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `days_recharge` SET rechargeId=@rechargeId WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@rechargeId", info.RechargeId.ToString("|"));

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
