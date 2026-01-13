using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadTreasurePuzzle : AbstractDBQuery
    {
        private int uid;      
        public DbPuzzleTreasure PuzzleItem;       

        public QueryLoadTreasurePuzzle(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.Parameters.Clear();

            m_result = 1;
            cmd.CommandText = "SELECT type, puzzleInfo, needRefresh  FROM `treasure_puzzle` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {                  
                    int type = reader.GetInt32(0);
                    string puzzleInfo = reader.GetString(1);
                    int needRrefresh = reader.GetInt32(2);
                    bool refreshFlag = needRrefresh == 1 ? true : false;
                    PuzzleItem = new DbPuzzleTreasure() { Type = type, PuzzeInfo = puzzleInfo , NeedRefresh = refreshFlag };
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

    public class QueryInsertTreasurePuzzle : AbstractDBQuery
    {     
        private int uid, type, refresh;     

        public QueryInsertTreasurePuzzle(int uid, int type, int refresh)
        {         
            this.uid = uid;
            this.type = type;       
            this.refresh = refresh;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `treasure_puzzle` (`uid`,`type`,`needRefresh`) VALUES (@uid,@type,@needRefresh);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", type);           
            cmd.Parameters.AddWithValue("@needRefresh", refresh);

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

    public class QueryUpdateTreasurePuzzle : AbstractDBQuery
    {
        int uid, type;
        string puzzleInfo;
        public QueryUpdateTreasurePuzzle(int uid, int type, string puzzleInfo)
        {
            this.uid = uid;
            this.type = type;
            this.puzzleInfo = puzzleInfo;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `treasure_puzzle` SET type=@type, puzzleInfo=@puzzleInfo WHERE uid=@uid;";
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@puzzleInfo", puzzleInfo);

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

    public class QueryUpdateTreasurePuzzleRefreshFlag : AbstractDBQuery
    {
        int uid, type,refreshFlag;
        public QueryUpdateTreasurePuzzleRefreshFlag(int uid, int type, int refreshFlag)
        {
            this.uid = uid;
            this.type = type;
            this.refreshFlag = refreshFlag;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `treasure_puzzle` SET type=@type, needRefresh=@needRefresh WHERE uid=@uid;";
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@needRefresh", refreshFlag);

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
