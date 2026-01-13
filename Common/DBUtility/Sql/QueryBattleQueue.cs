using CommonUtility;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadMainBattleQueue : AbstractDBQuery
    {
        private int uid;
        private MainBattleQueueInfo info;
        public List<MainBattleQueueInfo> InfoList = new List<MainBattleQueueInfo>();

        public QueryLoadMainBattleQueue(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `queueNum`, `queueName`, `battleState`, `heroPos`, `petUid` FROM `main_battle_queue` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    info = new MainBattleQueueInfo();
                    info.QueueNum = reader.GetInt32(0);
                    info.QueueName = reader.GetString(1);
                    info.BattleState = reader.GetInt32(2);
                    string heroPosStr = reader.GetString(3);
                    string[] heroPosArr = StringSplit.GetArray("|", heroPosStr);
                    foreach (var heroPos in heroPosArr)
                    {
                        string[] unitHeroPos = StringSplit.GetArray(":", heroPos);
                        int heroId = int.Parse(unitHeroPos[0]);
                        int position = int.Parse(unitHeroPos[1]);
                        info.HeroPosList.Add(heroId, position);
                    }
                    info.PetUid = reader.GetUInt64(4);
                    InfoList.Add(info);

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

    public class QueryUpdateMainBattleQueueHeroPos : AbstractDBQuery
    {
        private int uid, queueNum;
        private string heroPos;
        public QueryUpdateMainBattleQueueHeroPos(int uid, int queueNum, string heroPos)
        {
            this.uid = uid;
            this.queueNum = queueNum;
            this.heroPos = heroPos; 
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `main_battle_queue` SET heroPos = @heroPos WHERE uid=@uid AND queueNum=@queueNum;";

            cmd.Parameters.AddWithValue("@heroPos", heroPos);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@queueNum", queueNum);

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

    public class QueryInsertMainBattleQueueInfo : AbstractDBQuery
    {
        private int uid, queueNum, battleState;
        private string queueName, heroPosStr;

        public QueryInsertMainBattleQueueInfo(int uid, int queueNum, int battleState, string queueName, string heroPosStr)
        {
            this.uid = uid;
            this.queueNum = queueNum;
            this.battleState = battleState;
            this.queueName = queueName;
            this.heroPosStr = heroPosStr;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `main_battle_queue` (`uid`, `queueNum`, `queueName`, `battleState`, `heroPos`) VALUES (@uid,@queueNum,@queueName,@battleState,@heroPos);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@queueNum", queueNum);
            cmd.Parameters.AddWithValue("@queueName", queueName);
            cmd.Parameters.AddWithValue("@battleState", battleState);
            cmd.Parameters.AddWithValue("@heroPos", heroPosStr);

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

    public class QueryUpdateMainBattleQueueName : AbstractDBQuery
    {
        private int uid, queueNum;
        private string queueName;
        public QueryUpdateMainBattleQueueName(int uid, int queueNum, string queueName)
        {
            this.uid = uid;
            this.queueNum = queueNum;
            this.queueName = queueName;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `main_battle_queue` SET queueName = @queueName WHERE uid=@uid AND queueNum=@queueNum;";

            cmd.Parameters.AddWithValue("@queueName", queueName);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@queueNum", queueNum);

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

    public class QueryUpdateMainQueueBattleState : AbstractDBQuery
    {
        private int uid, queueNum, battleState;      
        public QueryUpdateMainQueueBattleState(int uid, int queueNum, int battleState)
        {
            this.uid = uid;
            this.queueNum = queueNum;
            this.battleState = battleState;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `main_battle_queue` SET battleState = @battleState WHERE uid=@uid AND queueNum=@queueNum;";

            cmd.Parameters.AddWithValue("@battleState", battleState);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@queueNum", queueNum);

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

    public class QueryUpdateMainBattleQueuePetInfo : AbstractDBQuery
    {
        private int uid, queueNum;
        private ulong petUid;
        public QueryUpdateMainBattleQueuePetInfo(int uid, int queueNum, ulong petUid)
        {
            this.uid = uid;
            this.queueNum = queueNum;
            this.petUid = petUid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `main_battle_queue` SET petUid = @petUid WHERE uid=@uid AND queueNum=@queueNum;";

            cmd.Parameters.AddWithValue("@petUid", petUid);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@queueNum", queueNum);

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
