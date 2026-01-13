using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{

    public class QueryInsertTitleInfo : AbstractDBQuery
    {      
        int ownerUid;
        int titleId;
        int state;
        int finishCount;
        int used;

        public QueryInsertTitleInfo(int ownerUid, int titleId, int state, int finishCount, int used)
        {
            this.ownerUid = ownerUid;
            this.titleId = titleId;
            this.state = state;
            this.finishCount = finishCount;
            this.used = used;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `title` (ownerUid, titleId, state, finishCount, used) VALUES (@ownerUid,@titleId,@state,@finishCount,@used);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@titleId", titleId);
            cmd.Parameters.AddWithValue("@state", state);
            cmd.Parameters.AddWithValue("@finishCount", finishCount);
            cmd.Parameters.AddWithValue("@used", used);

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

    public class QueryInsertTitleFinishCount : AbstractDBQuery
    {
        int ownerUid;
        int titleId;
        int finishCount;

        public QueryInsertTitleFinishCount(int ownerUid, int titleId, int finishCount)
        {
            this.ownerUid = ownerUid;
            this.titleId = titleId;
            this.finishCount = finishCount;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `title` (ownerUid, titleId, finishCount) VALUES (@ownerUid,@titleId,@finishCount);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@titleId", titleId);
            cmd.Parameters.AddWithValue("@finishCount", finishCount);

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

    public class QeuryGetTitles : AbstractDBQuery
    {
        int uid;
        public List<DbTitleItem> TitleList = new List<DbTitleItem>();
        public QeuryGetTitles(int uid)
        {
            this.uid = uid;          
        }


        public override bool Execute()
        {
            m_result = 0;
            this.cmd.Parameters.Clear();

            this.cmd.CommandText = @"SELECT titleId, state, finishCount, used FROM `title` WHERE ownerUid = @uid ;";
            this.cmd.CommandType = System.Data.CommandType.Text;
            this.cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DbTitleItem item = new DbTitleItem();
                    item.Id = reader.GetInt32(0);
                    item.State = reader.GetInt32(1);
                    item.FinishCount = reader.GetInt32(2);
                    item.Used = reader.GetInt32(3);
                    TitleList.Add(item);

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

    public class QueryUpdateTitles : AbstractDBQuery
    {
        private int pcUid;
        private string titles;
        private int curTitle;
        private string fishCount;

        public QueryUpdateTitles(int pcUid, string titles, int curTitle, string fishCount)
        {
            this.pcUid = pcUid;
            this.titles = titles;
            this.curTitle = curTitle;
            this.fishCount = fishCount;

        }
        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `title` SET titles=@title,cur_title=@cur_title,fish_count=@fish_count WHERE pc_uid=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@title", titles);
            cmd.Parameters.AddWithValue("@fish_count", fishCount);
            cmd.Parameters.AddWithValue("@cur_title", curTitle);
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
               //conn.Close();
            }

            return true;
        }
    }

    public class QueryUpdateTitleInfo : AbstractDBQuery
    {
        private int ownerUid;
        private int titleId;
        private int state;
        private int used;     

        public QueryUpdateTitleInfo(int ownerUid, int titleId, int state, int used)
        {
            this.ownerUid = ownerUid;
            this.titleId = titleId;
            this.state = state;
            this.used = used;
        }
        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `title` SET state=@state, used=@used WHERE ownerUid=@ownerUid AND titleId=@titleId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@titleId", titleId);
            cmd.Parameters.AddWithValue("@state", state);
            cmd.Parameters.AddWithValue("@used", used);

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
                //conn.Close();
            }

            return true;
        }
    }

    public class QueryUpdateTitleFinishCount : AbstractDBQuery
    {
        private int ownerUid;
        private int titleId;
        private int finishCount;

        public QueryUpdateTitleFinishCount(int ownerUid, int titleId, int finishCount)
        {
            this.ownerUid = ownerUid;
            this.titleId = titleId;
            this.finishCount = finishCount;

        }
        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `title` SET finishCount=@finishCount WHERE ownerUid=@ownerUid AND titleId=@titleId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@titleId", titleId);
            cmd.Parameters.AddWithValue("@finishCount", finishCount);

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
                //conn.Close();
            }

            return true;
        }
    }

    public class QueryUpdateTitleState : AbstractDBQuery
    {
        private int ownerUid;
        private int titleId;
        private int state;

        public QueryUpdateTitleState(int ownerUid, int titleId, int state)
        {
            this.ownerUid = ownerUid;
            this.titleId = titleId;
            this.state = state;

        }
        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `title` SET state=@state WHERE ownerUid=@ownerUid AND titleId=@titleId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@titleId", titleId);
            cmd.Parameters.AddWithValue("@state", state);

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
                //conn.Close();
            }

            return true;
        }
    }
   
    public class QueryGetTitle : AbstractDBQuery
    {
        int uid,titleId;
        public int FinishCount;
        public QueryGetTitle(int uid, int titleId)
        {
            this.uid = uid;
            this.titleId = titleId;
        }

        public override bool Execute()
        {
            m_result = 0;
            this.cmd.Parameters.Clear();

            this.cmd.CommandText = @"SELECT finishCount FROM `title` WHERE ownerUid = @uid AND titleId = @titleId ;";
            this.cmd.CommandType = System.Data.CommandType.Text;
            this.cmd.Parameters.AddWithValue("@uid", uid);
            this.cmd.Parameters.AddWithValue("@titleId", titleId);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    FinishCount = reader.GetInt32(0);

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
}
