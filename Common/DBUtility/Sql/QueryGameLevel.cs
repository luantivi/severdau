using CommonUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadGameLevel : AbstractDBQuery
    {
        private int uid;

        public int FinishNormal;
        public int DuringNormal;
        public int FinishDifficulty;
        public int DuringDifficulty;
        public List<int> GetRewardStory = new List<int>();
        public int OnePiece;
        public List<int> GetContributionReward = new List<int>();
        public QueryLoadGameLevel(int pc_uid)
        {
            this.uid = pc_uid;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = @"SELECT normal_story, during_normal_story, difficulty_story, during_difficulty_story,
                get_story_reward, one_piece, get_contribution_reward FROM `game_level` WHERE pc_uid = @pc_uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pc_uid", uid);
            
            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    FinishNormal = reader.GetInt32(0);
                    DuringNormal = reader.GetInt32(1);
                    FinishDifficulty = reader.GetInt32(2);
                    DuringDifficulty = reader.GetInt32(3);
                    string getStory = reader.GetString(4);

                    string[] arry = StringSplit.GetArray("|", getStory);
                    foreach (var item in arry)
                    {
                        GetRewardStory.Add(int.Parse(item));
                    }

                    OnePiece = reader.GetInt32(5);

                    string getContribution = reader.GetString(6);
                    arry = StringSplit.GetArray("|", getContribution);
                    foreach (var item in arry)
                    {
                        GetContributionReward.Add(int.Parse(item));
                    }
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

    public class QueryUpdateGameLevelInfo : AbstractDBQuery
    {
        string tableName;
        int pcUid;

        int finishNormal;
        int duringNormal;
        int finishDifficulty;
        int duringDifficulty;
        int onePiece;
        public QueryUpdateGameLevelInfo(int pc_uid, string table_name, int finishNormal, int duringNormal, int finishDifficulty, int duringDifficulty, int onePiece)
        {
            tableName = table_name;
            pcUid = pc_uid;

            this.finishNormal = finishNormal;
            this.duringNormal = duringNormal;
            this.finishDifficulty = finishDifficulty;
            this.duringDifficulty = duringDifficulty;
            this.onePiece = onePiece;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE {0} SET normal_story=@finishNormal, during_normal_story=@duringNormal, difficulty_story=@finishDifficulty, during_difficulty_story=@duringDifficulty, one_piece=@onePiece WHERE pc_uid=@pcUid;", tableName);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            
            cmd.Parameters.AddWithValue("@finishNormal", finishNormal);
            cmd.Parameters.AddWithValue("@duringNormal", duringNormal);
            cmd.Parameters.AddWithValue("@finishDifficulty", finishDifficulty);
            cmd.Parameters.AddWithValue("@duringDifficulty", duringDifficulty);
            cmd.Parameters.AddWithValue("@onePiece", onePiece);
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

    public class QueryUpdateGetRewardStort : AbstractDBQuery
    {
        string tableName;
        int pcUid;

        string getRewardStort;
    
        public QueryUpdateGetRewardStort(int pc_uid, string table_name, string getRewardStort)
        {
            tableName = table_name;
            pcUid = pc_uid;

            this.getRewardStort = getRewardStort;
    
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE {0} SET get_story_reward=@getRewardStort WHERE pc_uid=@pcUid;", tableName);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@getRewardStort", getRewardStort);
        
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

    public class QueryUpdateGetContributionReward : AbstractDBQuery
    {
        string tableName;
        int pcUid;

        string getReward;

        public QueryUpdateGetContributionReward(int pc_uid, string table_name, string getReward)
        {
            tableName = table_name;
            pcUid = pc_uid;

            this.getReward = getReward;

        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE {0} SET get_contribution_reward=@getReward WHERE pc_uid=@pcUid;", tableName);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@getReward", getReward);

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
