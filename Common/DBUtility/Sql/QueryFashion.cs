using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryInsertFashion : AbstractDBQuery
    {
        int ownerUid;
        ulong uid;
        int typeId;
        int pileNum;
        int activateState;
        int generateTime;

        public QueryInsertFashion(int ownerUid, ulong uid, int typeId, int activateState, int pileNum,int generateTime)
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
            cmd.CommandText = @"INSERT INTO items_fashion (uid,ownerUid,typeId,activateState,pileNum,generateTime) VALUES (@uid,@ownerUid,@id,@activateState,@pileNum,@generateTime);";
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
            finally
            {
               //conn.Close();
            }
            return true;
        }
    }

    public class QueryInsertFashions : AbstractDBQuery
    {
        List<FashionInfo> items;

        public QueryInsertFashions(List<FashionInfo> items)
        {
            this.items = items;
        }

        public override bool Execute()
        {
            List<string> itemStr = items.ConvertAll<string>(item => $"('{item.Uid}','{item.OwnerUid}','{item.TypeId}','{item.ActivateState}','{item.PileNum}','{item.GenerateTime}')");
            string itemsStr = string.Join(",", itemStr);

            cmd.CommandText = @"INSERT INTO items_fashion (uid,ownerUid,typeId,activateState,pileNum,generateTime) VALUES " + itemsStr + ";";
            cmd.CommandType = System.Data.CommandType.Text;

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


    public class QueryUpdateFashionCount : AbstractDBQuery
    {
        ulong uid;
        int pileNum;
        int generateTime;
        int activateState;

        public QueryUpdateFashionCount(ulong uid, int pileNum, int activateState, int generate_time)
        {
            this.generateTime = generate_time;
            this.uid = uid;
            this.pileNum = pileNum;
            this.activateState = activateState;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE items_fashion SET pileNum=@pileNum,generateTime=@generateTime,activateState=@activateState WHERE uid=@uid;";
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


    public class QueryLoadFashion : AbstractDBQuery
    {
        private int ownerUid;

        public List<FashionInfo> List = new List<FashionInfo>();
        private FashionInfo Model;

        public QueryLoadFashion(int pc_uid)
        {
            this.ownerUid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = "SELECT uid,typeId,pileNum,generateTime,activateState FROM items_fashion WHERE ownerUid = @ownerUid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new FashionInfo()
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

}
