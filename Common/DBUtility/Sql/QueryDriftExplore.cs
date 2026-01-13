using System;
using System.Collections.Generic;
using ServerModels;

namespace DBUtility
{

    #region 漂流探宝
    public class QueryLoadDriftExploreInfo : AbstractDBQuery
    {
        private int uid;
        public DriftExploreInfo Info;

        public QueryLoadDriftExploreInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT curNum, rewarded, refreshTime, period FROM `drift_explore` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                reader.Read();
                Info = new DriftExploreInfo()
                {
                    CurNum = reader.GetInt32(0),
                    Rewarded = reader.GetBoolean(1),
                    RefreshTime = reader.GetDateTime(2),
                    Period = reader.GetInt32(3)
                };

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
                reader?.Close();
            }
            return true;
        }
    }

    public class QueryLoadDriftExploreTaskInfo : AbstractDBQuery
    {
        private int uid;

        public List<DriftExploreTaskInfo> List = new List<DriftExploreTaskInfo>();
        private DriftExploreTaskInfo Info;

        public QueryLoadDriftExploreTaskInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT taskId, taskType, curNum, rewarded FROM drift_explore_task WHERE uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Info = new DriftExploreTaskInfo();
                    Info.Id = reader.GetInt32(0);
                    Info.TaskType = reader.GetInt32(1);
                    Info.CurNum = Math.Round(reader.GetDouble(2),2);
                    Info.Rewarded = reader.GetBoolean(3);
                    List.Add(Info);
                    //m_result = 1;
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

    public class QueryUpdateDriftExploreTasks : AbstractDBQuery
    {
        private List<DriftExploreTaskInfo> List = new List<DriftExploreTaskInfo>();
        private int uid;

        public QueryUpdateDriftExploreTasks(int pcUid, List<DriftExploreTaskInfo> tasks)
        {
            uid = pcUid;
            List = tasks;
        }

        public override bool Execute()
        {
            string text = "";
            foreach (var item in List)
            {
                int rewarded = item.Rewarded ? 1 : 0;
                text += $"UPDATE `drift_explore_task` SET `taskType`={item.TaskType},`curNum`={item.CurNum},`rewarded`={rewarded} WHERE uid={uid} and taskId={item.Id};";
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

    public class QueryUpdateDriftExploreInfo : AbstractDBQuery
    {
        int uid;
        private DriftExploreInfo driftExploreInfo;

        public QueryUpdateDriftExploreInfo(int uid, DriftExploreInfo driftExploreInfo)
        {
            this.uid = uid;
            this.driftExploreInfo = driftExploreInfo;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `drift_explore` SET curNum=@curNum, rewarded=@rewarded, refreshTime=@refreshTime, period=@period WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@curNum", driftExploreInfo.CurNum);
            cmd.Parameters.AddWithValue("@rewarded", driftExploreInfo.Rewarded);
            cmd.Parameters.AddWithValue("@refreshTime", driftExploreInfo.RefreshTime);
            cmd.Parameters.AddWithValue("@period", driftExploreInfo.Period);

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

    public class QueryInsertDriftExploreTasks : AbstractDBQuery
    {
        private List<DriftExploreTaskInfo> list = new List<DriftExploreTaskInfo>();
        private int uid;

        public QueryInsertDriftExploreTasks(int pc_uid, List<DriftExploreTaskInfo> tasks)
        {
            uid = pc_uid;
            list = tasks;
        }

        public override bool Execute()
        {
            string text = "";
            text = @"INSERT INTO `drift_explore_task` (uid, taskId, taskType) VALUES ";

            for (int i = 0; i < list.Count; ++i)
            {
                if (i != list.Count - 1)
                {
                    text += string.Format("({0},{1},{2}),",
                            uid, list[i].Id, list[i].TaskType);
                }
                else
                {
                    // 最后一条记录以分号结尾
                    text += string.Format("({0},{1},{2});",
                            uid, list[i].Id, list[i].TaskType);
                }
            }

            //foreach (var item in list)
            //{
            //    text += $"INSERT INTO `drift_explore_task` (uid, taskId, taskType) VALUES ({uid},{item.Id},{item.TaskType});";
            //}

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

    public class QueryDeleteDriftExploreTasks : AbstractDBQuery
    {
        private int uid;
        private List<int> removeList = new List<int>();

        public QueryDeleteDriftExploreTasks(int uid, List<int> removeList)
        {
            this.uid = uid;
            if (removeList != null)
            {
                this.removeList = removeList;
            }
        }

        public override bool Execute()
        {
            if (removeList.Count == 0)
            {
                return false;
            }
            string sqlString = @"DELETE FROM `drift_explore_task` WHERE uid=@uid AND taskId IN (";

            for (int i = 0; i < removeList.Count; i++)
            {
                if (i == removeList.Count - 1)
                {
                    sqlString += removeList[i] + ");";
                }
                else
                {
                    sqlString += removeList[i] + ",";
                }
            }

            cmd.CommandText = sqlString;
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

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
    #endregion


}
