using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace DBUtility
{
    public class QueryLoadOnhook : AbstractDBQuery
    {
        private int uid;
        public int TireId { get; private set; }
        public DateTime LastRewardTime { get; private set; }
        public int LastLookTime { get; private set; }
        public int LastRandomTime { get; private set; }
        public string RandomReward { get; private set; }

        public QueryLoadOnhook(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT tireId, lastRewardTime, lastLookTime, lastRandomTime, randomReward FROM `onhook` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    TireId = reader.GetInt32(0);
                    LastRewardTime = reader.GetDateTime(1);
                    LastLookTime = reader.GetInt32(2);
                    LastRandomTime = reader.GetInt32(3);
                    RandomReward = reader.GetString(4);

                    break;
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

    public class QueryUpdateOnhook : AbstractDBQuery
    {
        int uid;
        int tireId;
        DateTime lastRewardTime;
        int lastLookTime;
        int lastRandomTime;
        string randomReward;

        public QueryUpdateOnhook(int uid, int tireId, DateTime lastRewardTime, int lastLookTime, int lastRandomTime, string randomReward)
        {
            this.uid = uid;
            this.tireId = tireId;
            this.lastRewardTime = lastRewardTime;
            this.lastLookTime = lastLookTime;
            this.randomReward = randomReward;
            this.lastRandomTime = lastRandomTime;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `onhook` SET `tireId`=@tireId, `lastRewardTime`=@lastRewardTime,
                                                    `lastLookTime`=@lastLookTime, `lastRandomTime`=@lastRandomTime, `randomReward`=@randomReward WHERE `uid`=@uid;";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@tireId", tireId);
            cmd.Parameters.AddWithValue("@lastRewardTime", lastRewardTime);
            cmd.Parameters.AddWithValue("@lastLookTime", lastLookTime);
            cmd.Parameters.AddWithValue("@lastRandomTime", lastRandomTime);
            cmd.Parameters.AddWithValue("@randomReward", randomReward);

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
