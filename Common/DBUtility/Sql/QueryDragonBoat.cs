using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadDragonBoat : AbstractDBQuery
    {
        private int uid;
        public DragonBoatInfo Info = new DragonBoatInfo();

        public QueryLoadDragonBoat(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `curDistance`,`bought`,`freeTicketState` FROM `dragon_boat` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Info.CurDistance = reader.GetInt32(0);
                    Info.Bought = reader.GetInt32(1);
                    Info.FreeTicketState = reader.GetInt32(2);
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

    public class QueryUpdateDragonBoatCurDistance : AbstractDBQuery
    {
        private int uid, distance;
        public QueryUpdateDragonBoatCurDistance(int uid, int distance)
        {
            this.uid = uid;
            this.distance = distance;
        }

        public override bool Execute()
        {           
            cmd.CommandText = @"UPDATE `dragon_boat` SET curDistance = @curDistance WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@curDistance", distance);
            cmd.Parameters.AddWithValue("@uid", uid);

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

    public class QueryUpdateDragonBoatBuyInfo : AbstractDBQuery
    {
        private int uid, bought;
        public QueryUpdateDragonBoatBuyInfo(int uid, int bought)
        {
            this.uid = uid;
            this.bought = bought;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `dragon_boat` SET bought = @bought WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@bought", bought);
            cmd.Parameters.AddWithValue("@uid", uid);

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

    public class QueryClearDragonBoatInfo : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `dragon_boat` SET `curDistance`=0, `bought`=0, `freeTicketState`=0 WHERE `uid`>0;");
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

    public class QueryUpdateDragonBoatFreeTicketState : AbstractDBQuery
    {
        private int uid, freeTicketState;
        public QueryUpdateDragonBoatFreeTicketState(int uid, int freeTicketState)
        {
            this.uid = uid;
            this.freeTicketState = freeTicketState;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `dragon_boat` SET freeTicketState = @freeTicketState WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@freeTicketState", freeTicketState);
            cmd.Parameters.AddWithValue("@uid", uid);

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
}
