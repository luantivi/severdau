using System;
using System.Collections.Generic;
using ServerModels.School;
using ServerModels;
using CommonUtility;

namespace DBUtility
{
    public class QueryLoadSchoolStudentCount : AbstractDBQuery
    {
        public SortedDictionary<int,int> StudentCount = new SortedDictionary<int, int>();

        public override bool Execute()
        {
            cmd.Parameters.Clear();
            m_result = -1;

            cmd.CommandText = "SELECT schoolId, count(*) AS num FROM school WHERE schoolId > 0 GROUP BY	schoolId;";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    StudentCount[reader.GetInt32(0)] = reader.GetInt32(1);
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
                //conn.Close();
            }
            return true;
        }
    }


    public class QueryInsertSchoolInfo : AbstractDBQuery
    {
        readonly int uid;

        public QueryInsertSchoolInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO `school` (uid) VALUES (@uid);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = 0;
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
    
    public class QueryLoadSchoolInfo : AbstractDBQuery
    {
        readonly int uid;
        public SchoolInfo SchoolInfo;

        public QueryLoadSchoolInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();
            m_result = -1;

            cmd.CommandText = "SELECT `schoolId`,`poolLevel`,`poolItemId`,`buffStartTime`,`randomSchoolReward` FROM `school` WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    SchoolInfo = new SchoolInfo()
                    {
                        Uid = uid,
                        SchoolId = reader.GetInt32(0),
                        PoolLevel = reader.GetInt32(1),
                        PoolItemId = reader.GetInt32(2),
                        BuffStartTime = reader.GetDateTime(3),
                        RandomSchoolReward = reader.GetBoolean(4)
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
                //conn.Close();
            }
            return true;
        }

    }

    public class QueryUpdateSchoolInfo : AbstractDBQuery
    {
        readonly SchoolInfo info;
        public QueryUpdateSchoolInfo(SchoolInfo info)
        {
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `school` SET schoolId=@schoolId,poolLevel=@poolLevel,poolItemId=@poolItemId,buffStartTime=@buffStartTime Where uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", info.Uid);
            cmd.Parameters.AddWithValue("@schoolId", info.SchoolId);
            cmd.Parameters.AddWithValue("@poolLevel", info.PoolLevel);
            cmd.Parameters.AddWithValue("@poolItemId", info.PoolItemId);
            cmd.Parameters.AddWithValue("@buffStartTime", info.BuffStartTime);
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

    public class QueryUpdateSchoolGotRewardInfo : AbstractDBQuery
    {
        private int uid;
        public QueryUpdateSchoolGotRewardInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `school` SET randomSchoolReward=1 Where uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            try
            {
                cmd.Parameters.AddWithValue("@uid", uid);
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

    #region 学院任务
    public class QueryLoadSchoolTaskFinishInfo : AbstractDBQuery
    {
        private int uid;
        public TaskFinishInfo FinishInfo;

        public QueryLoadSchoolTaskFinishInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT period, dailyFinishNum, weeklyFinishNum, dailyReward, weeklyReward FROM `school_task_finish` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                reader.Read();
                FinishInfo = new TaskFinishInfo()
                {
                    Period = reader.GetInt32(0),
                    DailyNum = reader.GetInt32(1),
                    WeeklyNum = reader.GetInt32(2),
                    DailyRewarded = reader.GetString(3).ToList('|'),
                    WeeklyRewarded = reader.GetString(4).ToList('|')
                };
                if (FinishInfo.Period == 0)
                {
                    FinishInfo.Period = 1;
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
                reader?.Close();
            }
            return true;
        }
    }

    public class QueryLoadSchoolTasksInfo : AbstractDBQuery
    {
        private int uid;

        public List<CommonTaskInfo> List = new List<CommonTaskInfo>();
        private CommonTaskInfo Info;

        public QueryLoadSchoolTasksInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT taskId, taskType, curNum, rewarded FROM school_task WHERE uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Info = new CommonTaskInfo();
                    Info.Id = reader.GetInt32(0);
                    Info.TaskType = reader.GetInt32(1);
                    Info.CurNum = reader.GetInt32(2);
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

    public class QueryInsertSchoolTaskInfo : AbstractDBQuery
    {
        int pcUid;
        CommonTaskInfo task;

        public QueryInsertSchoolTaskInfo(int pcUid, CommonTaskInfo task)
        {
            this.pcUid = pcUid;
            this.task = task;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO school_task (uid,taskId, taskType, paramNum, curNum) VALUES (@uid,@taskId,@taskType,@paramNum,@curNum);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", pcUid);
            cmd.Parameters.AddWithValue("@taskId", task.Id);
            cmd.Parameters.AddWithValue("@taskType", task.TaskType);
            cmd.Parameters.AddWithValue("@paramNum", task.ParamNum);
            cmd.Parameters.AddWithValue("@curNum", task.CurNum);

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

    public class QueryUpdateSchoolTasks : AbstractDBQuery
    {
        private List<CommonTaskInfo> List = new List<CommonTaskInfo>();
        private int uid;

        public QueryUpdateSchoolTasks(int pcUid, List<CommonTaskInfo> tasks)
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
                text += $"UPDATE `school_task` SET `taskType`={item.TaskType},`curNum`={item.CurNum},`rewarded`={rewarded} WHERE uid={uid} and taskId={item.Id};";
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

    public class QueryUpdateSchoolTaskFinishInfo : AbstractDBQuery
    {
        int uid;
        private TaskFinishInfo finishInfo;

        public QueryUpdateSchoolTaskFinishInfo(int uid, TaskFinishInfo finishInfo)
        {
            this.uid = uid;
            this.finishInfo = finishInfo;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `school_task_finish` SET period=@period, dailyFinishNum=@dailyFinishNum, weeklyFinishNum=@weeklyFinishNum, dailyReward=@dailyReward, weeklyReward=@weeklyReward WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", finishInfo.Period);
            cmd.Parameters.AddWithValue("@dailyFinishNum", finishInfo.DailyNum);
            cmd.Parameters.AddWithValue("@weeklyFinishNum", finishInfo.WeeklyNum);
            cmd.Parameters.AddWithValue("@dailyReward", finishInfo.DailyRewarded.ToString("|"));
            cmd.Parameters.AddWithValue("@weeklyReward", finishInfo.WeeklyRewarded.ToString("|"));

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

    public class QueryInsertSchoolTasks : AbstractDBQuery
    {
        private List<CommonTaskInfo> list = new List<CommonTaskInfo>();
        private int uid;

        public QueryInsertSchoolTasks(int pc_uid, List<CommonTaskInfo> tasks)
        {
            uid = pc_uid;
            list = tasks;
        }

        public override bool Execute()
        {
            string text = "";
            text = @"INSERT INTO `school_task` (uid, taskId, taskType) VALUES ";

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
            //    text += $"INSERT INTO `school_task` (uid, taskId, taskType) VALUES ({uid},{item.Id},{item.TaskType});";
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

    public class QueryDeleteSchoolTasks : AbstractDBQuery
    {
        private int uid;
        private List<int> removeList = new List<int>();

        public QueryDeleteSchoolTasks(int uid, List<int> removeList)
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
            string sqlString = @"DELETE FROM `school_task` WHERE uid=@uid AND taskId IN (";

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

    #region 学院答题
    public class QueryLoadAnswerQuestionInfo : AbstractDBQuery
    {
        private int uid;

        public Dictionary<int, AnswerQuestionInfo> List = new Dictionary<int, AnswerQuestionInfo>();
        private AnswerQuestionInfo Info;

        public QueryLoadAnswerQuestionInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT type, questions, accumulateRewards, startTime, rewarded FROM answer_question WHERE uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Info = new AnswerQuestionInfo();
                    Info.Type = reader.GetInt32(0);
                    Info.Questions = reader.GetString(1).ToList('|');
                    string[] rewardsStr = StringSplit.GetArray("|", reader.GetString(2));
                    string[] unitReward;
                    foreach (var reward in rewardsStr)
                    {
                        unitReward = StringSplit.GetArray(":", reward);
                        Info.AccumulateRewards.Add(unitReward[0], reward);
                    }
                    Info.StartTime = reader.GetDateTime(3);
                    Info.Rewarded = reader.GetBoolean(4);
                    List.Add(Info.Type, Info);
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

    public class QueryUpdateAnswerQuestionInfo : AbstractDBQuery
    {
        int uid;
        private AnswerQuestionInfo info;

        public QueryUpdateAnswerQuestionInfo(int uid, AnswerQuestionInfo info)
        {
            this.uid = uid;
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `answer_question` SET questions=@questions, accumulateRewards=@accumulateRewards, startTime=@startTime, rewarded=@rewarded WHERE uid=@uid AND type=@type;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", info.Type);
            cmd.Parameters.AddWithValue("@questions", info.Questions.ToString("|"));
            cmd.Parameters.AddWithValue("@accumulateRewards", info.GetAccumulateRewardsStr());
            cmd.Parameters.AddWithValue("@startTime", info.StartTime);
            cmd.Parameters.AddWithValue("@rewarded", info.Rewarded);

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

    public class QueryBatchInsertAnswerQuestion : AbstractDBQuery
    {
        private List<AnswerQuestionInfo> list = new List<AnswerQuestionInfo>();
        private int uid;

        public QueryBatchInsertAnswerQuestion(int pc_uid, List<AnswerQuestionInfo> list)
        {
            uid = pc_uid;
            this.list = list;
        }

        public override bool Execute()
        {
            string text = "";
            text = @"INSERT INTO `answer_question` (uid, type, questions) VALUES ";

            for (int i = 0; i < list.Count; ++i)
            {
                if (i != list.Count - 1)
                {
                    text += string.Format("({0},{1},{2}),",
                            uid, list[i].Type, "'" + list[i].Questions.ToString("|") + "'");
                }
                else
                {
                    // 最后一条记录以分号结尾
                    text += string.Format("({0},{1},{2});",
                            uid, list[i].Type, "'" + list[i].Questions.ToString("|") + "'");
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

    public class QueryBatchUpdateAnswerQuestionInfo : AbstractDBQuery
    {
        private List<AnswerQuestionInfo> list = new List<AnswerQuestionInfo>();
        private int uid;

        public QueryBatchUpdateAnswerQuestionInfo(int pcUid, List<AnswerQuestionInfo> list)
        {
            uid = pcUid;
            this.list = list;
        }

        public override bool Execute()
        {
            string text = "";
            foreach (var item in list)
            {
                int rewarded = item.Rewarded ? 1 : 0;
                text += $"UPDATE `answer_question` SET `questions`={"'"+item.Questions.ToString("|")+"'"}, accumulateRewards={"'"+item.GetAccumulateRewardsStr()+"'"}, rewarded={rewarded} WHERE uid={uid} and type={item.Type};";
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
    #endregion
}
