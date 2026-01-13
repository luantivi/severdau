using CommonUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadDelegation : AbstractDBQuery
    {
        private int pcUid;
        public DelegationInfo Model;

        public QueryLoadDelegation(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT delegationId, nameId, state, heroId, endTime FROM delegation WHERE pcUid = @pcUid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new DelegationInfo();
                    string delegationIds = reader.GetString(0);
                    string nameIds = reader.GetString(1);
                    string states = reader.GetString(2);
                    string heroIds = reader.GetString(3);
                    string endTimes = reader.GetString(4);
                    List<DBDelegationItem> itemList = GetDelegationInfo(delegationIds, nameIds, states, heroIds, endTimes);
                    foreach (var item in itemList)//
                    {
                        Model.AddItem(item);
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

        private List<DBDelegationItem> GetDelegationInfo(string delegationIdsStr, string nameIdsStr, string statesStr, string heroIdsStr, string endTimesStr)
        {
            List<int> delegationIds = StringSplit.GetInts(delegationIdsStr);
            List<int> nameIds = StringSplit.GetInts(nameIdsStr);
            List<int> states = StringSplit.GetInts(statesStr);

            List<string> heroIdStrList = new List<string>();
            if (heroIdsStr.Contains("|"))
            {
                string[] heroIds = heroIdsStr.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string heroIdStr in heroIds)
                {
                    heroIdStrList.Add(heroIdStr);
                }
            }
            else
            {
                heroIdStrList.Add(heroIdsStr);
            }
            
            string[] endTimes = endTimesStr.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);

            List<DBDelegationItem> itemList = new List<DBDelegationItem>();
            for (int i = 0; i < delegationIds.Count; i++)
            {
                DBDelegationItem item = new DBDelegationItem();
                item.DelegationId = delegationIds[i];
                item.NameId = nameIds[i];
                item.State = states[i];
                item.HeroIds = new List<int>();
                if (heroIdStrList.Count != 0)
                {
                    string[] heroIdList = heroIdStrList[i].Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string heroId in heroIdList)
                    {
                        item.HeroIds.Add(int.Parse(heroId));
                    }
                }
                if (endTimes.Length == 0)
                {
                    item.EndTime = DateTime.MinValue;
                }
                else
                {
                    item.EndTime = DateTime.Parse(endTimes[i]);
                }
                itemList.Add(item);
            }
            return itemList;
        }
    }

    public class QueryUpdateDelegations : AbstractDBQuery
    {
        private int pcUid;
        private string idStr;
        private string nameStr;
        private string stateStr;
        private string herosStr;
        private string endTimeStr;

        public QueryUpdateDelegations(int pcUid, string idStr, string nameStr, string stateStr, string herosStr, string endTimeStr)
        {
            this.pcUid = pcUid;
            this.idStr = idStr;
            this.nameStr = nameStr;
            this.stateStr = stateStr;
            this.herosStr = herosStr;
            this.endTimeStr = endTimeStr;
        }

        public override bool Execute()
        {
            string sql = @"UPDATE `delegation` SET delegationId=@delegationId, nameId=@nameId, state=@state, heroId=@heroId, endTime=@endTime WHERE pcUid=@pcUid;";                      
            cmd.CommandText = sql;
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@delegationId", idStr);
            cmd.Parameters.AddWithValue("@nameId", nameStr);
            cmd.Parameters.AddWithValue("@state", stateStr);
            cmd.Parameters.AddWithValue("@heroId", herosStr);
            cmd.Parameters.AddWithValue("@endTime", endTimeStr);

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

    public class QueryInsertDelegations : AbstractDBQuery
    {
        private int pcUid;   

        public QueryInsertDelegations(int pcUid)
        {
            this.pcUid = pcUid;         
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO delegation (pcUid) VALUES (@pcUid);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);      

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
