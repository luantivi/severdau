using EnumerateUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryInsertSoulRing : AbstractDBQuery
    {
        SoulRingInfo soulRingInfo;

        public QueryInsertSoulRing(SoulRingInfo soulRingInfo)
        {
            this.soulRingInfo = soulRingInfo;
        }
    
        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO soul_ring (uid,ownerUid,typeId,year,level,equipHeroId,absorbState,position,element) 
                                                VALUES (@uid,@ownerUid,@typeId,@year,@level,@equipHeroId,@absorbState,@position,@element);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", soulRingInfo.OwnerUid);
            cmd.Parameters.AddWithValue("@uid", soulRingInfo.Uid);
            cmd.Parameters.AddWithValue("@typeId", soulRingInfo.TypeId);
            cmd.Parameters.AddWithValue("@year", soulRingInfo.Year);
            cmd.Parameters.AddWithValue("@level", soulRingInfo.Level);
            cmd.Parameters.AddWithValue("@equipHeroId", soulRingInfo.EquipHeroId);
            cmd.Parameters.AddWithValue("@absorbState", soulRingInfo.AbsorbState);
            cmd.Parameters.AddWithValue("@position", soulRingInfo.Position);
            cmd.Parameters.AddWithValue("@element", soulRingInfo.Element);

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

    public class QueryUpdateSoulRing : AbstractDBQuery
    {
        SoulRingInfo soulRingInfo;

        public QueryUpdateSoulRing(SoulRingInfo soulRingInfo)
        {
            this.soulRingInfo = soulRingInfo;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE soul_ring SET level=@level,equipHeroId=@equipHeroId,absorbState=@absorbState,
                     position=@position,element=@element WHERE uid=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", soulRingInfo.Uid);
            cmd.Parameters.AddWithValue("@level", soulRingInfo.Level);
            cmd.Parameters.AddWithValue("@equipHeroId", soulRingInfo.EquipHeroId);
            cmd.Parameters.AddWithValue("@absorbState", soulRingInfo.AbsorbState);
            cmd.Parameters.AddWithValue("@position", soulRingInfo.Position);
            cmd.Parameters.AddWithValue("@element", soulRingInfo.Element);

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


    public class QueryLoadSoulRing : AbstractDBQuery
    {
        private int ownerUid;
        private string sqlString;
        public List<SoulRingInfo> List = new List<SoulRingInfo>();
        private SoulRingInfo model;

        public QueryLoadSoulRing(int pc_uid, string sqlString = "")
        {
            this.ownerUid = pc_uid;
            this.sqlString = sqlString;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = $"SELECT uid,typeId,year,level,equipHeroId,absorbState,position,element FROM soul_ring WHERE ownerUid = @ownerUid {sqlString};";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    model = new SoulRingInfo()
                    {
                        OwnerUid = ownerUid,
                        Uid = reader.GetUInt64(0),
                        TypeId = reader.GetInt32(1),
                        Year = reader.GetInt32(2),
                        Level = reader.GetInt32(3),
                        EquipHeroId = reader.GetInt32(4),
                        AbsorbState = reader.GetInt32(5),
                        Position = reader.GetInt32(6),
                        Element =  reader.GetInt32(7),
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

      public class QueryBatchUpdateSoulRing : AbstractDBQuery
    {
        List<SoulRingInfo> ringInfoList = new List<SoulRingInfo>();

        public QueryBatchUpdateSoulRing(List<SoulRingInfo> ringInfoList)
        {
            if (ringInfoList != null)
            {
                this.ringInfoList = ringInfoList;
            }
        }

        public override bool Execute()
        {
            if (ringInfoList.Count == 0)
            {
                return false;
            }
            //cmd.CommandText = string.Format(@"UPDATE soul_ring SET level=@level,equipHeroId=@equipHeroId,absorbState=@absorbState,
            //         position=@position,element=@element WHERE uid=@uid;");    
            string sqlString = "UPDATE soul_ring SET level = CASE uid";
            for (int i = 0; i < ringInfoList.Count; i++)
            {
                sqlString += string.Format($" WHEN {ringInfoList[i].Uid} THEN {ringInfoList[i].Level}");
            }
            sqlString += " END, equipHeroId = CASE uid";
            for (int i = 0; i < ringInfoList.Count; i++)
            {
                sqlString += string.Format($" WHEN {ringInfoList[i].Uid} THEN {ringInfoList[i].EquipHeroId}");
            }
            sqlString += " END, absorbState = CASE uid";
            for (int i = 0; i < ringInfoList.Count; i++)
            {
                sqlString += string.Format($" WHEN {ringInfoList[i].Uid} THEN {ringInfoList[i].AbsorbState}");
            }
            sqlString += " END, position = CASE uid";
            for (int i = 0; i < ringInfoList.Count; i++)
            {
                sqlString += string.Format($" WHEN {ringInfoList[i].Uid} THEN {ringInfoList[i].Position}");
            }
            sqlString += " END, element = CASE uid";
            for (int i = 0; i < ringInfoList.Count; i++)
            {
                sqlString += string.Format($" WHEN {ringInfoList[i].Uid} THEN {ringInfoList[i].Element}");
            }
            sqlString += " END WHERE uid IN(";
            for (int i = 0; i < ringInfoList.Count; i++)
            {
                if (i== ringInfoList.Count -1)
                {
                    sqlString += string.Format($"{ringInfoList[i].Uid});");
                }
                else
                {
                    sqlString += string.Format($"{ringInfoList[i].Uid},");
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
