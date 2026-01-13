using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryLoadTask : AbstractDBQuery
    {
        private int uid;
        //private string tableName;
        public List<TaskItem> List = new List<TaskItem>();
        private TaskItem Model;

        public QueryLoadTask(int pc_uid)
        {
            this.uid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = "SELECT task_id, param_type, param_num, cur_num, time FROM task_current WHERE pc_uid = @pc_uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pc_uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new TaskItem();
                    Model.Id = reader.GetInt32(0);
                    Model.ParamType = reader.GetInt32(1);
                    Model.ParamNum = reader.GetInt32(2);
                    Model.CurNum = reader.GetInt32(3);
                    Model.Time = reader.GetInt32(4);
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
            }
            return true;
        }
    }

    public class QueryInsertTaskInfo : AbstractDBQuery
    {
        int pcUid;
        TaskItem task;

        public QueryInsertTaskInfo(int pc_uid, TaskItem task)
        {
            pcUid = pc_uid;
            this.task = task;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO task_current (pc_uid,task_id, param_type, param_num, cur_num, time) VALUES (@pcUid,@taskId,@paramType,@paramNum,@curNum,@time);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@taskId", task.Id);
            cmd.Parameters.AddWithValue("@paramType", task.ParamType);
            cmd.Parameters.AddWithValue("@paramNum", task.ParamNum);
            cmd.Parameters.AddWithValue("@curNum", task.CurNum);
            cmd.Parameters.AddWithValue("@time", task.Time);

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

    public class QueryUpdateTaskInfo : AbstractDBQuery
    {
        int pcUid;

        int taskId;
        //int paramType;
        //int paramNum;
        int curNum;
        //int time;
        public QueryUpdateTaskInfo(int pc_uid, int taskId, int curNum)
        {
            pcUid = pc_uid;
            this.taskId = taskId;
            //this.paramType = paramType;
            //this.paramNum = paramNum;
            this.curNum = curNum;
            //this.time = time;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `task_current` SET cur_num=@curNum WHERE pc_uid=@pcUid AND task_id=@taskId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@taskId", taskId);
            cmd.Parameters.AddWithValue("@curNum", curNum);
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

    public class QueryReplaceTaskInfo : AbstractDBQuery
    {
        int pcUid;

        int taskId;
        int paramType;
        int paramNum;
        int curNum;
        int time;

        int oldTaskId;
        public QueryReplaceTaskInfo(int pc_uid, int taskId, int paramType, int paramNum, int curNum, int time, int oldTaskId)
        {
            pcUid = pc_uid;
            this.taskId = taskId;
            this.paramType = paramType;
            this.paramNum = paramNum;
            this.curNum = curNum;
            this.time = time;
            this.oldTaskId = oldTaskId;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `task_current` SET task_id=@taskId,param_type=@paramType,param_num=@paramNum,
                                cur_num=@curNum,time=@time WHERE pc_uid=@pcUid AND task_id=@oldTaskId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@taskId", taskId);
            cmd.Parameters.AddWithValue("@paramType", paramType);
            cmd.Parameters.AddWithValue("@paramNum", paramNum);
            cmd.Parameters.AddWithValue("@curNum", curNum);
            cmd.Parameters.AddWithValue("@time", time);
            cmd.Parameters.AddWithValue("@oldTaskId", oldTaskId);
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

    public class QueryDeleteTaskInfo : AbstractDBQuery
    {
        int pcUid;

        int taskId;
        //int paramType;
        //int paramNum;
        //int curNum;
        //int time;
        public QueryDeleteTaskInfo(int pc_uid, int taskId)
        {
            pcUid = pc_uid;
            this.taskId = taskId;
            //this.paramType = paramType;
            //this.paramNum = paramNum;
            //this.curNum = curNum;
            //this.time = time;
        }

        public override bool Execute()
        {
            cmd.CommandText = "DELETE FROM `task_current` WHERE pc_uid=@pcUid AND task_id=@taskId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@taskId", taskId);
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

    public class QueryLoadTaskFinishState : AbstractDBQuery
    {
        private int uid;
        public TaskFinishState TaskFinishState;

        public QueryLoadTaskFinishState(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT dailyFinishNum, weeklyFinishNum, dailyReward, weeklyReward, dailyRefreshTime, weeklyRefreshTime,period FROM `task_finish_state` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                reader.Read();
                TaskFinishState = new TaskFinishState()
                {
                    DailyNum = reader.GetInt32(0),
                    WeeklyNum = reader.GetInt32(1),
                    DailyRewarded = reader.GetString(2).ToList('|'),
                    WeeklyRewarded = reader.GetString(3).ToList('|'),
                    DailyRefreshTime = reader.GetDateTime(4),
                    WeeklyRefreshTime = reader.GetDateTime(5),
                    Period = reader.GetInt32(6)
                };
                if (TaskFinishState.Period == 0)
                {
                    TaskFinishState.Period = 1;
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

    public class QueryUpdateTaskFinishState : AbstractDBQuery
    {
        int uid;
        private TaskFinishState finishState;

        public QueryUpdateTaskFinishState(int pc_uid, TaskFinishState finishState)
        {
            uid = pc_uid;
            this.finishState = finishState;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `task_finish_state` SET dailyFinishNum=@dailyFinishNum,weeklyFinishNum=@weeklyFinishNum,dailyReward=@dailyReward,weeklyReward=@weeklyReward,dailyRefreshTime=@dailyRefreshTime,weeklyRefreshTime=@weeklyRefreshTime,period=@period WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@dailyFinishNum", finishState.DailyNum);
            cmd.Parameters.AddWithValue("@weeklyFinishNum", finishState.WeeklyNum);
            cmd.Parameters.AddWithValue("@dailyReward", finishState.DailyRewarded.ToString("|"));
            cmd.Parameters.AddWithValue("@weeklyReward", finishState.WeeklyRewarded.ToString("|"));
            cmd.Parameters.AddWithValue("@dailyRefreshTime", finishState.DailyRefreshTime);
            cmd.Parameters.AddWithValue("@weeklyRefreshTime", finishState.WeeklyRefreshTime);
            cmd.Parameters.AddWithValue("@period", finishState.Period);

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
