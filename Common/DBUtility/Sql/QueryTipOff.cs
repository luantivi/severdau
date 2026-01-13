using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadOneTypeTipOffInfo : AbstractDBQuery
    {
        private int type, startServerId, endServerId, curPage, pageSize;
        private string beginTime,endTime;
        public List<TipOffInfo> Infos = new List<TipOffInfo>();
        public int TotalCount;    

        public QueryLoadOneTypeTipOffInfo(int type, int startServerId, int endServerId, string beginTime, string endTime, int curPage, int pageSize)
        {
            this.type = type;
            this.startServerId = startServerId;
            this.endServerId = endServerId;
            this.beginTime = beginTime;
            this.endTime = endTime;
            this.curPage = curPage;
            this.pageSize = pageSize;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT id, serverId, name, destUid, destName, type, content, description, time FROM tip_off WHERE (serverId BETWEEN @startServerId AND @endServerId) AND (time BETWEEN @beginTime AND @endTime) AND type = @type AND unVoice=0 AND freeze=0 AND ignoreState=0 ORDER BY time DESC LIMIT @beginCount, @endCount;
                                    SELECT COUNT(*) FROM tip_off WHERE (serverId BETWEEN @startServerId AND @endServerId) AND(time BETWEEN @beginTime AND @endTime) AND type = @type AND unVoice=0 AND freeze=0 AND ignoreState=0;";
            cmd.CommandType = System.Data.CommandType.Text;        
            cmd.Parameters.AddWithValue("@startServerId", startServerId);
            cmd.Parameters.AddWithValue("@endServerId", endServerId);
            cmd.Parameters.AddWithValue("@beginTime", beginTime);
            cmd.Parameters.AddWithValue("@endTime", endTime);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@beginCount", (curPage - 1) * pageSize);
            cmd.Parameters.AddWithValue("@endCount", pageSize);        

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    TipOffInfo info = new TipOffInfo()
                    {
                        Id = reader.GetInt32(0),
                        ServerId = reader.GetInt32(1),
                        Name = reader.GetString(2),
                        DestUid = reader.GetInt32(3),
                        DestName = reader.GetString(4),
                        Type = reader.GetInt32(5),
                        Content = reader.GetString(6),
                        Description = reader.GetString(7),
                        Time = reader.GetString(8)
                    };

                    Infos.Add(info);
                }

                if (reader.NextResult())
                {
                    reader.Read();
                    TotalCount = reader.GetInt32(0);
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

    public class QueryLoadAllTypeTipOffInfo : AbstractDBQuery
    {
        private int startServerId, endServerId, curPage, pageSize;
        private string beginTime, endTime;
        public List<TipOffInfo> Infos = new List<TipOffInfo>();
        public int TotalCount;

        public QueryLoadAllTypeTipOffInfo(int startServerId, int endServerId, string beginTime, string endTime, int curPage, int pageSize)
        {           
            this.startServerId = startServerId;
            this.endServerId = endServerId;
            this.beginTime = beginTime;
            this.endTime = endTime;
            this.curPage = curPage;
            this.pageSize = pageSize;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT id, serverId, name, destUid, destName, type, content, description, time FROM tip_off WHERE (serverId BETWEEN @startServerId AND @endServerId) AND (time BETWEEN @beginTime AND @endTime) AND unVoice=0 AND freeze=0 AND ignoreState=0 ORDER BY time DESC LIMIT @beginCount, @endCount;
                                    SELECT COUNT(*) FROM tip_off WHERE (serverId BETWEEN @startServerId AND @endServerId) AND(time BETWEEN @beginTime AND @endTime) AND unVoice=0 AND freeze=0 AND ignoreState=0;";
            cmd.CommandType = System.Data.CommandType.Text;           
            cmd.Parameters.AddWithValue("@startServerId", startServerId);
            cmd.Parameters.AddWithValue("@endServerId", endServerId);
            cmd.Parameters.AddWithValue("@beginTime", beginTime);
            cmd.Parameters.AddWithValue("@endTime", endTime);
            cmd.Parameters.AddWithValue("@beginCount", (curPage - 1) * pageSize);
            cmd.Parameters.AddWithValue("@endCount", pageSize);


            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    TipOffInfo info = new TipOffInfo()
                    {
                        Id = reader.GetInt32(0),
                        ServerId = reader.GetInt32(1),
                        Name = reader.GetString(2),
                        DestUid = reader.GetInt32(3),
                        DestName = reader.GetString(4),
                        Type = reader.GetInt32(5),
                        Content = reader.GetString(6),
                        Description = reader.GetString(7),
                        Time = reader.GetString(8)
                    };

                    Infos.Add(info);                  
                }
                if (reader.NextResult())
                {
                    reader.Read();
                    TotalCount = reader.GetInt32(0);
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

    public class QueryInsertTipOffInfo : AbstractDBQuery
    {
        int serverId, pcUid, destUid, type;
        string name, destName, content, description, time;

        public QueryInsertTipOffInfo(int serverId, int pcUid, string name, int destUid, string destName, int type, string content, string description, string time)
        {
            this.serverId = serverId;
            this.pcUid = pcUid;
            this.name = name;
            this.destUid = destUid;
            this.destName = destName;
            this.type = type;
            this.content = content;
            this.description = description;
            this.time = time;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `tip_off` (serverId, uid, name, destUid, destName, type, content, description, time) VALUES (@serverId,@pcUid,@name,@destUid,@destName,@type,@content,@description,@time);";          

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@serverId", serverId);
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@destUid", destUid);
            cmd.Parameters.AddWithValue("@destName", destName);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@content", content);
            cmd.Parameters.AddWithValue("@description", description);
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

            return true;
        }
    }

    public class QueryLoadDestUidTipOffStateInfo : AbstractDBQuery
    {
        private int destUid;      
        public List<TipOffStateInfo> Infos = new List<TipOffStateInfo>();       

        public QueryLoadDestUidTipOffStateInfo(int destUid)
        {
            this.destUid = destUid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT unVoice, freeze, ignoreState FROM tip_off WHERE destUid = @destUid;";                         
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@destUid", destUid);       

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    TipOffStateInfo info = new TipOffStateInfo()
                    {
                        Unvoice = reader.GetInt32(0),
                        Freeze = reader.GetInt32(1),
                        IgnoreState = reader.GetInt32(2),                     
                    };

                    Infos.Add(info);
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

    public class QueryUpdateTipOffUnVoice : AbstractDBQuery
    {
        int uid, unVoice;       

        public QueryUpdateTipOffUnVoice(int uid, int unVoice)
        {
            this.uid = uid;
            this.unVoice = unVoice;
        }
        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `tip_off` SET `unVoice`=@unVoice WHERE destUid = @destUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@destUid", uid);
            cmd.Parameters.AddWithValue("@unVoice", unVoice);         

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }
            m_result = null;
            return true;
        }
    }

    public class QueryUpdateTipOffFreeze : AbstractDBQuery
    {
        int uid, freeze;

        public QueryUpdateTipOffFreeze(int uid, int freeze)
        {
            this.uid = uid;
            this.freeze = freeze;
        }
        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `tip_off` SET `freeze`=@freeze WHERE destUid = @destUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@destUid", uid);
            cmd.Parameters.AddWithValue("@freeze", freeze);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }
            m_result = null;
            return true;
        }
    }

    public class QueryUpdateTipOffIgnoreState : AbstractDBQuery
    {
        int id, ignoreState;

        public QueryUpdateTipOffIgnoreState(int id, int ignoreState)
        {
            this.id = id;
            this.ignoreState = ignoreState;
        }
        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `tip_off` SET `ignoreState`=@ignoreState WHERE id = @id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@ignoreState", ignoreState);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }
            m_result = null;
            return true;
        }
    }
}
