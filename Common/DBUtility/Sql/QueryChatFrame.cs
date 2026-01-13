using ServerModels;
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace DBUtility
{
    public class QueryInsertChatFrame : AbstractDBQuery
    {
        int ownerUid;
        int typeId;
        ulong uid;
        int pileNum;
        int activateState;
        int generateTime;
        int newObtain;

        public QueryInsertChatFrame(ChatFrameInfo info)
        {
            this.ownerUid = info.OwnerUid;
            this.uid = info.Uid;
            this.typeId = info.TypeId;
            this.pileNum = info.PileNum;
            this.activateState = info.ActivateState;
            this.generateTime = info.GenerateTime;
            this.newObtain = info.NewObtain;      
        }

        public QueryInsertChatFrame(int ownerUid, ulong uid, int type_id, int activateState, int pileNum,int generate_time, int newObtain)
        {
            this.ownerUid = ownerUid;
            this.typeId = type_id;
            this.uid = uid;
            this.pileNum = pileNum;
            this.activateState = activateState;
            this.generateTime = generate_time;
            this.newObtain = newObtain;
        }
    
        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO items_chatframe (uid,ownerUid,typeId,activateState,pileNum,generateTime,newObtain) VALUES (@uid,@ownerUid,@typeId,@activateState,@pileNum,@generateTime,@newObtain);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@typeId", typeId);
            cmd.Parameters.AddWithValue("@activateState", activateState);
            cmd.Parameters.AddWithValue("@pileNum", pileNum);
            cmd.Parameters.AddWithValue("@generateTime", generateTime);
            cmd.Parameters.AddWithValue("@newObtain", newObtain);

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


    public class QueryUpdateChatFrame : AbstractDBQuery
    {
        ulong uid;
        int activateState;

        public QueryUpdateChatFrame(ulong uid, int activateState)
        {
            this.uid = uid;
            this.activateState = activateState;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE items_chatframe SET activateState=@activateState WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@activateState", activateState);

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

    public class QueryLoadChatFrame : AbstractDBQuery
    {
        private int ownerUid;
        //private string tableName;

        public List<ChatFrameInfo> List = new List<ChatFrameInfo>();
        private ChatFrameInfo Model;

        public QueryLoadChatFrame(int pc_uid)
        {
            this.ownerUid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = "SELECT uid,typeId,pileNum,generateTime,activateState,newObtain FROM items_chatframe WHERE ownerUid = @ownerUid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ulong uid = reader.GetUInt64(0);
                    int typeId = reader.GetInt32(1);
                    int pileNum = reader.GetInt32(2);
                    Model = new ChatFrameInfo()
                    {
                        OwnerUid = ownerUid,
                        Uid = reader.GetUInt64(0),
                        TypeId = reader.GetInt32(1),
                        PileNum = reader.GetInt32(2),
                        GenerateTime = reader.GetInt32(3),
                        ActivateState = reader.GetInt32(4),
                        NewObtain = reader.GetInt32(5),
                    };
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
   
    public class QueryLoadCurChatFrameId : AbstractDBQuery
    {
        private int ownerUid;
        public ulong Uid;
        public int TypeId;

        public QueryLoadCurChatFrameId(int pc_uid)
        {
            this.ownerUid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = "SELECT uid,typeId FROM items_chatframe WHERE ownerUid = @ownerUid AND activateState = @activateState;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@activateState", 1);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Uid = reader.GetUInt64(0);
                    TypeId = reader.GetInt32(1);
                    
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

    public class QueryUpdateChatFrameObtainInfo : AbstractDBQuery
    {
        ulong uid;
        int generateTime;
        int newObtain;

        public QueryUpdateChatFrameObtainInfo(ulong uid, int generateTime, int newObtain)
        {
            this.uid = uid;
            this.generateTime = generateTime;
            this.newObtain = newObtain;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE items_chatframe SET generateTime=@generateTime, newObtain=@newObtain WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@generateTime", generateTime);
            cmd.Parameters.AddWithValue("@newObtain", newObtain);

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

    public class QueryUpdateChatFrameObtainState : AbstractDBQuery
    {
        ulong uid;     
        int newObtain;

        public QueryUpdateChatFrameObtainState(ulong uid, int newObtain)
        {
            this.uid = uid;        
            this.newObtain = newObtain;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE items_chatframe SET newObtain=@newObtain WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);   
            cmd.Parameters.AddWithValue("@newObtain", newObtain);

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
           
