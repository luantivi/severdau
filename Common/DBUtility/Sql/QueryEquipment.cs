using EnumerateUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryInsertEquipment : AbstractDBQuery
    {
        int ownerUid;
        ulong uid;
        int typeId;

        public QueryInsertEquipment(int ownerUid, ulong uid, int typeId)
        {
            this.ownerUid = ownerUid;
            this.uid = uid;
            this.typeId = typeId;
        }
    
        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO equipment (uid,ownerUid,typeId) VALUES (@uid,@ownerUid,@typeId);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@typeId", typeId);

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


    public class QueryLoadEquipment : AbstractDBQuery
    {
        private int ownerUid;
        private string sqlString;
        public List<EquipmentInfo> List = new List<EquipmentInfo>();
        private EquipmentInfo model;

        public QueryLoadEquipment(int pc_uid, string sqlString = "")
        {
            this.ownerUid = pc_uid;
            this.sqlString = sqlString;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = $"SELECT uid,typeId,equipHeroId FROM equipment WHERE ownerUid = @ownerUid  {sqlString};";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    model = new EquipmentInfo()
                    {
                        OwnerUid = ownerUid,
                        Uid = reader.GetUInt64(0),
                        TypeId = reader.GetInt32(1),
                        //Level = reader.GetInt32(2),
                        //BreakLevel = reader.GetInt32(3),
                        EquipHeroId = reader.GetInt32(2),
                        PileNum = 1,
                    };
                    List.Add(model);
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

    public class QueryUpdateEquipment : AbstractDBQuery
    {
        private EquipmentInfo Equip;//应该为装备培养数据

        public QueryUpdateEquipment(EquipmentInfo equip)
        {
            Equip = equip;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `equipment` SET equipHeroId=@equipHeroId WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", Equip.Uid);
            //cmd.Parameters.AddWithValue("@level", Equip.Level);
            //cmd.Parameters.AddWithValue("@breakLevel", Equip.BreakLevel);
            cmd.Parameters.AddWithValue("@equipHeroId", Equip.EquipHeroId);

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

    public class QueryInsertEquipSlotInfo : AbstractDBQuery
    {
        int pcUid;
        int heroId;

        public QueryInsertEquipSlotInfo(int pc_uid, int heroId)
        {
            pcUid = pc_uid;
            this.heroId = heroId;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `equip_slot` (ownerUid, heroId) VALUES (@pcUid,@heroId);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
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

    public class QueryLoadEquipmentSlot : AbstractDBQuery
    {
        private int ownerUid;

        public Dictionary<int, Dictionary<int, Slot>> hero_part_slot = new Dictionary<int, Dictionary<int, Slot>>();

        public QueryLoadEquipmentSlot(int pc_uid)
        {
            this.ownerUid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT heroId,headUid,headJewelUid,headInjection,headLevel,ringUid,ringJewelUid,ringInjection,ringLevel," +
               @"cuffUid,cuffJewelUid,cuffInjection,cuffLevel,shoeUid,shoeJewelUid,shoeInjection,shoeLevel FROM equip_slot WHERE ownerUid = @ownerUid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int index = 0;
                    Dictionary<int, Slot> part_slots = new Dictionary<int, Slot>();
                    int heroId = reader.GetInt32(index++);
                    while (index <= 16)
                    {
                        Slot slot = new Slot();
                        slot.EquipmentUid = reader.GetUInt64(index++);
                        slot.JewelUid = reader.GetUInt64(index++);
                        slot.Injection = reader.GetUInt32(index++);
                        slot.EquipLevel = reader.GetInt32(index++);
                        slot.Part = index / 4;
                        part_slots[index / 4] = slot;
                    }
                    m_result = 1;
                    hero_part_slot[heroId] = part_slots;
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

    public class QueryUpdateEquipmentIndex : AbstractDBQuery
    {
        ulong equipUid;
        int equipHeroId;

        public QueryUpdateEquipmentIndex(ulong equipUid,int equipHeroId)
        {
            this.equipUid = equipUid;
            this.equipHeroId = equipHeroId;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `equipment` SET equipHeroId=@equipHeroId WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", equipUid);
            cmd.Parameters.AddWithValue("@equipHeroId", equipHeroId);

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

    public class QueryUpdateEquipmentSlot : AbstractDBQuery
    {
        private Slot slot;
        private int heroId;
        private int ownerUid;

        public QueryUpdateEquipmentSlot(int pcUid,int heroId, Slot slot)
        {
            ownerUid = pcUid;
            this.heroId = heroId;
            this.slot = slot;
        }

        public override bool Execute()
        {
            switch (slot.Part)
            {
                case 1:
                    cmd.CommandText = @"UPDATE `equip_slot` SET headUid=@uid,headJewelUid=@jewelUid,headInjection=@injection,headLevel=@level WHERE ownerUid=@ownerUid and heroId=@heroId;";
                    break;
                case 2:
                    cmd.CommandText = @"UPDATE `equip_slot` SET ringUid=@uid,ringJewelUid=@jewelUid,ringInjection=@injection,ringLevel=@level WHERE ownerUid=@ownerUid and heroId=@heroId;";
                    break;
                case 3:
                    cmd.CommandText = @"UPDATE `equip_slot` SET cuffUid=@uid,cuffJewelUid=@jewelUid,cuffInjection=@injection,cuffLevel=@level WHERE ownerUid=@ownerUid and heroId=@heroId;";
                    break;
                case 4:
                    cmd.CommandText = @"UPDATE `equip_slot` SET shoeUid=@uid,shoeJewelUid=@jewelUid,shoeInjection=@injection,shoeLevel=@level WHERE ownerUid=@ownerUid and heroId=@heroId;";
                    break;
                default:
                    cmd.CommandText = @"select 1;";
                    Logger.Log.Warn($"player {ownerUid} update hero {heroId} slot with uid {slot.EquipmentUid} jewel {slot.JewelUid} level {slot.EquipLevel} injection {slot.Injection}");
                    break;
            }

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@uid", slot.EquipmentUid);
            cmd.Parameters.AddWithValue("@jewelUid", slot.JewelUid);
            cmd.Parameters.AddWithValue("@injection", slot.Injection);
            cmd.Parameters.AddWithValue("@level", slot.EquipLevel);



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

    public class QueryBatchUpdateEquipmentIndex : AbstractDBQuery
    {
        private List<EquipmentInfo> equipList = new List<EquipmentInfo>();

        public QueryBatchUpdateEquipmentIndex(List<EquipmentInfo> equipList)
        {
            if (equipList != null)
            {
                this.equipList = equipList;
            }
        }

        public override bool Execute()
        {
            if (equipList.Count == 0)
            {
                return false;
            }
            //cmd.CommandText = @"UPDATE `equipment` SET equipHeroId=@equipHeroId WHERE uid=@uid;";
            string sqlString = "UPDATE `equipment` SET equipHeroId = CASE uid";
            for (int i = 0; i < equipList.Count; i++)
            {
                sqlString += string.Format($" WHEN {equipList[i].Uid} THEN {equipList[i].EquipHeroId}");
            }
            sqlString += " END WHERE uid IN(";
            for (int i = 0; i < equipList.Count; i++)
            {
                if (i == equipList.Count - 1)
                {
                    sqlString += string.Format($"{equipList[i].Uid});");
                }
                else
                {
                    sqlString += string.Format($"{equipList[i].Uid},");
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
