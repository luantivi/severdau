using EnumerateUtility;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryInsertItem : AbstractDBQuery
    {
        int ownerUid;
        ulong uid;
        int typeId;
        int pileNum;
        int equipIndex;
        int generateTime;

        public QueryInsertItem(int ownerUid, ulong uid, int typeId, int equipIndex, int pileNum, int generateTime)
        {
            this.ownerUid = ownerUid;
            this.uid = uid;
            this.typeId = typeId;
            this.pileNum = pileNum;
            this.equipIndex = equipIndex;
            this.generateTime = generateTime;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO items (uid,ownerUid,typeId,equipIndex,pileNum,generateTime) VALUES (@uid,@ownerUid,@typeId,@equipIndex,@pileNum,@generateTime);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@typeId", typeId);
            cmd.Parameters.AddWithValue("@equipIndex", equipIndex);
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


    public class QueryUpdateItemCount : AbstractDBQuery
    {
        ulong uid;
        int pileNum;
        int generateTime;
        int equipIndex;

        public QueryUpdateItemCount(ulong uid, int pileNum, int equipIndex, int generateTime)
        {
            this.uid = uid;
            this.pileNum = pileNum;
            this.equipIndex = equipIndex;
            this.generateTime = generateTime;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE items SET pileNum=@pileNum,generateTime=@generateTime,equipIndex=@equipIndex WHERE uid=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@pileNum", pileNum);
            cmd.Parameters.AddWithValue("@generateTime", generateTime);
            cmd.Parameters.AddWithValue("@equipIndex", equipIndex);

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



    public class QueryRemoveItem : AbstractDBQuery
    {
        string tableName;
        ulong uid;

        public QueryRemoveItem(string table_name, ulong uid)
        {
            this.tableName = table_name;
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"DELETE FROM {0} WHERE uid=@uid;", tableName);
            cmd.CommandType = System.Data.CommandType.Text;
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

    public class QueryLoadItem : AbstractDBQuery
    {
        private int ownerUid;
        private string sqlString;

        public List<ItemInfo> List = new List<ItemInfo>();
        private ItemInfo Model;

        public QueryLoadItem(int pc_uid, string sqlString = "")
        {
            this.ownerUid = pc_uid;
            this.sqlString = sqlString;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = $"SELECT uid,typeId,pileNum,generateTime,equipIndex FROM items WHERE ownerUid = @ownerUid  {sqlString};";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new ItemInfo()
                    {
                        OwnerUid = ownerUid,
                        Uid = reader.GetUInt64(0),
                        TypeId = reader.GetInt32(1),
                        PileNum = reader.GetInt32(2),
                        GenerateTime = reader.GetInt32(3),
                        EquipIndexType = (EquipIndexType)reader.GetInt32(4),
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
                //conn.Close();
            }
            return true;
        }
    }
}
