using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadPassCardTasks : AbstractDBQuery
    {
        private int uid;

        public List<PassCardTaskItem> List = new List<PassCardTaskItem>();
        private PassCardTaskItem Model;

        public QueryLoadPassCardTasks(int pc_uid)
        {
            this.uid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT task_id, param_type, cur_num, time,rewarded FROM task_passcard WHERE pc_uid = @pc_uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pc_uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Model = new PassCardTaskItem();
                    Model.Id = reader.GetInt32(0);
                    Model.ParamType = reader.GetInt32(1);
                    Model.CurNum = reader.GetInt32(2);
                    Model.Time = reader.GetInt32(3);
                    Model.Rewarded = reader.GetBoolean(4);
                    List.Add(Model);
                    //m_result = 1;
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

    public class QueryLoadPassCardReward : AbstractDBQuery
    {
        private int uid;

        public string Passcard_level_reward;

        public string Passcard_super_level_reward;

        public DateTime Passcard_daily_reward_time;

        public string Passcard;
        public int PasscardLevel;
        //public int PasscardExp;

        public int curPeriod;

        public QueryLoadPassCardReward(int pc_uid)
        {
            this.uid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT passcardLevelReward, passcardDailyRewardTime,passcardSuperLevelReward,passcard,passcardLevel,period FROM passcard WHERE uid = @pc_uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pc_uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Passcard_level_reward = reader.GetString(0);
                    Passcard_daily_reward_time = reader.GetDateTime(1);
                    Passcard_super_level_reward = reader.GetString(2);
                    Passcard = reader.GetString(3);
                    PasscardLevel = reader.GetInt32(4);
                    //PasscardExp = reader.GetInt32(5);
                    curPeriod = reader.GetInt32(5);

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

    public class QueryDeleteAllPassCardTasks : AbstractDBQuery
    {
        private int uid;
        public QueryDeleteAllPassCardTasks(int pc_uid)
        {
            uid = pc_uid;
        }
        public override bool Execute()
        {
            cmd.CommandText = "DELETE FROM `task_passcard` WHERE pc_uid=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", uid);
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

    public class QueryUpdatePassCardTasks : AbstractDBQuery
    {
        private List<PassCardTaskItem> List = new List<PassCardTaskItem>();
        private PassCardTaskItem Model;
        private int uid;

        public QueryUpdatePassCardTasks(int pcUid, List<PassCardTaskItem> items)
        {
            uid = pcUid;
            List = items;
        }

        public override bool Execute()
        {
            string text = "";
            foreach (var item in List)
            {
                int rewarded = item.Rewarded ? 1 : 0;
                text += $"UPDATE `task_passcard` SET `cur_num`={item.CurNum},`param_type`={item.ParamType},`rewarded`={rewarded} WHERE pc_uid={uid} and task_id={item.Id};";
            }
            cmd.CommandText = text;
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

    public class QueryInsertPassCardTasks : AbstractDBQuery
    {
        public List<PassCardTaskItem> List = new List<PassCardTaskItem>();
        private PassCardTaskItem Model;
        private int uid;

        public QueryInsertPassCardTasks(int pc_uid, List<PassCardTaskItem> item)
        {
            uid = pc_uid;
            List = item;
        }

        public override bool Execute()
        {
            string text = "";
            foreach (var item in List)
            {
                int rewarded = item.Rewarded ? 1 : 0;
                text += $"INSERT INTO `task_passcard` (pc_uid,task_id, param_type, time) VALUES ({uid},{item.Id},{item.ParamType},{item.Time});"; //ON DUPLICATE KEY UPDATE time={item.Time};";
            }
            cmd.CommandText = text;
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

    public class QueryInsertPassCardTask : AbstractDBQuery
    {
        private PassCardTaskItem item;
        private int uid;

        public QueryInsertPassCardTask(int pc_uid, PassCardTaskItem item)
        {
            uid = pc_uid;
            this.item = item;
        }
        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO task_current (pc_uid,task_id, param_type, cur_num, time) VALUES (@pcUid,@taskId,@paramType,@curNum,@time);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", uid);
            cmd.Parameters.AddWithValue("@taskId", item.Id);
            cmd.Parameters.AddWithValue("@paramType", item.ParamType);
            cmd.Parameters.AddWithValue("@curNum", item.CurNum);
            cmd.Parameters.AddWithValue("@time", item.Time);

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

    public class QueryUpdatePassCardTask : AbstractDBQuery
    {
        private PassCardTaskItem item;
        private int uid;

        public QueryUpdatePassCardTask(int pc_uid, PassCardTaskItem item)
        {
            uid = pc_uid;
            this.item = item;
        }

        public override bool Execute()
        {
            int rewarded = item.Rewarded ? 1 : 0;
            cmd.CommandText= $"UPDATE `task_passcard` SET `cur_num`={item.CurNum},`param_type`={item.ParamType},`rewarded`={rewarded} WHERE pc_uid={uid} and task_id={item.Id};";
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

    public class QueryUpdatePassCardReward : AbstractDBQuery
    {
        private int uid;
        private string rewardedLevels;
        private string superRewardedLevels;
        private DateTime lastRewardedTime;
        public QueryUpdatePassCardReward(int uid,string rewardedLevels,string superRewardedLevels,DateTime lastRewardedTime)
        {
            this.uid = uid;
            this.rewardedLevels = rewardedLevels;
            this.lastRewardedTime = lastRewardedTime;
            this.superRewardedLevels = superRewardedLevels;
        }
        public override bool Execute()
        {
            cmd.CommandText = $"UPDATE `passcard` SET `passcardLevelReward`=@rewardedLevels,`passcardSuperLevelReward`=@superRewardedLevels,`passcardDailyRewardTime`=@lastRewardedTime WHERE uid={uid};";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@rewardedLevels", rewardedLevels);
            cmd.Parameters.AddWithValue("@lastRewardedTime", lastRewardedTime);
            cmd.Parameters.AddWithValue("@superRewardedLevels", superRewardedLevels);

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

    public class QueryUpdatePasscard : AbstractDBQuery
    {
        private int uid;
        private string passcard;
        private int level;
        //private int Exp;
        private int period;
        public QueryUpdatePasscard(int uid,string passcards,int passcardLevel,int curPeriod)
        {
            this.uid = uid;
            this.passcard = passcards;
            this.level = passcardLevel;
            //Exp = exp;
            period = curPeriod;
        }
        public override bool Execute()
        {
            cmd.CommandText = $"UPDATE `passcard` SET `passcardLevel`=@passcardLevel,`passcard`=@passcard,period=@period WHERE uid={uid};";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@passcard", passcard);
            cmd.Parameters.AddWithValue("@passcardLevel", level);
            //cmd.Parameters.AddWithValue("@exp", Exp);
            cmd.Parameters.AddWithValue("@period", period);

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
