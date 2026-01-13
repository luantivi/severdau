using CommonUtility;
using ServerModels.HidderWeapon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadDevilTraining : AbstractDBQuery
    {
        private int uid;
        public Dictionary<int, DevilTrainingInfo> List = new Dictionary<int, DevilTrainingInfo>();
        public QueryLoadDevilTraining(int uid)
        {
            this.uid = uid;
        }
        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 0;
            cmd.CommandText = "SELECT period, firstRewards, secondRewards, thirdRewards, fourthRewards, receivePointRewards, point, buffId, type FROM devil_training WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DevilTrainingInfo info = new DevilTrainingInfo();
                    info.Period = reader.GetInt32(0);
                    info.FirstRewardsDic = reader.GetString(1).ToDictionary('|', ':');
                    info.SecondRewardsDic = reader.GetString(2).ToDictionary('|', ':');
                    info.ThirdRewardsDic = reader.GetString(3).ToDictionary('|', ':');
                    info.FourthRewardsDic = reader.GetString(4).ToDictionary('|', ':');
                    info.ReceivePointRewardsList = reader.GetString(5).ToList('|');

                    info.Point = reader.GetInt32(6);
                    info.BuffId = reader.GetInt32(7);
                    info.Type = reader.GetInt32(8);
                    List.Add(info.Type, info);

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
    public class QueryInsertDevilTrainingInfo : AbstractDBQuery
    {
        private int uid, period, type;
        private Dictionary<int, int> firstRewardsDic = new Dictionary<int, int>();
        private Dictionary<int, int> secondRewardsDic = new Dictionary<int, int>();
        private Dictionary<int, int> thirdRewardsDic = new Dictionary<int, int>();
        private Dictionary<int, int> fourthRewardsDic = new Dictionary<int, int>();
        private List<int> receivePointRewardsList = new List<int>();



        public QueryInsertDevilTrainingInfo(int uid, int type, int period, Dictionary<int, int> firstRewardsDic, Dictionary<int, int> secondRewardsDic, Dictionary<int, int> thirdRewardsDic, Dictionary<int, int> fourthRewardsDic)
        {
            this.uid = uid;
            this.type = type;
            this.period = period;
            if (firstRewardsDic != null)
            {
                this.firstRewardsDic = firstRewardsDic;
            }
            if (secondRewardsDic != null)
            {
                this.secondRewardsDic = secondRewardsDic;
            }
            if (thirdRewardsDic != null)
            {
                this.thirdRewardsDic = thirdRewardsDic;
            }
            if (fourthRewardsDic != null)
            {
                this.fourthRewardsDic = fourthRewardsDic;
            }
        }

        public override bool Execute()
        {
            string firstRewards = string.Empty;
            string secondRewards = string.Empty;
            string thirdRewards = string.Empty;
            string fourthRewards = string.Empty;

            if (firstRewardsDic.Count > 0)
            {
                firstRewards = firstRewardsDic.ToString("|", ":");
            }
            if (secondRewardsDic.Count > 0)
            {
                secondRewards = secondRewardsDic.ToString("|", ":");
            }
            if (thirdRewardsDic.Count > 0)
            {
                thirdRewards = thirdRewardsDic.ToString("|", ":");
            }
            if (fourthRewardsDic.Count > 0)
            {
                fourthRewards = fourthRewardsDic.ToString("|", ":");
            }
            cmd.CommandText = "INSERT INTO `devil_training` (`uid`, `period`, `type`, `firstRewards`, `secondRewards`, `thirdRewards`, `fourthRewards`) VALUES (@uid,@period,@type,@firstRewards,@secondRewards,@thirdRewards,@fourthRewards);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@firstRewards", firstRewards);
            cmd.Parameters.AddWithValue("@secondRewards", secondRewards);
            cmd.Parameters.AddWithValue("@thirdRewards", thirdRewards);
            cmd.Parameters.AddWithValue("@fourthRewards", fourthRewards);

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
    public class QueryUpdateDevilTrainingGetRewardInfo : AbstractDBQuery
    {
        private int uid, point, period, type;
        private Dictionary<int, int> firstRewardsDic = new Dictionary<int, int>();
        private Dictionary<int, int> secondRewardsDic = new Dictionary<int, int>();
        private Dictionary<int, int> thirdRewardsDic = new Dictionary<int, int>();
        private Dictionary<int, int> fourthRewardsDic = new Dictionary<int, int>();
        public QueryUpdateDevilTrainingGetRewardInfo(int uid, int type, Dictionary<int, int> firstRewardsDic, Dictionary<int, int> secondRewardsDic, Dictionary<int, int> thirdRewardsDic, Dictionary<int, int> fourthRewardsDic, int point, int period)
        {
            this.uid = uid;
            this.type = type;
            if (firstRewardsDic != null)
            {
                this.firstRewardsDic = firstRewardsDic;
            }
            if (secondRewardsDic != null)
            {
                this.secondRewardsDic = secondRewardsDic;
            }
            if (thirdRewardsDic != null)
            {
                this.thirdRewardsDic = thirdRewardsDic;
            }
            if (fourthRewardsDic != null)
            {
                this.fourthRewardsDic = fourthRewardsDic;
            }
            this.point = point;
            this.period = period;
        }

        public override bool Execute()
        {
            string firstRewards = string.Empty;
            string secondRewards = string.Empty;
            string thirdRewards = string.Empty;
            string fourthRewards = string.Empty;
            if (firstRewardsDic.Count > 0)
            {
                firstRewards = firstRewardsDic.ToString("|", ":");
            }
            if (secondRewardsDic.Count > 0)
            {
                secondRewards = secondRewardsDic.ToString("|", ":");
            }
            if (thirdRewardsDic.Count > 0)
            {
                thirdRewards = thirdRewardsDic.ToString("|", ":");
            }
            if (fourthRewardsDic.Count > 0)
            {
                fourthRewards = fourthRewardsDic.ToString("|", ":");
            }
            cmd.CommandText = @"UPDATE `devil_training` SET firstRewards = @firstRewards, secondRewards = @secondRewards, thirdRewards = @thirdRewards, fourthRewards = @fourthRewards, point = @point, period = @period WHERE uid=@uid AND type=@type;";

            cmd.Parameters.AddWithValue("@firstRewards", firstRewards);
            cmd.Parameters.AddWithValue("@secondRewards", secondRewards);
            cmd.Parameters.AddWithValue("@thirdRewards", thirdRewards);
            cmd.Parameters.AddWithValue("@fourthRewards", fourthRewards);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@point", point);
            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@type", type);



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

    public class QueryUpdateDevilTrainingInfo : AbstractDBQuery
    {
        private int uid, period, type;
        private Dictionary<int, int> firstRewardsDic = new Dictionary<int, int>();
        private Dictionary<int, int> secondRewardsDic = new Dictionary<int, int>();
        private Dictionary<int, int> thirdRewardsDic = new Dictionary<int, int>();
        private Dictionary<int, int> fourthRewardsDic = new Dictionary<int, int>();
        public QueryUpdateDevilTrainingInfo(int uid, int type, Dictionary<int, int> firstRewardsDic, Dictionary<int, int> secondRewardsDic, Dictionary<int, int> thirdRewardsDic, Dictionary<int, int> fourthRewardsDic, int period)
        {
            this.uid = uid;
            this.type = type;
            if (firstRewardsDic != null)
            {
                this.firstRewardsDic = firstRewardsDic;
            }
            if (secondRewardsDic != null)
            {
                this.secondRewardsDic = secondRewardsDic;
            }
            if (thirdRewardsDic != null)
            {
                this.thirdRewardsDic = thirdRewardsDic;
            }
            if (fourthRewardsDic != null)
            {
                this.fourthRewardsDic = fourthRewardsDic;
            }
            this.period = period;
        }

        public override bool Execute()
        {
            string firstRewards = string.Empty;
            string secondRewards = string.Empty;
            string thirdRewards = string.Empty;
            string fourthRewards = string.Empty;
            if (firstRewardsDic.Count > 0)
            {
                firstRewards = firstRewardsDic.ToString("|", ":");
            }
            if (secondRewardsDic.Count > 0)
            {
                secondRewards = secondRewardsDic.ToString("|", ":");
            }
            if (thirdRewardsDic.Count > 0)
            {
                thirdRewards = thirdRewardsDic.ToString("|", ":");
            }
            if (fourthRewardsDic.Count > 0)
            {
                fourthRewards = fourthRewardsDic.ToString("|", ":");
            }
            cmd.CommandText = @"UPDATE `devil_training` SET firstRewards = @firstRewards, secondRewards = @secondRewards, thirdRewards = @thirdRewards, fourthRewards = @fourthRewards, point = 0, receivePointRewards = '', buffId = 1, period = @period WHERE uid=@uid AND type=@type;";

            cmd.Parameters.AddWithValue("@firstRewards", firstRewards);
            cmd.Parameters.AddWithValue("@secondRewards", secondRewards);
            cmd.Parameters.AddWithValue("@thirdRewards", thirdRewards);
            cmd.Parameters.AddWithValue("@fourthRewards", fourthRewards);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@type", type);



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

    public class QueryUpdateDevilTrainingChangeBuffInfo : AbstractDBQuery
    {
        private int uid, buffId, type;
        public QueryUpdateDevilTrainingChangeBuffInfo(int uid, int type, int buffId)
        {
            this.uid = uid;
            this.buffId = buffId;
            this.type = type;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `devil_training` SET buffId = @buffId WHERE uid=@uid AND type=@type;";

            cmd.Parameters.AddWithValue("@buffId", buffId);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", type);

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
    public class QueryUpdateDevilTrainingGetPointRewardInfo : AbstractDBQuery
    {
        private int uid, type;
        private List<int> receivePointRewardsList = new List<int>();
        public QueryUpdateDevilTrainingGetPointRewardInfo(int uid, int type, List<int> receivePointRewardsList)
        {
            this.uid = uid;
            this.type = type;
            if (receivePointRewardsList != null)
            {
                this.receivePointRewardsList = receivePointRewardsList;
            }
        }

        public override bool Execute()
        {
            string receivePointRewards = string.Empty;

            if (receivePointRewardsList.Count > 0)
            {
                receivePointRewards = string.Join("|", receivePointRewardsList);
            }
            cmd.CommandText = @"UPDATE `devil_training` SET receivePointRewards = @receivePointRewards WHERE uid=@uid AND type=@type;";

            cmd.Parameters.AddWithValue("@receivePointRewards", receivePointRewards);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", type);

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