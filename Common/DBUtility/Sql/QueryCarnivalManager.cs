using CommonUtility;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadCarnivalRecharge : AbstractDBQuery
    {
        public CarnivalRechargeInfo Info = new CarnivalRechargeInfo();
        private int uid;      

        public QueryLoadCarnivalRecharge(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT accumulatePrice, rewards FROM carnival_recharge WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Info.AccumulatePrice = reader.GetFloat(0);                 
                    string rewardsStr = reader.GetString(1);
                    string[] rewardsArr = StringSplit.GetArray("|", rewardsStr);
                    foreach (var item in rewardsArr)
                    {
                        Info.RechargeRewards.Add(int.Parse(item));
                    }                  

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
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateCarnivalAccumulatePrice : AbstractDBQuery
    {
        private int uid;
        private float accumulatePrice;
        public QueryUpdateCarnivalAccumulatePrice(int uid, float accumulatePrice)
        {
            this.uid = uid;
            this.accumulatePrice = accumulatePrice;
        }
        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `carnival_recharge` SET `accumulatePrice`=@accumulatePrice WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@accumulatePrice", accumulatePrice);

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

    public class QueryUpdateCarnivalRechargeRewards : AbstractDBQuery
    {
        private int uid;
        private List<int> rechargeRewards = new List<int>();
        public QueryUpdateCarnivalRechargeRewards(int uid, List<int> rechargeRewards)
        {
            this.uid = uid;
            if (rechargeRewards != null)
            {
                this.rechargeRewards = rechargeRewards;
            }
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "UPDATE `carnival_recharge` SET `rewards`=@rewards WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            string rechargeRewardsStr = string.Join("|", rechargeRewards);
            cmd.Parameters.AddWithValue("@rewards", rechargeRewardsStr);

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

    public class QueryClearCarnivalRechargeInfo : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `carnival_recharge` SET `accumulatePrice`=0, `rewards`='' WHERE `uid`>0;");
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

    public class QueryLoadCarnivalMall : AbstractDBQuery
    {
        public List<CarnivalMallInfo> List = new List<CarnivalMallInfo>();
        private CarnivalMallInfo info;
        private int uid;

        public QueryLoadCarnivalMall(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT id, type, stage, buyState FROM carnival_mall WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    info = new CarnivalMallInfo()
                    {
                        Id = reader.GetInt32(0),
                        Type = reader.GetInt32(1),
                        Stage = reader.GetInt32(2),
                        BuyState = reader.GetInt32(3)                      
                    };
                    List.Add(info);                   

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
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryInsertCarnivalMallInfo : AbstractDBQuery
    {       
        private int uid, type, stage, id, buyState;       

        public QueryInsertCarnivalMallInfo(int uid, int id, int type, int stage, int buyState)
        {
            this.uid = uid;
            this.id = id;
            this.type = type;
            this.stage = stage;
            this.buyState = buyState;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `carnival_mall` (`uid`,`id`,`type`,`stage`,`buyState`) VALUES (@uid,@id,@type,@stage,@buyState);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);          
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@stage", stage);
            cmd.Parameters.AddWithValue("@buyState", buyState);       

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

    public class QueryUpdateCarnivalBuyState : AbstractDBQuery
    {
        private int uid, id, buyState;
        public QueryUpdateCarnivalBuyState(int uid, int id, int buyState)
        {
            this.uid = uid;
            this.id = id;
            this.buyState = buyState;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "UPDATE `carnival_mall` SET `buyState`=@buyState WHERE `uid`=@uid AND id=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);        
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@buyState", buyState);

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

    public class QueryClearCarnivalMallInfo : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `carnival_mall` SET `buyState`=0 WHERE `uid`>0;");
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
}
