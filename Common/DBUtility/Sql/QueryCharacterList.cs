using System;
using System.Collections.Generic;
using DBUtility;
using ServerModels;

namespace DBUtility
{
    public class QueryChannelCharacterList : AbstractDBQuery
    {
        private string accountName;
        private ChannelCharacterList characterList;
        public QueryChannelCharacterList(string account_name, ChannelCharacterList character_list)
        {
            accountName = account_name;
            characterList = character_list;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"SELECT `mainId`, `characterName` FROM `account_character_list` WHERE `accountName` = @account_name;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@account_name", accountName);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int mainId = reader.GetInt32(0);
                    string name = reader.GetString(1);
                    bool exist = false;
                    foreach (var item in characterList.data)
                    {
                        if (item.service == mainId)
                        {
                            exist = true;
                            item.roles.Add(name);
                            break;
                        }
                    }
                    if (exist == false)
                    {
                        Service server = new Service();
                        server.roles = new List<string>();
                        server.service = mainId;
                        server.roles.Add(name);
                        characterList.data.Add(server);
                    }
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
                if (reader != null)
                {
                    reader.Close();
                }
               //conn.Close();
            }
            return true;
        }
    }

    public class QueryRecentLoginServers : AbstractDBQuery
    {
        private string accountName;
        private List<int> servers;
        public QueryRecentLoginServers(string account_name, List<int> servers)
        {
            accountName = account_name;
            this.servers = servers;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"SELECT `lastMainIds` FROM `account` WHERE `id` = @account_name;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@account_name", accountName);

            try
            {
                string lastMainIds = string.Empty;
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lastMainIds = reader.GetString(0);
                }
                if (!string.IsNullOrEmpty(lastMainIds))
                {
                    string[] serversString = lastMainIds.Split('|');
                    foreach (var item in serversString)
                    {
                        int serverId = 0;
                        if (int.TryParse(item, out serverId))
                        {
                            servers.Add(serverId);
                        }
                    }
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

