using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DBUtility
{
    public class QueryLoadChapter : AbstractDBQuery
    {
        private int uid;
        public Dictionary<int, ChapterDBInfo> ChapterList = new Dictionary<int, ChapterDBInfo>();

        public QueryLoadChapter(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = "SELECT chapterId, boxReward, passedDungeon, storyReward FROM chapter WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                char[] splitChar = new char[] { '|' };
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int chapterId = reader.GetInt32(0);
                    string[] boxRewardIds = reader.GetString(1).Split(splitChar, StringSplitOptions.RemoveEmptyEntries);
                    string[] passedDungeon = reader.GetString(2).Split(splitChar, StringSplitOptions.RemoveEmptyEntries);
                    string[] storyReward = reader.GetString(3).Split(splitChar, StringSplitOptions.RemoveEmptyEntries);

                    ChapterDBInfo info = new ChapterDBInfo()
                    {
                        ChapterId = chapterId,
                    };

                    info.BoxRewardList.AddRange(boxRewardIds.ToList().ConvertAll(x => int.Parse(x)));
                    info.PassedDungeonIds.AddRange(passedDungeon.ToList().ConvertAll(x => int.Parse(x)));
                    info.StoryRewardList.AddRange(storyReward.ToList().ConvertAll(x => int.Parse(x)));
                    ChapterList.Add(info.ChapterId, info);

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

    public class QueryInsertChapter : AbstractDBQuery
    {
        int uid;
        int chapterId;

        public QueryInsertChapter(int uid, int chapterId)
        {
            this.uid = uid;
            this.chapterId = chapterId;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `chapter` (`uid`,`chapterId`) VALUES (@uid,@chapterId);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@chapterId", chapterId);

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
            return true;
        }

    }

    public class QueryUpdateChapterDungeonList : AbstractDBQuery
    {
        int uid, chapterId;
        List<int> dungeonIds;

        public QueryUpdateChapterDungeonList(int uid, int chapterId, List<int> dungeonIds)
        {
            this.uid = uid;
            this.chapterId = chapterId;
            this.dungeonIds = dungeonIds;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `chapter` SET passedDungeon=@dungeonIds WHERE uid=@uid and chapterId=@chapterId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@chapterId", chapterId);
            cmd.Parameters.AddWithValue("@dungeonIds", string.Join("|", dungeonIds));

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

    public class QueryUpdateChapterStoryReward : AbstractDBQuery
    {
        int uid, chapterId;
        List<int> storyReward;

        public QueryUpdateChapterStoryReward(int uid, int chapterId, List<int> storyReward)
        {
            this.uid = uid;
            this.chapterId = chapterId;
            this.storyReward = storyReward;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `chapter` SET storyReward=@storyReward WHERE uid=@uid and chapterId=@chapterId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@chapterId", chapterId);
            cmd.Parameters.AddWithValue("@storyReward", string.Join("|", storyReward));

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

    public class QueryUpdateChapterBoxReward : AbstractDBQuery
    {
        int uid, chapterId;
        List<int> boxReward;

        public QueryUpdateChapterBoxReward(int uid, int chapterId, List<int> storyReward)
        {
            this.uid = uid;
            this.chapterId = chapterId;
            this.boxReward = storyReward;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `chapter` SET boxReward=@boxReward WHERE uid=@uid and chapterId=@chapterId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@chapterId", chapterId);
            cmd.Parameters.AddWithValue("@boxReward", string.Join("|", boxReward));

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

    public class QueryUpdatePowerRecoryTime : AbstractDBQuery
    {
        int uid;
        DateTime recoryLastTime;

        public QueryUpdatePowerRecoryTime(int uid, DateTime recoryLastTime)
        {
            this.uid = uid;
            this.recoryLastTime = recoryLastTime;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `character` SET powerRecoryLastTime=@recoryLastTime WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@recoryLastTime", recoryLastTime);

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

    public class QueryUpdatePowerLimit : AbstractDBQuery
    {
        int uid, powerLimit;

        public QueryUpdatePowerLimit(int uid, int powerLimit)
        {
            this.uid = uid;
            this.powerLimit = powerLimit;
        }

        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `character` SET powerLimit=@powerLimit WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@powerLimit", powerLimit);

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
