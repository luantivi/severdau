using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryLoadAction : AbstractDBQuery
    {
        private int uid;
        private List<ActionInfo> actionInfos = new List<ActionInfo>();
        public List<ActionInfo> ActionInfos => actionInfos;

        public QueryLoadAction(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT id, curNum, state, time, infos FROM `action` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ActionInfo info = new ActionInfo()
                    {
                        Id = reader.GetInt32(0),
                        Num = reader.GetInt32(1),
                        State = reader.GetInt32(2),
                        Time = reader.GetInt32(3),
                        Infos = reader.GetString(4),
                    };

                    actionInfos.Add(info);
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

    public class QueryInsertAction : AbstractDBQuery
    {
        private int uid;
        private ActionInfo actionInfo;

        public QueryInsertAction(int uid, ActionInfo info)
        {
            this.uid = uid;
            actionInfo = info;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"Insert into `action`(`uid`, `id`, `curNum`, `state`, `time`, `infos`) VALUES (@uid, @id, @curNum,@state,@time,@infos);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@id", actionInfo.Id);
            cmd.Parameters.AddWithValue("@curNum", actionInfo.Num);
            cmd.Parameters.AddWithValue("@state", actionInfo.State);
            cmd.Parameters.AddWithValue("@time", actionInfo.Time);
            cmd.Parameters.AddWithValue("@infos", actionInfo.Infos);

            try
            {
                m_result = cmd.ExecuteNonQuery();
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

    public class QueryUpdateAction : AbstractDBQuery
    {
        private int uid;
        private ActionInfo actionInfo;

        public QueryUpdateAction(int uid, ActionInfo info)
        {
            this.uid = uid;
            actionInfo = info;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"update `action` set `curNum`=@curNum, `state`=@state, `time`=@time,`infos`=@infos WHERE uid=@uid and id=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@id", actionInfo.Id);
            cmd.Parameters.AddWithValue("@curNum", actionInfo.Num);
            cmd.Parameters.AddWithValue("@state", actionInfo.State);
            cmd.Parameters.AddWithValue("@time", actionInfo.Time);
            cmd.Parameters.AddWithValue("@infos", actionInfo.Infos);

            try
            {
                m_result = cmd.ExecuteNonQuery();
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
}

