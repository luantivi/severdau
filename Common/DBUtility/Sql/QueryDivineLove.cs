using CommonUtility;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadDivineLoveInfo : AbstractDBQuery
    {
        private int uid;
        private DivineLoveInfo info;
        public List<DivineLoveInfo> InfoList = new List<DivineLoveInfo>();

        public QueryLoadDivineLoveInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `type`, `heartNum`, `indexList`, `rewardList`, `cumulateRewards`, `roundState` FROM `divine_love` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    info = new DivineLoveInfo();
                    info.Type = reader.GetInt32(0);
                    info.HeartNum = reader.GetInt32(1);
                    string indexes = reader.GetString(2);
                    string[] indexList = StringSplit.GetArray("|", indexes);
                    foreach (var item in indexList)
                    {
                        info.GotIndexList.Add(int.Parse(item));
                    }               
                    string rewards = reader.GetString(3);
                    string[] rewardList = StringSplit.GetArray("|", rewards);
                    foreach (var item in rewardList)
                    {
                        info.GotRewardList.Add(int.Parse(item));
                    }
                    string cumulateRewards = reader.GetString(4);
                    string[] cumulateList = StringSplit.GetArray("|", cumulateRewards);
                    foreach (var item in cumulateList)
                    {
                        info.CumulateRewardList.Add(int.Parse(item));
                    }
                    info.RoundState = reader.GetInt32(5);

                    InfoList.Add(info);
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

    public class QueryUpdateDivineLoveGetInfo : AbstractDBQuery
    {
        private int uid;
        private int type;
        private int heartNum;
        private List<int> gotIndexList = new List<int>();
        private List<int> gotRewardList = new List<int>();
       
        public QueryUpdateDivineLoveGetInfo(int uid, int type, int heartNum, List<int> gotIndexList, List<int> gotRewardList)
        {
            this.uid = uid;
            this.type = type;
            this.heartNum = heartNum;
            if (gotIndexList != null)
            {
                this.gotIndexList = gotIndexList;
            }
            if (gotRewardList != null)
            {
                this.gotRewardList = gotRewardList;
            }        
        }

        public override bool Execute()
        {
            string indexList = string.Empty;
            if (gotIndexList.Count > 0)
            {
                indexList = string.Join("|", gotIndexList);
            }
            string rewardList = string.Empty;
            if (gotRewardList.Count > 0)
            {
                rewardList = string.Join("|", gotRewardList);
            }         

            cmd.CommandText = string.Format(@"UPDATE `divine_love` SET `heartNum`=@heartNum, `indexList`=@indexList, `rewardList`=@rewardList WHERE `uid`=@uid AND `type`=@type;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@heartNum", heartNum);
            cmd.Parameters.AddWithValue("@indexList", indexList);
            cmd.Parameters.AddWithValue("@rewardList", rewardList);        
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

    public class QueryUpdateDivineLoveCumulateRewards : AbstractDBQuery
    {
        private int uid;
        private int type;
        private List<int> cumulateRewards = new List<int>();

        public QueryUpdateDivineLoveCumulateRewards(int uid, int type, List<int> cumulateRewards)
        {
            this.uid = uid;
            this.type = type;
            if (cumulateRewards != null)
            {
                this.cumulateRewards = cumulateRewards;
            }
        }

        public override bool Execute()
        {          
            string rewardList = string.Empty;
            if (cumulateRewards.Count > 0)
            {
                rewardList = string.Join("|", cumulateRewards);
            }

            cmd.CommandText = string.Format(@"UPDATE `divine_love` SET `cumulateRewards`=@cumulateRewards WHERE `uid`=@uid AND `type`=@type;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@cumulateRewards", rewardList);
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

    public class QueryUpdateDivineLoveRoundInfo : AbstractDBQuery
    {
        private int uid;
        private int type;
        private List<int> gotIndexList = new List<int>();
        private List<int> gotRewardList = new List<int>();     
        private int roundState;

        public QueryUpdateDivineLoveRoundInfo(int uid, int type, List<int> gotIndexList, List<int> gotRewardList, int roundState)
        {
            this.uid = uid;
            this.type = type;
            if (gotIndexList != null)
            {
                this.gotIndexList = gotIndexList;
            }
            if (gotRewardList != null)
            {
                this.gotRewardList = gotRewardList;
            }          
            this.roundState = roundState;
        }

        public override bool Execute()
        {
            string indexList = string.Empty;
            if (gotIndexList.Count > 0)
            {
                indexList = string.Join("|", gotIndexList);
            }
            string rewardList = string.Empty;
            if (gotRewardList.Count > 0)
            {
                rewardList = string.Join("|", gotRewardList);
            }         

            cmd.CommandText = string.Format(@"UPDATE `divine_love` SET `indexList`=@indexList, `rewardList`=@rewardList, `roundState`=@roundState WHERE `uid`=@uid AND `type`=@type;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@indexList", indexList);
            cmd.Parameters.AddWithValue("@rewardList", rewardList);
            cmd.Parameters.AddWithValue("@roundState", roundState);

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

    public class QueryClearDivineLove : AbstractDBQuery
    {      
        public override bool Execute()
        {           
            cmd.CommandText = string.Format(@"UPDATE `divine_love` SET `heartNum`=0, `indexList`='', `rewardList`='', `cumulateRewards`='', `roundState`=0;");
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

    public class QueryInsertDivineLove : AbstractDBQuery
    {
        private int uid, type, roundState;

        public QueryInsertDivineLove(int uid, int type, int roundState)
        {
            this.uid = uid;         
            this.type = type;
            this.roundState = roundState;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `divine_love` (`uid`,`type`,`roundState`) VALUES (@uid,@type,@roundState);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@roundState", roundState);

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

    public class QueryUpdateDivineLoveRoundState : AbstractDBQuery
    {
        private int uid;
        private int type;
        private int roundState;

        public QueryUpdateDivineLoveRoundState(int uid, int type, int roundState)
        {
            this.uid = uid;
            this.type = type;
            this.roundState = roundState;
        }

        public override bool Execute()
        {           
            cmd.CommandText = string.Format(@"UPDATE `divine_love` SET `roundState`=@roundState WHERE `uid`=@uid AND `type`=@type;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@roundState", roundState);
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
