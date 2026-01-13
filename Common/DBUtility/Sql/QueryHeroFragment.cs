using ServerModels;
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace DBUtility
{
    public class QueryInsertHeroFragment : AbstractDBQuery
    {
        int ownerUid;
        ulong uid;
        int typeId;
        int pileNum;

        public QueryInsertHeroFragment(int ownerUid, ulong uid, int typeId, int pileNum)
        {
            this.ownerUid = ownerUid;
            this.uid = uid;
            this.typeId = typeId;
            this.pileNum = pileNum;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `items_herofragment` (uid,ownerUid,typeId,pileNum) VALUES (@uid,@ownerUid,@typeId,@pileNum);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@typeId", typeId);
            cmd.Parameters.AddWithValue("@pileNum", pileNum);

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


    public class QueryUpdateHeroFragmentCount : AbstractDBQuery
    {
        ulong uid;
        int pileNum;

        public QueryUpdateHeroFragmentCount(ulong uid, int pileNum)
        {
            this.uid = uid;
            this.pileNum = pileNum;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `items_herofragment` SET pileNum=@pileNum WHERE uid=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@pileNum", pileNum);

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

    public class QueryRemoveHeroFragment : AbstractDBQuery
    {
        ulong uid;

        public QueryRemoveHeroFragment(ulong uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = "DELETE FROM `items_herofragment` WHERE uid=@uid;";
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

    public class QueryLoadHeroFragment : AbstractDBQuery
    {
        private int ownerUid;
        //private string tableName;

        public List<HeroFragmentInfo> List = new List<HeroFragmentInfo>();
        private HeroFragmentInfo Model;

        public QueryLoadHeroFragment(int pc_uid)
        {
            this.ownerUid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            this.cmd.Parameters.Clear();

            this.cmd.CommandText = "SELECT uid,typeId,pileNum FROM `items_herofragment` WHERE ownerUid = @ownerUid ;";
            this.cmd.CommandType = System.Data.CommandType.Text;
            this.cmd.Parameters.AddWithValue("@ownerUid", ownerUid);

            try
            {
                reader = this.cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new HeroFragmentInfo()
                    {
                        OwnerUid = ownerUid,
                        Uid = reader.GetUInt64(0),
                        TypeId = reader.GetInt32(1),
                        PileNum = reader.GetInt32(2),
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
