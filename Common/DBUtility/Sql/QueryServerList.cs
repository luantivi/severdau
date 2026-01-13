using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryInsertServerItem : AbstractDBQuery
    {
        private ServerItemModel item;

        public QueryInsertServerItem(ServerItemModel item)
        {
            this.item = item;
        }

        public override bool Execute()
        {
            m_result = 0;

            cmd.CommandText = "INSERT `server_list` (`id`,`isOpen`,`isNew`,`isLineUp`,`isRecommend`,`isMaintaining`,`registLimit`,`name`,`openTime`,`crossGroup`,`recommendLimit`) " +
                                        " VALUES(@id,@isOpen,@isNew,@isLineUp,@isRecommend,@isMaintaining,@registLimit,@name,@openTime,@crossGroup,@recommendLimit);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@id", item.Id);
            cmd.Parameters.AddWithValue("@isOpen", item.IsOpen);
            cmd.Parameters.AddWithValue("@isNew", item.IsNew);
            cmd.Parameters.AddWithValue("@isLineUp", item.IsLineUp);
            cmd.Parameters.AddWithValue("@isRecommend", item.IsRecommend);
            cmd.Parameters.AddWithValue("@isMaintaining", item.IsMaintaining);
            cmd.Parameters.AddWithValue("@registLimit", item.RegistLimit);
            cmd.Parameters.AddWithValue("@name", item.GetNameString());
            //cmd.Parameters.AddWithValue("@name", item.Name);
            cmd.Parameters.AddWithValue("@openTime", item.OpenTime.ToString());
            cmd.Parameters.AddWithValue("@crossGroup", item.CrossGroup);
            cmd.Parameters.AddWithValue("@recommendLimit", item.RecommendLimit);


            try
            {
                cmd.ExecuteNonQuery();
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = 0;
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
    public class QueryUpdateServersLineUpServer : AbstractDBQuery
    {
        private List<int> servers;

        public QueryUpdateServersLineUpServer(List<int> servers)
        {
            this.servers = servers;
        }

        public override bool Execute()
        {
            m_result = 0;

            if (servers.Count > 0)
            {
                string serverList = string.Join(",", servers);
                cmd.CommandText = "UPDATE `server_list` SET `isLineUp`=0;" +
                     "UPDATE `server_list` SET `isLineUp`=1 WHERE id in (" + serverList + ");";
            }
            else
            {
                cmd.CommandText = "UPDATE `server_list` SET `isLineUp`=0;";
            }

            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                cmd.ExecuteNonQuery();
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = 0;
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

    public class QueryUpdateServersRegistCharacterCount : AbstractDBQuery
    {
        private int id;
        private int registCharacterCount;

        public QueryUpdateServersRegistCharacterCount(int id, int registCharacterCount)
        {
            this.id = id;
            this.registCharacterCount = registCharacterCount;
        }

        public override bool Execute()
        {
            m_result = 0;

            cmd.CommandText = "UPDATE `server_list` SET `registCharacterCount`=@registCharacterCount WHERE `id`=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@registCharacterCount", registCharacterCount);
            cmd.Parameters.AddWithValue("@id", id);
            try
            {
                cmd.ExecuteNonQuery();
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = 0;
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

    public class QueryUpdateServersRecommend : AbstractDBQuery
    {
        private int id;
        private int isRecommend;

        public QueryUpdateServersRecommend(int id, int isRecommend)
        {
            this.id = id;
            this.isRecommend = isRecommend;
        }

        public override bool Execute()
        {
            m_result = 0;

            cmd.CommandText = "UPDATE `server_list` SET `isRecommend`=@isRecommend WHERE `id`=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@isRecommend", isRecommend);
            cmd.Parameters.AddWithValue("@id", id);
            try
            {
                cmd.ExecuteNonQuery();
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = 0;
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

    public class QueryUpdateServersNew : AbstractDBQuery
    {
        private int id;
        private int isNew;

        public QueryUpdateServersNew(int id, int isNew)
        {
            this.id = id;
            this.isNew = isNew;
        }

        public override bool Execute()
        {
            m_result = 0;

            cmd.CommandText = "UPDATE `server_list` SET `isNew`=@isNew WHERE `id`=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@isNew", isNew);
            cmd.Parameters.AddWithValue("@id", id);
            try
            {
                cmd.ExecuteNonQuery();
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = 0;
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

    public class QueryUpdateAllServersMaintaining : AbstractDBQuery
    {
        private int isMaintaining;

        public QueryUpdateAllServersMaintaining(int isMaintaining)
        {
            this.isMaintaining = isMaintaining;
        }

        public override bool Execute()
        {
            m_result = 0;

            cmd.CommandText = "UPDATE `server_list` SET `isMaintaining`=@isMaintaining;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@isMaintaining", isMaintaining);
            try
            {
                cmd.ExecuteNonQuery();
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = 0;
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

    public class QueryUpdateServersOpen : AbstractDBQuery
    {
        private int id;
        private int isOpen;

        public QueryUpdateServersOpen(int id, int isOpen)
        {
            this.id = id;
            this.isOpen = isOpen;
        }

        public override bool Execute()
        {
            m_result = 0;

            cmd.CommandText = "UPDATE `server_list` SET `isOpen`=@isOpen WHERE `id`=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@isOpen", isOpen);
            cmd.Parameters.AddWithValue("@id", id);
            try
            {
                cmd.ExecuteNonQuery();
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = 0;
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

    public class QueryUpdateServersMaintaining : AbstractDBQuery
    {
        private int id;
        private int isMaintaining;

        public QueryUpdateServersMaintaining(int id, int isMaintaining)
        {
            this.id = id;
            this.isMaintaining = isMaintaining;
        }

        public override bool Execute()
        {
            m_result = 0;

            cmd.CommandText = "UPDATE `server_list` SET `isMaintaining`=@isMaintaining WHERE `id`=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@isMaintaining", isMaintaining);
            cmd.Parameters.AddWithValue("@id", id);
            try
            {
                cmd.ExecuteNonQuery();
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = 0;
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
