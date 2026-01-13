using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryInsertFaceFrame : AbstractDBQuery
    {
        int ownerUid;
        ulong uid;
        int typeId;
        int pileNum;
        int activateState;
        int generateTime;

        public QueryInsertFaceFrame(FaceFrameInfo info)
        {
            this.ownerUid = info.OwnerUid;
            this.uid = info.Uid;
            this.typeId = info.TypeId;
            this.pileNum = info.PileNum;
            this.activateState = info.ActivateState;
            this.generateTime = info.GenerateTime;
        }

        public QueryInsertFaceFrame(int ownerUid, ulong uid, int typeId, int activateState, int pileNum,int generateTime)
        {
            this.ownerUid = ownerUid;
            this.typeId = typeId;
            this.uid = uid;
            this.pileNum = pileNum;
            this.activateState = activateState;
            this.generateTime = generateTime;
        }
    
        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO items_faceframe (uid,ownerUid,typeId,activateState,pileNum,generateTime) VALUES (@uid,@ownerUid,@typeId,@activateState,@pileNum,@generateTime);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@typeId", typeId);
            cmd.Parameters.AddWithValue("@activateState", activateState);
            cmd.Parameters.AddWithValue("@pileNum", pileNum);
            cmd.Parameters.AddWithValue("@generateTime", generateTime);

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


    public class QueryUpdateFaceFrameCount : AbstractDBQuery
    {
        ulong uid;
        int pileNum;
        int generateTime;
        int activateState;

        public QueryUpdateFaceFrameCount(ulong uid, int pileNum, int activateState, int generateTime)
        {
            this.generateTime = generateTime;
            this.uid = uid;
            this.pileNum = pileNum;
            this.activateState = activateState;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE items_faceframe SET pileNum=@pileNum,generateTime=@generateTime,activateState=@activateState WHERE uid=@uid ";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@pileNum", pileNum);
            cmd.Parameters.AddWithValue("@generateTime", generateTime);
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


    public class QueryLoadFaceFrame : AbstractDBQuery
    {
        private int ownerUid;
        //private string tableName;

        public List<FaceFrameInfo> List = new List<FaceFrameInfo>();
        private FaceFrameInfo Model;

        public QueryLoadFaceFrame(int pc_uid)
        {
            this.ownerUid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = "SELECT uid,typeId,pileNum,generateTime,activateState FROM items_faceframe WHERE ownerUid = @ownerUid ;";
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
                    Model = new FaceFrameInfo()
                    {
                        OwnerUid = ownerUid,
                        Uid = reader.GetUInt64(0),
                        TypeId = reader.GetInt32(1),
                        PileNum = reader.GetInt32(2),
                        GenerateTime = reader.GetInt32(3),
                        ActivateState = reader.GetInt32(4),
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

    public class QueryLoadCurFaceFrameId : AbstractDBQuery
    {
        private int ownerUid;
        public ulong Uid;
        public int TypeId;

        public QueryLoadCurFaceFrameId(int pc_uid)
        {
            this.ownerUid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = "SELECT uid,typeId FROM items_faceframe WHERE ownerUid = @ownerUid AND activateState = @activateState;";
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
            }
            return true;
        }

    }
}
