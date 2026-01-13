using System;
namespace DBUtility
{
    public class QueryMaxGuildId : AbstractDBQuery
    {
        int maxUid = 0;
        public QueryMaxGuildId()
        {
        }

        override public bool Execute()
        {
            cmd.CommandText = string.Format("SELECT Max(id) FROM `guild` ;");
            cmd.CommandType = System.Data.CommandType.Text;
            try
            {
                reader = cmd.ExecuteReader();
                reader.Read();
                if (!reader.IsDBNull(0))
                {
                    maxUid = reader.GetInt32(0);
                }
            }
            catch (Exception e)
            {
                m_result = 0;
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

            m_result = maxUid;
            return true;
        }
    }



    public class QueryInsertGuildName : AbstractDBQuery
    {
        string guildName;
        long id;

        public QueryInsertGuildName(string guildName, int id)
        {
            this.guildName = guildName;
            this.id = id;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.CommandText = "INSERT INTO `guild_name` VALUES (@guildName, @id);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@guildName", guildName);
            cmd.Parameters.AddWithValue("@id", id);

            try
            {
                cmd.ExecuteNonQuery();
                m_result = 1;
            }
            catch (Exception)
            {
                m_result = -1;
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

    public class QueryCreateCuild : AbstractDBQuery
    {
        int id;
        string name;
        string signature;
        int originatorId;

        internal QueryCreateCuild(int id, string name, string signature, int originatorId)
        {
            this.id = id;
            this.name = name;
            this.signature = signature;
            this.originatorId = originatorId;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO family (`Id`, `Name`, `OriginatorId`, `Signature`, `CreatedTime`)
                                       VALUES (@id, @name, @originatorId, @signature, @createdTime) ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@originatorId", originatorId);
            cmd.Parameters.AddWithValue("@signature", signature);
            cmd.Parameters.AddWithValue("@createdTime", DateTime.Now.ToString());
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
   

    //public class QueryUpdateFamilyMember : AbstractDBQuery
    //{
    //    int uid;
    //    int fid;
    //    int title;

    //    internal QueryUpdateFamilyMember(int uid, int fid, int title)
    //    {
    //        this.uid = uid;
    //        this.fid = fid;
    //        this.title = title;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"INSERT INTO family_member (`uid`, `fid`, `title`, `joinTime`)
    //                                   VALUES (@uid, @fid, @title, @joinTime)
    //                                   ON DUPLICATE KEY UPDATE  `fid` = VALUES(fid), `title` = VALUES(title);";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        cmd.Parameters.AddWithValue("@fid", fid);
    //        cmd.Parameters.AddWithValue("@title", title);
    //        cmd.Parameters.AddWithValue("@joinTime", DateTime.Now.ToString());
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryUpdateFamilyChief : AbstractDBQuery
    //{
    //    int fid;
    //    int chiefUid;

    //    internal QueryUpdateFamilyChief(int fid, int chief_uid)
    //    {
    //        this.fid = fid;
    //        this.chiefUid = chief_uid;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"UPDATE family SET chiefUid = @chiefUid WHERE uid = @fid ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@fid", fid);
    //        cmd.Parameters.AddWithValue("@chiefUid", chiefUid);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryQuitFamily : AbstractDBQuery
    //{
    //    int uid;

    //    internal QueryQuitFamily(int uid)
    //    {
    //        this.uid = uid;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"UPDATE character_resource SET FamilyFreezeContribution = FamilyFreezeContribution + FamilyContribution, 
    //                                           FamilyContribution = 0 WHERE pc_uid  = @uid ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryRemoveFamilyMember : AbstractDBQuery
    //{
    //    int uid;

    //    internal QueryRemoveFamilyMember(int uid)
    //    {
    //        this.uid = uid;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"DELETE from family_member  WHERE uid = @uid ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryUpdateFamilyContribution : AbstractDBQuery
    //{
    //    int fid;
    //    int contribution;
    //    int weekContribution;
    //    internal QueryUpdateFamilyContribution(int fid, int contribution, int weekContribution)
    //    {
    //        this.fid = fid;
    //        this.contribution = contribution;
    //        this.weekContribution = weekContribution;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"UPDATE family SET  contribution = @contribution, week_contribution = @weekContribution WHERE uid = @fid ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@fid", fid);
    //        cmd.Parameters.AddWithValue("@contribution", contribution);
    //        cmd.Parameters.AddWithValue("@weekContribution", weekContribution);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}


    //public class QueryRemoveFamily : AbstractDBQuery
    //{
    //    int fid;

    //    internal QueryRemoveFamily(int fid)
    //    {
    //        this.fid = fid;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"DELETE FROM family WHERE uid = @fid ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@fid", fid);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }

    //        return true;
    //    }
    //}

    //public class QueryUpdateFamilyDeclaration : AbstractDBQuery
    //{
    //    int fid;
    //    string content;

    //    internal QueryUpdateFamilyDeclaration(int fid, string content)
    //    {
    //        this.fid = fid;
    //        this.content = content;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"UPDATE family SET  declaration = @content WHERE uid = @fid ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@fid", fid);
    //        cmd.Parameters.AddWithValue("@content", content);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryUpdateFamilyNotice : AbstractDBQuery
    //{
    //    int fid;
    //    string content;

    //    internal QueryUpdateFamilyNotice(int fid, string content)
    //    {
    //        this.fid = fid;
    //        this.content = content;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"UPDATE family SET notice = @content WHERE uid = @fid ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@fid", fid);
    //        cmd.Parameters.AddWithValue("@content", content);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryUpdateFamilyMemberContributed : AbstractDBQuery
    //{
    //    int uid;
    //    int contributed;

    //    internal QueryUpdateFamilyMemberContributed(int uid, int contributed)
    //    {
    //        this.uid = uid;
    //        this.contributed = contributed;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"UPDATE family_member SET contributed = @contributed WHERE uid = @uid ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        cmd.Parameters.AddWithValue("@contributed", contributed);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryReloadFamily : AbstractDBQuery
    //{
    //    int uid;
    //    public int Uid
    //    { get { return uid; } }
    //    int mainId;
    //    public string FamilyName = String.Empty;
    //    internal QueryReloadFamily(int uid, int main_id)
    //    {
    //        this.uid = uid;
    //        mainId = main_id;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"SELECT `name` FROM `family` WHERE uid = @uid AND mainId = @mainId;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);
    //        cmd.Parameters.AddWithValue("@mainId", mainId);
    //        try
    //        {
    //            reader = cmd.ExecuteReader();
    //            reader.Read();
    //            if (reader.HasRows)
    //            {
    //                FamilyName = reader.GetString(0);
    //            }
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //            if (reader != null)
    //            {
    //                reader.Close();
    //            }
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryRemoveFamilyWar : AbstractDBQuery
    //{
    //    int fid;

    //    internal QueryRemoveFamilyWar(int fid)
    //    {
    //        this.fid = fid;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"DELETE FROM family_war WHERE family_uid = @fid ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@fid", fid);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryUpdateFamilyWarMembers : AbstractDBQuery
    //{
    //    List<int> uids;
    //    int fid;
    //    internal QueryUpdateFamilyWarMembers(List<int> uids, int fid)
    //    {
    //        this.uids = uids;
    //        this.fid = fid;
    //    }

    //    public override bool Execute()
    //    {
    //        string members = string.Empty;
    //        foreach (var uid in uids)
    //        {
    //            members += uid + "|";
    //        }
    //        if (string.IsNullOrEmpty(members))
    //        {
    //            return true; 
    //        }
    //        cmd.CommandText = @"UPDATE family_war SET members = @members  WHERE family_uid  = @fid ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@members", members);
    //        cmd.Parameters.AddWithValue("@fid", fid);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryDeleteFamilyWar : AbstractDBQuery
    //{

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"DELETE FROM family_war  ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryInsertFamilyMember : AbstractDBQuery
    //{
    //    int sort;
    //    int fid;
    //    List<int> uids;

    //    internal QueryInsertFamilyMember(int sort, int fid, List<int> uids)
    //    {
    //        this.sort = sort;
    //        this.fid = fid;
    //        this.uids = uids;
    //    }

    //    public override bool Execute()
    //    {
    //        string members = string.Empty;
    //        foreach (var uid in uids)
    //        {
    //            members += uid + "|";
    //        }

    //        cmd.CommandText = @"INSERT INTO family_war (`sort`, `family_uid`, `members`)
    //                                   VALUES (@sort, @family_uid, @members)
    //                                   ON DUPLICATE KEY UPDATE   `members` = VALUES(members);";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@sort", sort);
    //        cmd.Parameters.AddWithValue("@family_uid", fid);
    //        cmd.Parameters.AddWithValue("@members", members);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryChangeFamilyName : AbstractDBQuery
    //{
    //    int fid;
    //    string newName;
    //    internal QueryChangeFamilyName(int fid, string new_name)
    //    {
    //        this.fid = fid;
    //        newName = new_name;
    //    }

    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"UPDATE family SET name = @name WHERE uid = @fid ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@fid", fid);
    //        cmd.Parameters.AddWithValue("@name", newName);
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    //public class QueryUpdateFamilyWarReward : AbstractDBQuery
    //{
    //    public override bool Execute()
    //    {
    //        cmd.CommandText = @"UPDATE game_counter SET `FamilyWarReward` = 0 WHERE `FamilyWarReward` > 0 ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        try
    //        {
    //            m_result = cmd.ExecuteNonQuery();
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = null;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}
}