using EnumerateUtility;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryLoadWelfareTrigger : AbstractDBQuery
    {
        private int uid;
        //private string tableName;
        public List<WelfareTriggerItem> List = new List<WelfareTriggerItem>();
        private WelfareTriggerItem Model;

        public QueryLoadWelfareTrigger(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT id, start, state, end FROM `welfare_trigger` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new WelfareTriggerItem();
                    Model.Id = reader.GetInt32(0);
                    Model.StartTime = reader.GetInt32(1);
                    Model.State = (WelfareTriggerState)reader.GetInt32(2);
                    Model.EndTime = reader.GetInt32(3);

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
                //conn.Close();
            }
            return true;
        }


    }

    public class QueryInsertWelfareTriggerItem : AbstractDBQuery
    {
        int pcUid;
        int id;
        int state;
        int start;
        int end;

        public QueryInsertWelfareTriggerItem(int pcUid, int id, int state, int start, int end)
        {
            this.pcUid = pcUid;
            this.id = id;
            this.state = state;
            this.start = start;
            this.end = end;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `welfare_trigger` (uid,id,state,start,end) VALUES (@pcUid,@id,@state,@start,@end);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@state", state);
            cmd.Parameters.AddWithValue("@start", start);
            cmd.Parameters.AddWithValue("@end", end);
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

    public class QueryUpdateWelfareTriggerItem : AbstractDBQuery
    {
        int pcUid;
        int id;
        int state;
        int start;
        int end;
        public QueryUpdateWelfareTriggerItem(int pcUid, int id, int state, int start, int end)
        {
            this.pcUid = pcUid;
            this.id = id;
            this.state = state;
            this.start = start;
            this.end = end;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `welfare_trigger` SET state=@state,start=@start,end=@end WHERE uid=@pcUid AND id=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@state", state);
            cmd.Parameters.AddWithValue("@start", start);
            cmd.Parameters.AddWithValue("@end", end);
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

    public class QueryGetMaxWelfareStallId : AbstractDBQuery
    {
        public int Id { get; set; }

        public override bool Execute()
        {
            m_result = -1;
            cmd.CommandText = "SELECT Max(Id) FROM `welfare_stalls`;";
            cmd.CommandType = System.Data.CommandType.Text;
            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    if (!reader.IsDBNull(0))
                    {
                        Id = reader.GetInt32(0);
                    }
                }
            }
            catch (Exception e)
            {
                m_result = -2;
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

    public class QueryLoadWelfareStalls : AbstractDBQuery
    {
        //private string tableName;
        public Dictionary<int, WelfareStallItem> List = new Dictionary<int, WelfareStallItem>();
        public QueryLoadWelfareStalls() { }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT `Id`,`Name`,`FirstEmail`,`FixedEmail`,`SendType`,`Day`,`Time` FROM `welfare_stalls`;";
            cmd.CommandType = System.Data.CommandType.Text;
            try
            {
                reader = cmd.ExecuteReader();
                WelfareStallItem Model;
                while (reader.Read())
                {
                    Model = new WelfareStallItem();
                    Model.Id = reader.GetInt32(0);
                    Model.Name = reader.GetString(1);
                    Model.FirstEmail = reader.GetInt32(2);
                    Model.FixedEmail = reader.GetInt32(3);
                    Model.Type = (WelfareSendType)reader.GetInt32(4);
                    Model.Day = reader.GetInt32(5);
                    Model.Time = TimeSpan.Parse(reader.GetString(6));
                    List[Model.Id] = Model;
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

    public class QueryLoadWelfarePlayer : AbstractDBQuery
    {
        //private string tableName;
        public Dictionary<int, Dictionary<int, List<WelfarePlayerItem>>> PlayerList = new Dictionary<int, Dictionary<int, List<WelfarePlayerItem>>>();
        public QueryLoadWelfarePlayer() { }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT `ServerId`,`Uid`,`WelfareId`,`Name`,`LastSend` FROM `welfare_player`;";
            cmd.CommandType = System.Data.CommandType.Text;
            try
            {
                reader = cmd.ExecuteReader();


                Dictionary<int, List<WelfarePlayerItem>> dic;
                List<WelfarePlayerItem> list;
                WelfarePlayerItem Model;
                while (reader.Read())
                {
                    Model = new WelfarePlayerItem();
                    Model.ServerId = reader.GetInt32(0);
                    Model.Uid = reader.GetInt32(1);
                    Model.Id = reader.GetInt32(2);
                    Model.Name = reader.GetString(3);
                    Model.LastTime = reader.GetInt32(4);


                    if (PlayerList.TryGetValue(Model.Id, out dic))
                    {
                        if (dic.TryGetValue(Model.ServerId, out list))
                        {
                            list.Add(Model);
                        }
                        else
                        {
                            list = new List<WelfarePlayerItem>();
                            list.Add(Model);
                            dic.Add(Model.ServerId, list);
                        }
                    }
                    else
                    {
                        dic = new Dictionary<int, List<WelfarePlayerItem>>();
                        list = new List<WelfarePlayerItem>();
                        list.Add(Model);
                        dic.Add(Model.ServerId, list);
                        PlayerList.Add(Model.Id, dic);
                    }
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

    public class QueryUpdateWelfarePlayer : AbstractDBQuery
    {
        int serverId;
        int uid;
        int id;
        int time;
        public QueryUpdateWelfarePlayer(int serverId, int uid, int id, int time)
        {
            this.serverId = serverId;
            this.uid = uid;
            this.id = id;
            this.time = time;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `welfare_player` SET LastSend=@time  WHERE ServerId=@serverId AND Uid=@uid AND WelfareId=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@time", time);
            cmd.Parameters.AddWithValue("@serverId", serverId);
            cmd.Parameters.AddWithValue("@id", id);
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

    public class QueryUpdateWelfareStalls : AbstractDBQuery
    {
        int id;
        string nane;
        int firstEmail;
        int fixedEmail;
        int sendType;
        int day;
        string time;
        public QueryUpdateWelfareStalls(int id, string nane, int firstEmail, int fixedEmail, int sendType, int day, string time)
        {
            this.id = id;
            this.nane = nane;
            this.firstEmail = firstEmail;
            this.fixedEmail = fixedEmail;
            this.sendType = sendType;
            this.day = day;
            this.time = time;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `welfare_stalls` SET Name=@nane,FirstEmail=@firstEmail,FixedEmail=@fixedEmail,SendType=@sendType,Day=@day,Time=@time  WHERE Id=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nane", nane);
            cmd.Parameters.AddWithValue("@firstEmail", firstEmail);
            cmd.Parameters.AddWithValue("@fixedEmail", fixedEmail);
            cmd.Parameters.AddWithValue("@sendType", sendType);
            cmd.Parameters.AddWithValue("@day", day);
            cmd.Parameters.AddWithValue("@time", time);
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

    public class QueryDeleteWelfarePlayer : AbstractDBQuery
    {
        int serverId;
        int uid;
        int id;
        public QueryDeleteWelfarePlayer(int serverId, int uid, int id)
        {
            this.serverId = serverId;
            this.uid = uid;
            this.id = id;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"DELETE from `welfare_player` WHERE ServerId=@serverId AND Uid=@uid AND WelfareId=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@serverId", serverId);
            cmd.Parameters.AddWithValue("@id", id);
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

    public class QueryDeleteWelfareStalls : AbstractDBQuery
    {
        int id;
        public QueryDeleteWelfareStalls(int id)
        {
            this.id = id;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"DELETE FROM `welfare_stalls` WHERE Id=@id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
         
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

    public class QueryInsertWelfareStallsItem : AbstractDBQuery
    {
        WelfareStallItem info;

        public QueryInsertWelfareStallsItem(WelfareStallItem info)
        {
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `welfare_stalls` (Id,Name,FirstEmail,FixedEmail,SendType,Day,Time) VALUES (@Id,@Name,@FirstEmail,@FixedEmail,@SendType,@Day,@Time);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@Id", info.Id);
            cmd.Parameters.AddWithValue("@Name", info.Name);
            cmd.Parameters.AddWithValue("@FirstEmail", info.FirstEmail);
            cmd.Parameters.AddWithValue("@FixedEmail", info.FixedEmail);
            cmd.Parameters.AddWithValue("@SendType", (int)info.Type);
            cmd.Parameters.AddWithValue("@Day", info.Day);
            cmd.Parameters.AddWithValue("@Time", info.Time);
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

    public class QueryInsertWelfarePlayerItem : AbstractDBQuery
    {
        WelfarePlayerItem info;

        public QueryInsertWelfarePlayerItem(WelfarePlayerItem info)
        {
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `welfare_player` (ServerId,Uid,WelfareId,Name,LastSend) VALUES (@ServerId,@Uid,@Id,@Name,@LastTime);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@Id", info.Id);
            cmd.Parameters.AddWithValue("@Name", info.Name);
            cmd.Parameters.AddWithValue("@ServerId", info.ServerId);
            cmd.Parameters.AddWithValue("@Uid", info.Uid);
            cmd.Parameters.AddWithValue("@LastTime", info.LastTime);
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
}
