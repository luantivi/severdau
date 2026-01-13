using CommonUtility.Job;
using DBUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using ServerShared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    class QueryLogin : AbstractDBQuery
    {
        string AccountName;
        string ChannelName;
        string DeviceId;
        public string Password;
        public HashSet<int> CharUids = new HashSet<int>();
        public DateTime CreateTime;
        public string RegisterId;

        internal QueryLogin(string account_id, string channel_name, string device_id)
        {
            AccountName = account_id;
            ChannelName = channel_name;
            DeviceId = device_id;
            if (string.IsNullOrEmpty(channel_name))
            {
                this.ChannelName = "default";
            }
        }

        public override bool Execute()
        {
            m_result = -1;
            cmd.CommandText = "SELECT password,time_created,char_uids,register_id FROM account WHERE id=@accountName and channel_name=@channelName;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@accountName", AccountName);
            cmd.Parameters.AddWithValue("@channelName", ChannelName);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Password = reader.GetString(0);
                    CreateTime = reader.GetDateTime(1);
                    string lastMainidString = reader.GetString(2);
                    RegisterId = reader.GetString(3);
                    if (!string.IsNullOrEmpty(lastMainidString))
                    {
                        string[] charUidStrings = lastMainidString.Split('|');
                        foreach (var item in charUidStrings)
                        {
                            if (!string.IsNullOrEmpty(item))
                            {
                                CharUids.Add(int.Parse(item));
                            }
                        }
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

    class QueryUpdateAccountRegisterId : AbstractDBQuery
    {
        string accountName;
        string channelName;
        string registerId;

        internal QueryUpdateAccountRegisterId(string account_name, string channel_name, string register_id)
        {
            this.accountName = account_name;
            this.channelName = channel_name;
            this.registerId = register_id;
            if (string.IsNullOrEmpty(channel_name))
            {
                this.channelName = "default";
            }
        }

        public override bool Execute()
        {
            m_result = 0;

            cmd.CommandText = "UPDATE account SET register_id=@registerId WHERE id=@accountName and channel_name=@channelName;";
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.Parameters.AddWithValue("@accountName", accountName);
            cmd.Parameters.AddWithValue("@channelName", channelName);
            cmd.Parameters.AddWithValue("@registerId", registerId);
            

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


    public class QueryGetCharacterList : AbstractDBQuery
    {
        public List<CharacterEnterInfo> CharacterList = new List<CharacterEnterInfo>();
        string channelName;
        string accountName;
        public bool GM = false;
        private int mainId;
        public QueryGetCharacterList(string account_name, string channel_name, int mainId)
        {
            this.mainId = mainId;
            accountName = account_name;
            channelName = channel_name;
            if (string.IsNullOrEmpty(channelName))
            {
                channelName = "default";
            }
        }

        public override bool Execute()
        {
            cmd.CommandText = @"SELECT `uid`,`charName`,`level`,`job`,`sex`,`camp`, `fashionId`,`faceIcon`,
                               `showFaceJpg`,`follower`,`main`,`mapId`,`channel`,`gm`,`hero`
                                 FROM `character` WHERE accountName = @accountName AND channelName = @channelName AND sourceMain = @main";
            cmd.Parameters.AddWithValue("@accountName", accountName);
            cmd.Parameters.AddWithValue("@channelName", channelName);
            cmd.Parameters.AddWithValue("@main", mainId);
            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    CharacterEnterInfo character = new CharacterEnterInfo();
                    character.Uid = reader.GetInt32(0);
                    character.Name = reader.GetString(1);
                    character.Level = reader.GetInt32(2);
                    character.Job = reader.GetInt32(3);
                    character.Sex = reader.GetInt32(4);
                    character.Camp = reader.GetInt32(5);
                    character.FashionId = reader.GetInt32(6);
                    character.FaceIcon = reader.GetInt32(7);
                    character.ShowFaceJpg = reader.GetBoolean(8);
                    character.FollowerId = reader.GetInt32(9);

                    character.MainId = reader.GetInt32(10);
                    int mapId = reader.GetInt32(11);
                    character.MapId = mapId == 0 ? 1 : mapId;
                    character.Channel = reader.GetInt32(12);

                    GM = reader.GetBoolean(13);

                    string heroInfoString = reader.GetString(14);
                    string[] heroInfo = CommonUtility.StringSplit.GetArray("|", heroInfoString);
                    if (heroInfo.Length > 0)
                    {
                        character.HeroId = int.Parse(heroInfo[0]);
                    }
                    //if (heroInfo.Length > 1)
                    //{
                    //    character.HeroLevel = int.Parse(heroInfo[1]);
                    //}
                    //if (heroInfo.Length > 2)
                    //{
                    //    character.HeroTitleLevel = int.Parse(heroInfo[2]);
                    //}
                    //if (heroInfo.Length > 3)
                    //{
                    //    character.HeroAwrakenLevel = int.Parse(heroInfo[3]);
                    //}
                    CharacterList.Add(character);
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

    public class QueryUpdateShipStep : AbstractDBQuery
    {
        int uid;
        int shipStep;

        public QueryUpdateShipStep(int uid, int step)
        {
            this.uid = uid;
            shipStep = step;
        }

        public override bool Execute()
        {
            m_result = 0;

            cmd.CommandText = "UPDATE `character` SET `shipStep`=@step WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@step", shipStep);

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
