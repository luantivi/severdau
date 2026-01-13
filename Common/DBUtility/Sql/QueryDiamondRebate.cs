using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadDiamondRebate : AbstractDBQuery
    {      
        public DiamondRebateInfo Info;
        private int uid;

        public QueryLoadDiamondRebate(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT consumeDiamond, getList FROM diamond_rebate WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Info = new DiamondRebateInfo()
                    {                     
                        ConsumeDiamond = reader.GetInt32(0),
                        GetList = reader.GetString(1).ToList('|')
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
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateDiamondRebateInfo : AbstractDBQuery
    {
        private int uid, consumeDiamond;
        private List<int> getList = new List<int>();
        public QueryUpdateDiamondRebateInfo(int uid, int consumeDiamond, List<int> getList)
        {
            this.uid = uid;
            this.consumeDiamond = consumeDiamond;
            if (getList != null)
            {
                this.getList = getList;
            }
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `diamond_rebate` SET consumeDiamond = @consumeDiamond, getList = @getList WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@consumeDiamond", consumeDiamond);
            cmd.Parameters.AddWithValue("@getList", getList.ToString("|"));
            cmd.Parameters.AddWithValue("@uid", uid);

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

    public class QueryClearDiamondRebate : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `diamond_rebate` SET `consumeDiamond`=0, `getList`='';");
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
