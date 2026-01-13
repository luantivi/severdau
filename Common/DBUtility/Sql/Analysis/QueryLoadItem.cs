using System;

namespace DBUtility
{
    public class QueryLoadObtainItem : AbstractDBQuery
    {
        private int uid;
        string tableName;
        string itemType, modelId;

        public int Count;

        public QueryLoadObtainItem(int uid, string tableName, string itemType, string modelId)
        {
            this.uid = uid;
            this.tableName = tableName;
            this.modelId = modelId;
            this.itemType = itemType;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;

            cmd.CommandText = @"SELECT sum(count) FROM " + tableName + " WHERE `uid` = @uid  and moduleId = @modelId and  itemType = @itemType ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@modelId", modelId);
            cmd.Parameters.AddWithValue("@itemType", itemType);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    if (!reader.IsDBNull(0))
                    {
                        Count = reader.GetInt32(0);
                    }
                    m_result = 1;
                }
                else
                {
                    m_result = 0;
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

    public class QueryLoadConsumeItem : AbstractDBQuery
    {
        private int uid;
        string tableName;
        string itemType, modelId;

        public int Count;

        public QueryLoadConsumeItem(int uid, string tableName, string itemType, string modelId)
        {
            this.uid = uid;
            this.tableName = tableName;
            this.modelId = modelId;
            this.itemType = itemType;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            m_result = -1;

            cmd.CommandText = @"SELECT sum(count) FROM " + tableName + " WHERE `uid` = @uid  and moduleId = @modelId and  itemType = @itemType ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@modelId", modelId);
            cmd.Parameters.AddWithValue("@itemType", itemType);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    if (!reader.IsDBNull(0))
                    {
                        Count = reader.GetInt32(0);
                    }
                    m_result = 1;
                }
                else
                {
                    m_result = 0;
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
