using CommonUtility;
using MySql.Data.MySqlClient;
using System;

namespace DBUtility
{
    public class QueryVirtualRecharge : AbstractDBQuery
    {
        int pcUid;
        int money;

        public QueryVirtualRecharge(int pcUid, int money)
        {
            this.pcUid = pcUid;
            this.money = money;
        }

        public override bool Execute()
        {
            cmd.CommandText = "VIRTUAL_RECHARGE;";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@costMoney", money);

            try
            {
                cmd.ExecuteNonQuery();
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

    public class QueryRecharge : AbstractDBQuery
    {
        public int pcUid;
        public int money;
        public QueryRecharge(int pcUid, int money)
        {
            //
            this.pcUid = pcUid;
            this.money = money;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "UPDATE `recharge` SET `accumulate_total`= `accumulate_total`+ @money WHERE `pc_uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@money", money);
         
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
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateSeasonCard : AbstractDBQuery
    {
        public int pcUid;
        public int seconds;

        public QueryUpdateSeasonCard(int pcUid, int seconds)
        {
            //
            this.pcUid = pcUid;
            this.seconds = seconds;
        }
        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();
            try
            {
                m_result = 0;
                cmd.Parameters.Clear();
                cmd.CommandText = "UPDATE `recharge` SET `seasonCardTime`=@seconds WHERE `pc_uid`=@pcUid;";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@pcUid", pcUid);
                cmd.Parameters.AddWithValue("@seconds", seconds);


                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                reader.Close();
            }
            return true;
        }
    }

    public class QueryUpdateWeekCard : AbstractDBQuery
    {
        public int pcUid;
        public int seconds;

        public int weekCardEnd { get; set; }
        public int weekCardStart { get; set; }

        public QueryUpdateWeekCard(int pcUid, int weekCardStart, int weekCardEnd)
        {
            this.pcUid = pcUid;
            this.weekCardStart = weekCardStart;
            this.weekCardEnd = weekCardEnd;
        }
       
        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();
            try
            {
                m_result = 0;
                cmd.Parameters.Clear();
                cmd.CommandText = "UPDATE `recharge` SET `weekCardEnd`=@weekCardEnd,`weekCardStart`=@weekCardStart WHERE `pc_uid`=@pcUid;";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@pcUid", pcUid);
                cmd.Parameters.AddWithValue("@weekCardEnd", weekCardEnd);
                cmd.Parameters.AddWithValue("@weekCardStart", weekCardStart);


                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                reader.Close();
            }
            return true;
        }
    }

    public class QueryUpdateMonthCard : AbstractDBQuery
    {
        public int pcUid;
        public int seconds;

        public QueryUpdateMonthCard(int pcUid, int seconds)
        {
            //
            this.pcUid = pcUid;
            this.seconds = seconds;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();
            try
            {
                m_result = 0;
                cmd.Parameters.Clear();
                cmd.CommandText = "UPDATE `recharge` SET `monthCardTime`=@seconds WHERE `pc_uid`=@pcUid;";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@pcUid", pcUid);
                cmd.Parameters.AddWithValue("@seconds", seconds);
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            return true;
        }
    }

    public class QueryUpdateGrowthFund : AbstractDBQuery
    {
        public int pcUid;
        public int growthFund { get; set; }

        public QueryUpdateGrowthFund(int pcUid, int growthFund)
        {
            this.pcUid = pcUid;
            this.growthFund = growthFund;
        }
        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();
            try
            {
                cmd.CommandText = "UPDATE `recharge` SET `growthFund`=@growthFund WHERE `pc_uid`=@pcUid;";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@growthFund", growthFund);
                cmd.Parameters.AddWithValue("@pcUid", pcUid);
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            return true;
        }
    }


    public class QueryRechargeHistory : AbstractDBQuery
    {
        private int pcUid;
        private string orderId;
        private int money;
        private int productId;

        public QueryRechargeHistory(int pcUid, string orderId, int money, int productId)
        {
            this.pcUid = pcUid;
            this.orderId = orderId;
            this.money = money;
            this.productId = productId;
        }

        public override bool Execute()
        {

            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "INSERT INTO recharge_history (`pc_uid`, `order_id`,`product_id`,`money`) VALUES (@pcUid, @orderId,@productId,@money) ON DUPLICATE KEY UPDATE `money` = @money;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@orderId", orderId);
            cmd.Parameters.AddWithValue("@money", money);
            cmd.Parameters.AddWithValue("@productId", productId);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            return true;
        }
    }

    public class QueryUpdateSuperMonthCard : AbstractDBQuery
    {
        public int pcUid;
        public int seconds;

        public QueryUpdateSuperMonthCard(int pcUid, int seconds)
        {
            this.pcUid = pcUid;
            this.seconds = seconds;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();
            try
            {
                m_result = 0;
                cmd.Parameters.Clear();
                cmd.CommandText = "UPDATE `recharge` SET `superMonthCardTime`=@seconds WHERE `pc_uid`=@pcUid;";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@pcUid", pcUid);
                cmd.Parameters.AddWithValue("@seconds", seconds);


                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            return true;
        }
    }

    public class QueryUpdateMonthCardState : AbstractDBQuery
    {
        private int pcUid;
        private int state;
        public QueryUpdateMonthCardState(int pcUid, int state)
        {
            this.pcUid = pcUid;
            this.state = state;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();
           
            cmd.CommandText = "UPDATE `recharge` SET `monthCardState`= @state WHERE `pc_uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@state", state);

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
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateSuperMonthCardState : AbstractDBQuery
    {
        private int pcUid;
        private int state;
        public QueryUpdateSuperMonthCardState(int pcUid, int state)
        {
            this.pcUid = pcUid;
            this.state = state;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "UPDATE `recharge` SET `superMonthCardState`= @state WHERE `pc_uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@state", state);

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
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateRefreshMonthCardState : AbstractDBQuery
    {
        private int pcUid;
        private int monthstate, superMonthState;
        public QueryUpdateRefreshMonthCardState(int pcUid, int monthstate, int superMonthState)
        {
            this.pcUid = pcUid;
            this.monthstate = monthstate;
            this.superMonthState = superMonthState;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "UPDATE `recharge` SET `monthCardState`=@monthCardState, `superMonthCardState`= @superMonthCardState WHERE `pc_uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@monthCardState", monthstate);
            cmd.Parameters.AddWithValue("@superMonthCardState", superMonthState);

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
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateSeasonCardState : AbstractDBQuery
    {
        private int pcUid;
        private int state;
        public QueryUpdateSeasonCardState(int pcUid, int state)
        {
            this.pcUid = pcUid;
            this.state = state;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "UPDATE `recharge` SET `seasonCardState`= @state WHERE `pc_uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@state", state);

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
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateAccumulateRechargeGotRewards : AbstractDBQuery
    {
        private int pcUid;
        private string accumulateRechargeRewards;
        public QueryUpdateAccumulateRechargeGotRewards(int pcUid, string accumulateRechargeRewards)
        {
            this.pcUid = pcUid;
            this.accumulateRechargeRewards = accumulateRechargeRewards;         
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "UPDATE `recharge` SET `accumulateRechargeRewards`=@accumulateRechargeRewards WHERE `pc_uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@accumulateRechargeRewards", accumulateRechargeRewards);         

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
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateNewRechargeGiftRewards : AbstractDBQuery
    {
        private int pcUid;
        private string newGiftRewards;
        public QueryUpdateNewRechargeGiftRewards(int pcUid, string newGiftRewards)
        {
            this.pcUid = pcUid;
            this.newGiftRewards = newGiftRewards;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "UPDATE `recharge` SET `newGiftRewards`=@newGiftRewards WHERE `pc_uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@newGiftRewards", newGiftRewards);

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
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }
}
