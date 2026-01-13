using System;
using System.Collections.Generic;
using ServerModels;

namespace DBUtility
{
    public class QueryInsertHiddenWeapon : AbstractDBQuery
    {
        int ownerUid;
        ulong uid;
        int typeId;

        public QueryInsertHiddenWeapon(int ownerUid, ulong uid, int typeId)
        {
            this.ownerUid = ownerUid;
            this.uid = uid;
            this.typeId = typeId;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO hidden_weapon (uid,ownerUid,typeId) VALUES (@uid,@ownerUid,@typeId);";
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
            return true;
        }
    }


    public class QueryLoadHiddenWeapon: AbstractDBQuery
    {
        private int uid;
        public List<HiddenWeaponDbInfo> WeaponList = new List<HiddenWeaponDbInfo>();
        private string sqlString;

        public QueryLoadHiddenWeapon(int uid, string sqlString = "")
        {
            this.uid = uid;
            this.sqlString = sqlString;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = $"SELECT uid,typeId,equipHeroId,star,level,needStar,wash FROM hidden_weapon WHERE ownerUid = @ownerUid {sqlString};";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    HiddenWeaponDbInfo model = new HiddenWeaponDbInfo()
                    {
                        OwnerUid = uid,
                        Uid = reader.GetUInt64(0),
                        TypeId = reader.GetInt32(1),
                        EquipHeroId = reader.GetInt32(2),
                        Star = reader.GetInt32(3),
                        Level = reader.GetInt32(4),
                        NeedStar = reader.GetBoolean(5),
                        PileNum = 1,
                    };

                    model.WashList = reader.GetString(6).ToList('|');
                    WeaponList.Add(model);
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

    public class QueryUpdateHiddenWeaponIndex : AbstractDBQuery
    {
        private HiddenWeaponDbInfo info;

        public QueryUpdateHiddenWeaponIndex(HiddenWeaponDbInfo info)
        {
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `hidden_weapon` SET equipHeroId=@equipHeroId,star=@star,level=@level,needStar=@needStar,wash=@wash WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", info.Uid);
            cmd.Parameters.AddWithValue("@equipHeroId", info.EquipHeroId);
            cmd.Parameters.AddWithValue("@star", info.Star);
            cmd.Parameters.AddWithValue("@level", info.Level);
            cmd.Parameters.AddWithValue("@needStar", info.NeedStar);
            cmd.Parameters.AddWithValue("@wash", info.WashList.ToString("|"));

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
}
