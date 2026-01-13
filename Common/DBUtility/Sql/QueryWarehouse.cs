using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryInsertWarehouseSoulRing : AbstractDBQuery
    {
        int pcUid;
        ulong warehouseUid;
        int getTime;
        string rewards, param;
        public QueryInsertWarehouseSoulRing(int pcUid, ulong warehouseUid, int getTime, string rewards, string param = "")
        {
            this.pcUid = pcUid;
            this.warehouseUid = warehouseUid;
            this.getTime = getTime;
            this.rewards = rewards;
            this.param = param;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `warehouse_soulring` (uid, ownerUid, getTime, rewards, param) VALUES (@warehouseUid,@pcUid,@getTime,@rewards,@param);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@warehouseUid", warehouseUid);
            cmd.Parameters.AddWithValue("@getTime", getTime);
            cmd.Parameters.AddWithValue("@rewards", rewards);
            cmd.Parameters.AddWithValue("@param", param);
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

    public class QueryLoadWarehouseSoulRing : AbstractDBQuery
    {
        private int pcUid, selectCount;
        public List<WarehouseItem> List = new List<WarehouseItem>();

        public QueryLoadWarehouseSoulRing(int pcUid, WareHouseModel model)
        {
            this.pcUid = pcUid;
            if (model != null)
            {
                selectCount = model.StoreLimit;
            }
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `uid`, `getTime`, `rewards`, `param` FROM `warehouse_soulring` WHERE ownerUid = @ownerUid AND getState = 0 ORDER BY `getTime` DESC LIMIT @selectCount;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", pcUid);
            cmd.Parameters.AddWithValue("@selectCount", selectCount);

            try
            {
                reader = cmd.ExecuteReader();

                WarehouseItem item;
                while (reader.Read())
                {
                    item = new WarehouseItem();
                    item.Uid = reader.GetUInt64(0);
                    item.GetTime = reader.GetInt32(1);
                    item.Rewards = reader.GetString(2);
                    item.Param = reader.GetString(3);
                    List.Add(item);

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

    public class QueryUpdateWrehouseSoulRingGetState : AbstractDBQuery
    {
        private List<ulong> updateList = new List<ulong>();
        public QueryUpdateWrehouseSoulRingGetState(List<ulong> updateList)
        {
            if (updateList != null)
            {
                this.updateList = updateList;
            }
        }

        public override bool Execute()
        {
            if (updateList.Count == 0)
            {
                return false;
            }
            string sqlString = @"UPDATE `warehouse_soulring` SET getState = 1 WHERE uid IN (";
            for (int i = 0; i < updateList.Count; i++)
            {
                if (i == updateList.Count - 1)
                {
                    sqlString += updateList[i] + ");";
                }
                else
                {
                    sqlString += updateList[i] + ",";
                }
            }

            cmd.CommandText = sqlString;
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                m_result = 1;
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

    public class QueryDeleteWarehouseSoulRing : AbstractDBQuery
    {
        private List<ulong> removeList = new List<ulong>();

        public QueryDeleteWarehouseSoulRing(List<ulong> removeList)
        {
            if (removeList != null)
            {
                this.removeList = removeList;
            }
        }

        public override bool Execute()
        {
            if (removeList.Count == 0)
            {
                return false;
            }
            string sqlString = @"DELETE FROM `warehouse_soulring` WHERE uid IN (";

            for (int i = 0; i < removeList.Count; i++)
            {
                if (i == removeList.Count - 1)
                {
                    sqlString += removeList[i] + ");";
                }
                else
                {
                    sqlString += removeList[i] + ",";
                }
            }

            cmd.CommandText = sqlString;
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
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }
}
