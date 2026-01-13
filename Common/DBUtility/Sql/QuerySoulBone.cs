using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryInsertSoulBone : AbstractDBQuery
    {
        private SoulBone soulBone;

        public QueryInsertSoulBone(SoulBone bone)
        {
            soulBone = bone;
        }
        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `soul_bone` (uid,ownerUid,typeId,equipHeroId,animalType,partType,quality,prefix,mainNatureValue,mainNatureType,additionType1,additionValue1,additionType2,additionValue2,additionType3,additionValue3,specId1,specId2,specId3,specId4)"
                + @" VALUES (@uid,@ownerUid,@typeId,@equipHeroId,@animalType,@partType,@quality,@prefix,@mainNatureValue,@mainNatureType,@additionType1,@additionValue1,@additionType2,@additionValue2,@additionType3,@additionValue3,@specId1,@specId2,@specId3,@specId4);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", soulBone.OwnerId);
            cmd.Parameters.AddWithValue("@uid", soulBone.Uid);
            cmd.Parameters.AddWithValue("@typeId", soulBone.TypeId);
            cmd.Parameters.AddWithValue("@equipHeroId", soulBone.EquipedHeroId);
            cmd.Parameters.AddWithValue("@animalType", soulBone.AnimalType);
            cmd.Parameters.AddWithValue("@partType", soulBone.PartType);
            cmd.Parameters.AddWithValue("@quality", soulBone.Quality);
            cmd.Parameters.AddWithValue("@prefix", soulBone.Prefix);
            cmd.Parameters.AddWithValue("@mainNatureValue", soulBone.MainNatureValue);
            cmd.Parameters.AddWithValue("@mainNatureType", soulBone.MainNatureType);
            cmd.Parameters.AddWithValue("@additionType1", soulBone.AdditionType1);
            cmd.Parameters.AddWithValue("@additionValue1", soulBone.AdditionValue1);
            cmd.Parameters.AddWithValue("@additionType2", soulBone.AdditionType2);
            cmd.Parameters.AddWithValue("@additionValue2", soulBone.AdditionValue2);
            cmd.Parameters.AddWithValue("@additionType3", soulBone.AdditionType3);
            cmd.Parameters.AddWithValue("@additionValue3", soulBone.AdditionValue3);
            cmd.Parameters.AddWithValue("@specId1", soulBone.SpecId1);
            cmd.Parameters.AddWithValue("@specId2", soulBone.SpecId2);
            cmd.Parameters.AddWithValue("@specId3", soulBone.SpecId3);
            cmd.Parameters.AddWithValue("@specId4", soulBone.SpecId4);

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

    public class QueryLoadSoulBone : AbstractDBQuery
    {
        private int ownerUid;
        private string sqlString;
        public List<SoulBone> List = new List<SoulBone>();
        private SoulBone Model;

        public QueryLoadSoulBone(int pc_uid, string sqlString = "")
        {
            this.ownerUid = pc_uid;
            this.sqlString = sqlString;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = $"SELECT uid,equipHeroId,animalType,partType,quality,prefix,mainNatureValue,mainNatureType,additionType1,additionValue1,additionType2,additionValue2,additionType3,additionValue3,typeId,specId1,specId2,specId3,specId4 from `soul_bone` WHERE ownerUid = @ownerUid {sqlString};";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new SoulBone();
                    Model.Uid = reader.GetUInt64(0);
                    Model.EquipedHeroId = reader.GetInt32(1);
                    Model.AnimalType = reader.GetInt32(2);
                    Model.PartType = reader.GetInt32(3);
                    Model.Quality = reader.GetInt32(4);
                    Model.Prefix = reader.GetInt32(5);
                    Model.MainNatureValue = reader.GetInt32(6);
                    Model.MainNatureType = reader.GetInt32(7);
                    Model.AdditionType1 = reader.GetInt32(8);
                    Model.AdditionValue1 = reader.GetInt32(9);
                    Model.AdditionType2 = reader.GetInt32(10);
                    Model.AdditionValue2 = reader.GetInt32(11);
                    Model.AdditionType3 = reader.GetInt32(12);
                    Model.AdditionValue3 = reader.GetInt32(13);
                    Model.TypeId = reader.GetInt32(14);
                    Model.SpecId1 = reader.GetInt32(15);
                    Model.SpecId2 = reader.GetInt32(16);
                    Model.SpecId3 = reader.GetInt32(17);
                    Model.SpecId4 = reader.GetInt32(18);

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

    public class QueryUpdateSoulBoneIndex : AbstractDBQuery
    {
        public SoulBone Bone;

        public QueryUpdateSoulBoneIndex(SoulBone bone)
        {
            Bone = bone;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `soul_bone` SET equipHeroId=@equipHeroId WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", Bone.Uid);
            cmd.Parameters.AddWithValue("@equipHeroId", Bone.EquipedHeroId);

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

    public class QueryUpdateSoulBoneSpecId : AbstractDBQuery
    {
        private SoulBone Bone;

        public QueryUpdateSoulBoneSpecId(SoulBone bone)
        {
            Bone = bone;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `soul_bone` SET specId1=@specId1,specId2=@specId2,specId3=@specId3,specId4=@specId4 WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", Bone.Uid);
            cmd.Parameters.AddWithValue("@specId1", Bone.SpecId1);
            cmd.Parameters.AddWithValue("@specId2", Bone.SpecId2);
            cmd.Parameters.AddWithValue("@specId3", Bone.SpecId3);
            cmd.Parameters.AddWithValue("@specId4", Bone.SpecId4);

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

    public class QueryBatchUpdateSoulBoneInfo : AbstractDBQuery
    {      
        private List<SoulBone> boneList = new List<SoulBone>();

        public QueryBatchUpdateSoulBoneInfo(List<SoulBone> boneList)
        {
            if (boneList != null)
            {
                this.boneList = boneList;
            }
        }

        public override bool Execute()
        {
            if (boneList.Count == 0)
            {
                return false;
            }
            //cmd.CommandText = @"UPDATE `soul_bone` SET equipHeroId=@equipHeroId,specId1=@specId1,specId2=@specId2,specId3=@specId3,specId4=@specId4 WHERE uid=@uid;";
            string sqlString = "UPDATE `soul_bone` SET equipHeroId = CASE uid";
            for (int i = 0; i < boneList.Count; i++)
            {
                sqlString += string.Format($" WHEN {boneList[i].Uid} THEN {boneList[i].EquipedHeroId}");
            }
            sqlString += " END, specId1 = CASE uid";
            for (int i = 0; i < boneList.Count; i++)
            {
                sqlString += string.Format($" WHEN {boneList[i].Uid} THEN {boneList[i].SpecId1}");
            }
            sqlString += " END, specId2 = CASE uid";
            for (int i = 0; i < boneList.Count; i++)
            {
                sqlString += string.Format($" WHEN {boneList[i].Uid} THEN {boneList[i].SpecId2}");
            }
            sqlString += " END, specId3 = CASE uid";
            for (int i = 0; i < boneList.Count; i++)
            {
                sqlString += string.Format($" WHEN {boneList[i].Uid} THEN {boneList[i].SpecId3}");
            }
            sqlString += " END, specId4 = CASE uid";
            for (int i = 0; i < boneList.Count; i++)
            {
                sqlString += string.Format($" WHEN {boneList[i].Uid} THEN {boneList[i].SpecId4}");
            }
            sqlString += " END WHERE uid IN(";
            for (int i = 0; i < boneList.Count; i++)
            {
                if (i == boneList.Count - 1)
                {
                    sqlString += string.Format($"{boneList[i].Uid});");
                }
                else
                {
                    sqlString += string.Format($"{boneList[i].Uid},");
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
