using ServerModels;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryLoadHuntingIntrude : AbstractDBQuery
    {
        private int uid;
        public List<HuntingIntrudeInfo> huntingIntrudeInfos = new List<HuntingIntrudeInfo>();

        public QueryLoadHuntingIntrude(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT id, intrudeId, limitJob, endTime, buffSuitId FROM `hunting_intrude` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    huntingIntrudeInfos.Add(new HuntingIntrudeInfo()
                    {
                        Uid = uid,
                        Id = reader.GetUInt64(0),
                        IntrudeId = reader.GetInt32(1),
                        JobLimit = reader.GetInt32(2),
                        EndTime = reader.GetDateTime(3),
                        BuffSuitId = reader.GetInt32(4)
                    });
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

    public class QueryInsertHuntingIntrude : AbstractDBQuery
    {
        private HuntingIntrudeInfo info;

        public QueryInsertHuntingIntrude(HuntingIntrudeInfo info)
        {
            this.info = info;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"Insert Into `hunting_intrude` (`id`,`uid`,`intrudeId`,`limitJob`,`endTime`, `buffSuitId`) SELECT @id, @uid, @intrudeId, @limitJob, @endTime,@buffSuitId FROM
	DUAL where  (select count(*) from hunting_intrude where uid = @uid) <5;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@id", info.Id);
            cmd.Parameters.AddWithValue("@uid", info.Uid);
            cmd.Parameters.AddWithValue("@intrudeId", info.IntrudeId);
            cmd.Parameters.AddWithValue("@endTime", info.EndTime);
            cmd.Parameters.AddWithValue("@limitJob", info.JobLimit);
            cmd.Parameters.AddWithValue("@buffSuitId", info.BuffSuitId);

            try
            {
                m_result = cmd.ExecuteNonQuery();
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


    public class QueryDeleteHuntingIntrude : AbstractDBQuery
    {
        private ulong id;
        public QueryDeleteHuntingIntrude(ulong id)
        {
            this.id = id;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"DELETE FROM `hunting_intrude` where id = @id;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);

            try
            {
                m_result = cmd.ExecuteNonQuery();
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

    public class QueryUpdateHuntingIntrudeHeroPos : AbstractDBQuery
    {
        private int uid;
        private string heroPos;

        public QueryUpdateHuntingIntrudeHeroPos(int uid, string heroPos)
        {
            this.uid = uid;
            this.heroPos = heroPos;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"update `hunting` set intrudeHeroPos=@intrudeHeroPos where uid=@uid";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@intrudeHeroPos", heroPos);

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
