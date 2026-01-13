using EnumerateUtility;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadPet : AbstractDBQuery
    {
        private int uid;
        private List<PetInfo> petList = new List<PetInfo>();
        public List<PetInfo> PetList
        { get { return petList; } }

        public QueryLoadPet(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            this.cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT petUid, petId, aptitude, level, breakLevel, summonState, inbornSkillsLevel, passiveSkills, shape, satiety, lastFeedTime, satietyUpdateTime, satietyProtectFlag FROM `pet` WHERE ownerUid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = this.cmd.ExecuteReader();
                while (reader.Read())
                {
                    PetInfo info = new PetInfo(reader.GetUInt64(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3), reader.GetInt32(4), reader.GetInt32(5), reader.GetString(6).ToDictionary('|', ':'), reader.GetString(7).ToDictionary('|', ':'), reader.GetFloat(8), reader.GetInt32(9), reader.GetInt32(10), reader.GetInt32(11), reader.GetBoolean(12));
                    petList.Add(info);
                }
                m_result = 1;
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

    public class QueryUpdatePetSummonState : AbstractDBQuery
    {
        ulong petUid;
        int summonState;

        public QueryUpdatePetSummonState(ulong petUid, bool summonState)
        {
            this.petUid = petUid;
            this.summonState = summonState ? 1 : 0;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE pet SET summonState=@summonState WHERE petUid=@petUid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@petUid", petUid);
            cmd.Parameters.AddWithValue("@summonState", summonState);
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

     public class QueryInsertPetInfo : AbstractDBQuery
    {
        int ownerUid, petId, aptitude, level, breakLevel, satiety, lastFeedTime;
        float shape;
        ulong petUid;
        Dictionary<int, int> inbornSkillsLevel = new Dictionary<int, int>();
        Dictionary<int, int> passiveSkills = new Dictionary<int, int>();

        public QueryInsertPetInfo(int ownerUid, PetInfo pet)
        {
            this.ownerUid = ownerUid;
            petUid = pet.PetUid;
            petId = pet.PetId;
            aptitude = pet.Aptitude;
            level = pet.Level;
            breakLevel = pet.BreakLevel;
            if (pet.InbornSkillsLevel != null)
            {
                inbornSkillsLevel = pet.InbornSkillsLevel;
            }
            if (pet.PassiveSkills != null)
            {
                passiveSkills = pet.PassiveSkills;
            }
            shape = pet.Shape;
            satiety = pet.Satiety;
            lastFeedTime = pet.LastFeedTime;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO pet (petUid, ownerUid, petId, aptitude, level, breakLevel, inbornSkillsLevel, passiveSkills, shape, satiety, lastFeedTime) VALUES (@petUid, @ownerUid, @petId, @aptitude, @level, @breakLevel,@inbornSkillsLevel,@passiveSkills,@shape,@satiety,@lastFeedTime);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@petUid", petUid);
            cmd.Parameters.AddWithValue("@petId", petId);
            cmd.Parameters.AddWithValue("@aptitude", aptitude);
            cmd.Parameters.AddWithValue("@level", level);
            cmd.Parameters.AddWithValue("@breakLevel", breakLevel);
            cmd.Parameters.AddWithValue("@inbornSkillsLevel", inbornSkillsLevel.ToString("|", ":"));
            cmd.Parameters.AddWithValue("@passiveSkills", passiveSkills.ToString("|", ":"));
            cmd.Parameters.AddWithValue("@shape", shape);
            cmd.Parameters.AddWithValue("@satiety", satiety);
            cmd.Parameters.AddWithValue("@lastFeedTime", lastFeedTime);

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

    public class QueryDeletePetsInfo : AbstractDBQuery
    {
        private List<PetInfo> removeList = new List<PetInfo>();

        public QueryDeletePetsInfo(List<PetInfo> removeList)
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
            string sqlString = @"DELETE FROM `pet` WHERE petUid IN (";

            for (int i = 0; i < removeList.Count; i++)
            {
                if (i == removeList.Count - 1)
                {
                    sqlString += removeList[i].PetUid + ");";
                }
                else
                {
                    sqlString += removeList[i].PetUid + ",";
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

    public class QueryUpdatePetInfo : AbstractDBQuery
    {
        private PetInfo pet;
        public QueryUpdatePetInfo(PetInfo pet)
        {
            this.pet = pet;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `pet` SET aptitude = @aptitude, level = @level, breakLevel = @breakLevel, inbornSkillsLevel = @inbornSkillsLevel, passiveSkills = @passiveSkills WHERE petUid=@petUid;";

            cmd.Parameters.AddWithValue("@petUid", pet.PetUid);
            cmd.Parameters.AddWithValue("@aptitude", pet.Aptitude);
            cmd.Parameters.AddWithValue("@level", pet.Level);
            cmd.Parameters.AddWithValue("@breakLevel", pet.BreakLevel);
            cmd.Parameters.AddWithValue("@inbornSkillsLevel", pet.InbornSkillsLevel.ToString("|", ":"));
            cmd.Parameters.AddWithValue("@passiveSkills", pet.PassiveSkills.ToString("|", ":"));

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

    public class QueryUpdatePetPassiveSkill : AbstractDBQuery
    {
        private ulong petUid;
        private Dictionary<int, int> passiveSkills = new Dictionary<int, int>();
        public QueryUpdatePetPassiveSkill(ulong petUid, Dictionary<int, int> passiveSkills)
        {
            this.petUid = petUid;
            if (passiveSkills != null)
            {
                this.passiveSkills = passiveSkills;
            }
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `pet` SET passiveSkills = @passiveSkills WHERE petUid=@petUid;";

            cmd.Parameters.AddWithValue("@petUid", petUid);
            cmd.Parameters.AddWithValue("@passiveSkills", passiveSkills.ToString("|", ":"));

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

    public class QueryBatchUpdatePetInfo : AbstractDBQuery
    {
        List<PetInfo> petList = new List<PetInfo>();

        public QueryBatchUpdatePetInfo(List<PetInfo> petList)
        {
            if (petList != null)
            {
                this.petList = petList;
            }
        }

        public override bool Execute()
        {
            if (petList.Count == 0)
            {
                return false;
            }
            //cmd.CommandText = string.Format(@"UPDATE pet SET breakLevel=@breakLevel,inbornSkillsLevel=@inbornSkillsLevel,passiveSkills=@passiveSkills WHERE petUid=@petUid;");    
            string sqlString = "UPDATE pet SET breakLevel = CASE petUid";
            for (int i = 0; i < petList.Count; i++)
            {
                sqlString += string.Format($" WHEN {petList[i].PetUid} THEN {petList[i].BreakLevel}");
            }
            sqlString += " END, inbornSkillsLevel = CASE petUid";
            for (int i = 0; i < petList.Count; i++)
            {
                sqlString += string.Format($" WHEN {petList[i].PetUid} THEN {"'" + petList[i].InbornSkillsLevel.ToString("|", ":") + "'"}");
            }
            sqlString += " END, passiveSkills = CASE petUid";
            for (int i = 0; i < petList.Count; i++)
            {
                sqlString += string.Format($" WHEN {petList[i].PetUid} THEN {"'" + petList[i].PassiveSkills.ToString("|", ":") + "'"}");
            }
            sqlString += " END WHERE petUid IN(";
            for (int i = 0; i < petList.Count; i++)
            {
                if (i == petList.Count - 1)
                {
                    sqlString += string.Format($"{petList[i].PetUid});");
                }
                else
                {
                    sqlString += string.Format($"{petList[i].PetUid},");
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

    public class QueryUpdatePetFeedInfo : AbstractDBQuery
    {
        private ulong petUid;
        private float shape;
        private int satiety, lastFeedTime, satietyUpdateTime;
        private bool satietyProtectFlag;
        public QueryUpdatePetFeedInfo(ulong petUid, float shape, int satiety, int lastFeedTime, int satietyUpdateTime, bool satietyProtectFlag)
        {
            this.petUid = petUid;
            this.shape = shape;
            this.satiety = satiety;
            this.lastFeedTime = lastFeedTime;
            this.satietyUpdateTime = satietyUpdateTime;
            this.satietyProtectFlag = satietyProtectFlag;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `pet` SET shape = @shape, satiety = @satiety, lastFeedTime = @lastFeedTime, satietyUpdateTime = @satietyUpdateTime, satietyProtectFlag = @satietyProtectFlag WHERE petUid=@petUid;";

            cmd.Parameters.AddWithValue("@petUid", petUid);
            cmd.Parameters.AddWithValue("@shape", shape);
            cmd.Parameters.AddWithValue("@satiety", satiety);
            cmd.Parameters.AddWithValue("@lastFeedTime", lastFeedTime);
            cmd.Parameters.AddWithValue("@satietyUpdateTime", satietyUpdateTime);
            cmd.Parameters.AddWithValue("@satietyProtectFlag", satietyProtectFlag);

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

    #region 宠物蛋
    public class QueryLoadPetEggs : AbstractDBQuery
    {
        private int ownerUid;
        private List<PetEggItem> petEggList= new List<PetEggItem>();
        public List<PetEggItem> PetEggList
        { get { return petEggList; } }

        public QueryLoadPetEggs(int ownerUid)
        {
            this.ownerUid = ownerUid;
        }

        public override bool Execute()
        {
            m_result = 0;
            this.cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT uid, id, hatchStartTime FROM `pet_egg` WHERE ownerUid = @ownerUid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);

            try
            {
                reader = this.cmd.ExecuteReader();
                while (reader.Read())
                {
                    PetEggItem item = new PetEggItem(reader.GetUInt64(0), reader.GetInt32(1), reader.GetInt32(2));
                    petEggList.Add(item);
                }
                m_result = 1;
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

    public class QueryInsertPetEggItem : AbstractDBQuery
    {
        int ownerUid;
        ulong uid;
        int id;

        public QueryInsertPetEggItem(int ownerUid, ulong uid, int id)
        {
            this.ownerUid = ownerUid;
            this.uid = uid;
            this.id = id;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO pet_egg (uid, ownerUid, id) VALUES (@uid, @ownerUid, @id);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@id", id);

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

    public class QueryUpdatePetEggItem : AbstractDBQuery
    {      
        ulong uid;
        int hatchStartTime;

        public QueryUpdatePetEggItem(ulong uid, int hatchStartTime)
        {
            this.uid = uid;
            this.hatchStartTime = hatchStartTime;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `pet_egg` SET hatchStartTime=@hatchStartTime WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@hatchStartTime", hatchStartTime);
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

    public class QueryDeltePetEggItem : AbstractDBQuery
    {      
        ulong uid;

        public QueryDeltePetEggItem(ulong uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"DELETE FROM `pet_egg` WHERE uid=@uid;";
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
    #endregion

    #region 宠物副本阵容
     public class QueryLoadPetDungeonQueue : AbstractDBQuery
    {
        private int uid;
        private Dictionary<DungeonQueueType, List<ulong>> dungeonQueues = new Dictionary<DungeonQueueType, List<ulong>>();
        public Dictionary<DungeonQueueType, List<ulong>> DungeonQueues
        { get { return dungeonQueues; } }

        public QueryLoadPetDungeonQueue(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            this.cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT queueType, queue1Pet, queue2Pet, queue3Pet FROM `pet_dungeon_queue` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = this.cmd.ExecuteReader();
                while (reader.Read())
                {
                    int queueNum = reader.GetInt32(0);
                    ulong queue1Pet = reader.GetUInt64(1);
                    ulong queue2Pet = reader.GetUInt64(2);
                    ulong queue3Pet = reader.GetUInt64(3);
                    dungeonQueues.Add((DungeonQueueType)queueNum, new List<ulong>() { queue1Pet, queue2Pet, queue3Pet });
                }
                m_result = 1;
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

    public class QueryInsertPetDungeonQueueInfo : AbstractDBQuery
    {
        int ownerUid, queueType;
        ulong queue1Pet, queue2Pet, queue3Pet;

        public QueryInsertPetDungeonQueueInfo(int ownerUid, int queueType, int queueNum, ulong petUid)
        {
            this.ownerUid = ownerUid;
            this.queueType = queueType;
            switch (queueNum)
            {
                case 1:
                    queue1Pet = petUid;
                    break;
                case 2:
                    queue2Pet = petUid;
                    break;
                case 3:
                    queue3Pet = petUid;
                    break;
                default:
                    break;
            }
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO pet_dungeon_queue (uid, queueType, queue1Pet, queue2Pet, queue3Pet) VALUES (@uid, @queueType, @queue1Pet, @queue2Pet, @queue3Pet);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", ownerUid);
            cmd.Parameters.AddWithValue("@queueType", queueType);
            cmd.Parameters.AddWithValue("@queue1Pet", queue1Pet);
            cmd.Parameters.AddWithValue("@queue2Pet", queue2Pet);
            cmd.Parameters.AddWithValue("@queue3Pet", queue3Pet);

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

    public class QueryUpdatePetDungeonQueueInfo : AbstractDBQuery
    {
        private ulong petUid;
        private int uid, queueType, queueNum;
        public QueryUpdatePetDungeonQueueInfo(int uid, int queueType, int queueNum, ulong petUid)
        {
            this.uid = uid;
            this.queueType = queueType;
            this.queueNum = queueNum;
            this.petUid = petUid;
        }

        public override bool Execute()
        {
            string sql = string.Empty;
            switch (queueNum)
            {
                case 1:
                    sql = @"UPDATE `pet_dungeon_queue` SET queue1Pet = @petUid WHERE uid=@uid AND queueType=@queueType;";
                    break;
                case 2:
                    sql = @"UPDATE `pet_dungeon_queue` SET queue2Pet = @petUid WHERE uid=@uid AND queueType=@queueType;";
                    break;
                case 3:
                    sql = @"UPDATE `pet_dungeon_queue` SET queue3Pet = @petUid WHERE uid=@uid AND queueType=@queueType;";
                    break;
                default:
                    break;
            }
            if (string.IsNullOrEmpty(sql))
            {
                return false;
            }
            cmd.CommandText = sql;

            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@queueType", queueType);
            cmd.Parameters.AddWithValue("@petUid", petUid);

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
    #endregion
}
