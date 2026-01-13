using MySql.Data.MySqlClient;
using System;

namespace DBUtility
{
    public class QueryPushFigure : AbstractDBQuery
    {
        private int uid;

        public int Id { get; set; }
        public int Status { get; set; }

        public QueryPushFigure(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = "SELECT id, status FROM push_figure WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                char[] splitChar = new char[] { '|' };
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Id = reader.GetInt32(0);
                    Status = reader.GetInt32(1);

                    m_result = 1;
                    break;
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

    public class QueryUpdatePushFigure : AbstractDBQuery
    {
        int uid, id, status;

        public QueryUpdatePushFigure(int uid, int id, int status)
        {
            this.uid = uid;
            this.id = id;
            this.status = status;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `push_figure` SET id=@id, status=@status WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@status", status);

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
}
