using CommonUtility;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryLoadActivity : AbstractDBQuery
    {
        private int uid;
        //private string tableName;
        public List<ActivityItem> List = new List<ActivityItem>();
        private ActivityItem Model;

        public QueryLoadActivity(int pc_uid)
        {
            this.uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT activity_id, cur_num, state, param FROM `activity_current` WHERE pc_uid = @pc_uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pc_uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new ActivityItem();
                    Model.Id = reader.GetInt32(0);
                    Model.CurNum = reader.GetInt32(1);
                    Model.State = reader.GetInt32(2);
                    Model.Param = reader.GetInt32(3);
                    List.Add(Model);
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

    public class QueryLoadSpecialActivity : AbstractDBQuery
    {
        private int uid;
        //private string tableName;
        public List<SpecialActivityItem> List = new List<SpecialActivityItem>();
        private SpecialActivityItem Model;

        public QueryLoadSpecialActivity(int pc_uid)
        {
            this.uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT activity_id, cur_num, state FROM `activity_special_current` WHERE pc_uid = @pc_uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pc_uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new SpecialActivityItem();
                    Model.Id = reader.GetInt32(0);
                    Model.CurNum = reader.GetFloat(1);
                    Model.State = reader.GetInt32(2);
                    List.Add(Model);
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

    public class QueryLoadRunAwayActivity : AbstractDBQuery
    {
        private int uid;
        //private string tableName;
        public List<RunawayActivityItem> List = new List<RunawayActivityItem>();
        private RunawayActivityItem Model;
        public int RunawayType;
        public int RunawayTime;
        public string DataBox;

        public QueryLoadRunAwayActivity(int pc_uid)
        {
            this.uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT activity_id, cur_num, state FROM `activity_runaway_current` WHERE pc_uid = @pc_uid ;" +
                                "SELECT runaway,runawayTime,dataBox FROM `activity` WHERE uid = @pc_uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pc_uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new RunawayActivityItem();
                    Model.Id = reader.GetInt32(0);
                    Model.CurNum = reader.GetInt32(1);
                    Model.State = reader.GetInt32(2);
                    List.Add(Model);
                    m_result = 1;
                }

                if (reader.NextResult())
                {
                    if (reader.Read())
                    {
                        RunawayType = reader.GetInt32(0);
                        RunawayTime = reader.GetInt32(1);
                        DataBox = reader.GetString(2);
                    }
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

    public class QueryDeleteActivityInfo : AbstractDBQuery
    {
        int pcUid;

        List<int> activityIds;
        public QueryDeleteActivityInfo(int pc_uid, List<int> activityIds)
        {
            pcUid = pc_uid;
            this.activityIds = activityIds;
        }

        public override bool Execute()
        {
            string ids = "";
            for (int i = 0; i < activityIds.Count; i++)
            {
                if (i == 0)
                {
                    ids = string.Format("({0}", activityIds[i]);
                }
                else
                {
                    ids = string.Format("{0},{1}", ids, activityIds[i]);
                }
            }
            ids += ")";

            cmd.CommandText = @"DELETE FROM `activity_current` WHERE pc_uid=@pcUid AND activity_id in " + ids + ";";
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
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryDeleteSpecialActivityInfo : AbstractDBQuery
    {
        int pcUid;

        List<int> activityIds;
        public QueryDeleteSpecialActivityInfo(int pc_uid, List<int> activityIds)
        {
            pcUid = pc_uid;
            this.activityIds = activityIds;
        }

        public override bool Execute()
        {
            string ids = string.Join(",", activityIds);
            cmd.CommandText = @"DELETE FROM `activity_special_current` WHERE pc_uid=@pcUid AND activity_id in (" + ids + ");";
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
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryDeleteRunAwayActivityInfo : AbstractDBQuery
    {
        int pcUid;

        List<int> activityIds;
        public QueryDeleteRunAwayActivityInfo(int pc_uid, List<int> activityIds)
        {
            pcUid = pc_uid;
            this.activityIds = activityIds;
        }

        public override bool Execute()
        {
            string ids = string.Join(",", activityIds);
            cmd.CommandText = @"DELETE FROM `activity_runaway_current` WHERE pc_uid=@pcUid AND activity_id in (" + ids + ");";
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
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateRunawayActivity : AbstractDBQuery
    {
        int uid;
        int runaway;
        int runawayTime;
        private string dataBox;

        public QueryUpdateRunawayActivity(int uid, int runaway, int runawayTime, string dataBox)
        {
            this.uid = uid;
            this.runaway = runaway;
            this.runawayTime = runawayTime;
            this.dataBox = dataBox;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `activity` SET runaway=@runaway,runawayTime=@runawayTime, dataBox=@dataBox WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@runaway", runaway);
            cmd.Parameters.AddWithValue("@runawayTime", runawayTime);
            cmd.Parameters.AddWithValue("@dataBox", dataBox);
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

    public class QueryInsertActivityInfo : AbstractDBQuery
    {
        int pcUid;

        int activityId;
        int curNum;
        int state;
        int param;

        public QueryInsertActivityInfo(int pc_uid, int activityId, int curNum, int state, int param)
        {
            pcUid = pc_uid;
            this.activityId = activityId;
            this.curNum = curNum;
            this.state = state;
            this.param = param;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `activity_current` (pc_uid,activity_id, cur_num, state, param) VALUES (@pcUid,@activityId,@curNum,@state,@param);";
            //cmd.CommandText = @"INSERT INTO `activity_current` (pc_uid,activity_id, cur_num, state, param) VALUES (@pcUid,@activityId,@curNum,@state,@param) ON DUPLICATE KEY UPDATE cur_num=@curNum,state=@state;";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@activityId", activityId);
            cmd.Parameters.AddWithValue("@curNum", curNum);
            cmd.Parameters.AddWithValue("@state", state);
            cmd.Parameters.AddWithValue("@param", param);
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

    public class QueryInsertSpecialActivityInfo : AbstractDBQuery
    {
        int pcUid;
        List<SpecialActivityItem> list;

        public QueryInsertSpecialActivityInfo(int pcUid, List<SpecialActivityItem> list)
        {
            this.pcUid = pcUid;
            this.list = list;
        }

        public override bool Execute()
        {
            List<string> strlist = new List<string>();
            foreach (var item in list)
            {
                strlist.Add($"({pcUid},{item.Id},{item.CurNum},{item.State})");
            }
            string values = string.Join(",", strlist);

            cmd.CommandText = $"replace INTO `activity_special_current` (pc_uid,activity_id,cur_num,state) VALUES {values};";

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

    public class QueryInsertRunawayActivityInfo : AbstractDBQuery
    {
        int pcUid;
        List<RunawayActivityItem> list;

        public QueryInsertRunawayActivityInfo(int pcUid, List<RunawayActivityItem> list)
        {
            this.pcUid = pcUid;
            this.list = list;
        }

        public override bool Execute()
        {
            List<string> strlist = new List<string>();
            foreach (var item in list)
            {
                strlist.Add($"({pcUid},{item.Id},{item.CurNum},{item.State})");
            }
            string values = string.Join(",", strlist);

            cmd.CommandText = $"replace INTO `activity_runaway_current` (pc_uid,activity_id,cur_num,state) VALUES {values};";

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
    public class QueryUpdateActivityInfo : AbstractDBQuery
    {
        int pcUid;

        int activityId;
        int curNum;
        int state;
        int param;
        public QueryUpdateActivityInfo(int pc_uid, int activityId, int curNum, int state, int param)
        {
            pcUid = pc_uid;
            this.activityId = activityId;
            this.curNum = curNum;
            this.state = state;
            this.param = param;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `activity_current` SET cur_num=@curNum,state=@state,param=@param WHERE pc_uid=@pcUid AND activity_id=@activityId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@activityId", activityId);
            cmd.Parameters.AddWithValue("@curNum", curNum);
            cmd.Parameters.AddWithValue("@state", state);
            cmd.Parameters.AddWithValue("@param", param);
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

    public class QueryGetMyCardItems : AbstractDBQuery
    {
        public Dictionary<string, string> Items = new Dictionary<string, string>();
        public int TotalCount { get; set; }
        public int UseCount { get; set; }

        int pcUid;
        int num;
        int activityId;
        int time;
        public QueryGetMyCardItems(int pcUid, int activityId, int num, int time)
        {
            this.pcUid = pcUid;
            this.activityId = activityId;
            this.num = num;
            this.time = time;
        }
        public override bool Execute()
        {

            cmd.CommandText = @"update `mycard_activity`  SET  `used`=@pcUid,`id`=@activityId,`time`=@time   WHERE  account in
                                (
	                                SELECT `mycard_activity`.account FROM
	                                (
		                                SELECT `mycard_activity`.account FROM `mycard_activity` WHERE `used`=0 AND 
                                        (
                                            SELECT COUNT(account) FROM `mycard_activity` WHERE `used`=0 LIMIT @num
                                        ) >= @num LIMIT @num
	                                )`mycard_activity`
                                );
                                SELECT account,pwd FROM `mycard_activity` WHERE `used`=@pcUid and `id`=@activityId and `time`=@time ;
                                SELECT (SELECT COUNT(account) FROM `mycard_activity`),(SELECT COUNT(account) FROM `mycard_activity` WHERE `used`>0);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@activityId", activityId);
            cmd.Parameters.AddWithValue("@num", num);
            cmd.Parameters.AddWithValue("@time", time);
            try
            {
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string account = reader.GetString(0);
                    string pwd = reader.GetString(1);
                    Items.Add(account, pwd);
                }

                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        TotalCount = reader.GetInt32(0);
                        UseCount = reader.GetInt32(1);
                    }
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            //finally
            //{
            //    if (reader != null)
            //    {
            //        reader.Close();
            //    }
            //}
            return true;
        }
    }

    public class QueryGetMyCardCount : AbstractDBQuery
    {
        public int TotalCount { get; set; }
        public int UseCount { get; set; }

        public override bool Execute()
        {

            cmd.CommandText = @"SELECT (SELECT COUNT(account) FROM `mycard_activity`),(SELECT COUNT(account) FROM `mycard_activity` WHERE `used`>0);";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    TotalCount = reader.GetInt32(0);
                    UseCount = reader.GetInt32(1);
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            //finally
            //{
            //    if (reader != null)
            //    {
            //        reader.Close();
            //    }
            //}
            return true;
        }
    }


    #region 网页支付返利
    public class QueryLoadWebPayRechargeRebate : AbstractDBQuery
    {
        private int uid;
        public List<WebPayRebateItem> List = new List<WebPayRebateItem>();
        private WebPayRebateItem Model;
        public Dictionary<int, float> MoneyDic = new Dictionary<int, float>();
        public Dictionary<int, int> LoginMarkDic = new Dictionary<int, int>();

        public QueryLoadWebPayRechargeRebate(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT id, isGet, conditionCurNum, payMode, money, loginMark FROM `webpay_recharge_rebate` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new WebPayRebateItem();
                    Model.Id = reader.GetInt32(0);                 
                    Model.isGet = reader.GetBoolean(1);
                    string[] conditionCurNum = StringSplit.GetArray("|", reader.GetString(2));
                    string[] temp;
                    foreach (string curNum in conditionCurNum)
                    {
                        temp = StringSplit.GetArray(":", curNum);
                        Model.ConditionCurNum.Add(temp[0], temp[1].ToFloat());
                    }
                    Model.PayMode = reader.GetInt32(3);
                    if (Model.PayMode == 0)//第一期数据没存需要校正
                    {
                        Model.PayMode = 1;
                    }
                    float money = reader.GetFloat(4);
                    if (!MoneyDic.ContainsKey(Model.PayMode))
                    {
                        MoneyDic.Add(Model.PayMode, money);
                    }
                    int loginMark = reader.GetInt32(5);
                    if (!LoginMarkDic.ContainsKey(Model.PayMode))
                    {
                        LoginMarkDic.Add(Model.PayMode, loginMark);
                    }
                  
                    List.Add(Model);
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

    public class QueryDeleteWebPayRechargeRebateInfo : AbstractDBQuery
    {
        int pcUid;

        List<int> idList;
        public QueryDeleteWebPayRechargeRebateInfo(int pcUid, List<int> idList)
        {
            this.pcUid = pcUid;
            this.idList = idList;
        }

        public override bool Execute()
        {
            string ids = string.Join(",", idList);
            cmd.CommandText = @"DELETE FROM `webpay_recharge_rebate` WHERE uid=@pcUid AND id in (" + ids + ");";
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
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }

    public class QueryUpdateWebPayRechargeRebateInfo : AbstractDBQuery
    {
        int pcUid;
        int id;
        bool isGet;
       
        public QueryUpdateWebPayRechargeRebateInfo(int pc_uid, int id, bool isGet)
        {
            pcUid = pc_uid;
            this.id = id;
            this.isGet = isGet;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `webpay_recharge_rebate` SET isGet=@isGet WHERE uid=@pcUid AND id=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@isGet", isGet);        
            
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

    public class QueryBatchUpdateWebPayRechargeRebateInfo : AbstractDBQuery
    {
        int pcUid;
        float money;
        int loginMark;
        Dictionary<int, WebPayRebateItem> itemList;

        public QueryBatchUpdateWebPayRechargeRebateInfo(int pc_uid, Dictionary<int, WebPayRebateItem> itemList, float money, int loginMark)
        {
            pcUid = pc_uid;
            this.money = money;
            this.itemList = itemList;
            this.loginMark = loginMark;
        }

        public override bool Execute()
        {
            string text = "";
            foreach (var item in itemList)
            {
                int isGet = item.Value.isGet ? 1 : 0;
                text += $"UPDATE `webpay_recharge_rebate` SET `isGet`={isGet},`conditionCurNum`={"'"+item.Value.ConditionCurNum.ToString("|", ":")+"'"},`payMode`={item.Value.PayMode},`money`={money},`loginMark`={loginMark} WHERE uid={pcUid} and id={item.Value.Id};";
            }
            cmd.CommandText = text;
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

    public class QueryBatchInsertWebPayRebateInfo : AbstractDBQuery
    {
        private List<WebPayRebateItem> list = new List<WebPayRebateItem>();
        private int uid;

        public QueryBatchInsertWebPayRebateInfo(int pc_uid, List<WebPayRebateItem> list)
        {
            uid = pc_uid;
            this.list = list;
        }

        public override bool Execute()
        {
            string text = "";
            text = @"INSERT INTO `webpay_recharge_rebate` (uid, id, payMode) VALUES ";

            for (int i = 0; i < list.Count; ++i)
            {
                if (i != list.Count - 1)
                {
                    text += string.Format("({0},{1},{2}),",
                            uid, list[i].Id, list[i].PayMode);
                }
                else
                {
                    // 最后一条记录以分号结尾
                    text += string.Format("({0},{1},{2});",
                            uid, list[i].Id, list[i].PayMode);
                }
            }

            cmd.CommandText = text;
            cmd.CommandType = System.Data.CommandType.Text;
            try
            {
                if (list != null && list.Count > 0)
                {
                    m_result = cmd.ExecuteNonQuery();
                }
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
    #endregion
}
