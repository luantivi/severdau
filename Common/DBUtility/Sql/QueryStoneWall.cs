using CommonUtility;
using ServerModels;
using ServerShared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadStoneWallInfo : AbstractDBQuery
    {
        private int uid;
        private StoneWallInfo info;
        public List<StoneWallInfo> InfoList = new List<StoneWallInfo>();
        private int maxLine = 1;
        private int maxColumn = 1;

        public QueryLoadStoneWallInfo(int uid)
        {
            this.uid = uid;
            if (StoneWallLibrary.MaxLine > 0)
            {
                maxLine = StoneWallLibrary.MaxLine;
            }
            if (StoneWallLibrary.MaxColumn > 0)
            {
                maxColumn = StoneWallLibrary.MaxColumn;
            }
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `type`, `hammerNum`, `indexInfos`, `boxNums`, `unlockRewards` FROM `stone_wall` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    info = new StoneWallInfo();
                    info.Type = reader.GetInt32(0);
                    info.HammerNum = reader.GetInt32(1);

                    string indexes = reader.GetString(2);
                    string[] indexList = StringSplit.GetArray("|", indexes);

                    info.IndexInfos = new int[maxLine][];
                    for (int i = 0; i < indexList.Length; i++)
                    {
                        if (i % maxColumn == 0)//0,7,14 每行第一列
                        {
                            info.IndexInfos[i / maxColumn] = new int[maxColumn];
                        }
                        info.IndexInfos[i / maxColumn][i % maxColumn] = int.Parse(indexList[i]);
                    }

                    string boxesNum = reader.GetString(3);
                    string[] boxesNumArr = StringSplit.GetArray("|", boxesNum);
                    string[] boxNum = new string[2];
                    foreach (var item in boxesNumArr)
                    {
                        boxNum = StringSplit.GetArray(":", item);
                        info.BoxesNumDic.Add(int.Parse(boxNum[0]), int.Parse(boxNum[1]));
                    }

                    string unlockRewards = reader.GetString(4);
                    string[] unlockRewardsArr = StringSplit.GetArray("|", unlockRewards);
                    foreach (var item in unlockRewardsArr)
                    {
                        info.UnlockRewards.Add(int.Parse(item));
                    }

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

    public class QueryInsertStoneWallInfo : AbstractDBQuery
    {
        private int uid;
        private int type;
        private int hammerNum;
        private string indexInfos = string.Empty;
        private List<string> boxNums = new List<string>();       

        public QueryInsertStoneWallInfo(int uid, int type, int hammerNum, int[][] indexInfoArr, Dictionary<int, int> boxesNumDic)
        {
            this.uid = uid;
            this.type = type;
            this.hammerNum = hammerNum;

            if (indexInfoArr != null)
            {
                for (int i = 0; i < indexInfoArr.Length; i++)
                {
                    for (int j = 0; j < indexInfoArr[i].Length; j++)
                    {
                        indexInfos += indexInfoArr[i][j] + "|";
                    }
                }
            }
            if (boxesNumDic != null)
            {
                string boxNum = string.Empty;
                foreach (var item in boxesNumDic)
                {
                    boxNum = item.Key + ":" + item.Value;     
                    boxNums.Add(boxNum);
                }
            }          
        }

        public override bool Execute()
        {
            string boxNumList = string.Empty;
            if (boxNums.Count > 0)
            {
                boxNumList = string.Join("|", boxNums);
            }          

            cmd.CommandText = string.Format(@"INSERT INTO `stone_wall` (`hammerNum`, `indexInfos`, `boxNums`, `uid`, `type`) VALUES (@hammerNum, @indexInfos, @boxNums, @uid, @type);");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@hammerNum", hammerNum);
            cmd.Parameters.AddWithValue("@indexInfos", indexInfos);
            cmd.Parameters.AddWithValue("@boxNums", boxNumList);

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

    public class QueryUpdateStoneWallGetInfo : AbstractDBQuery
    {
        private int uid;
        private int type;
        private int hammerNum;
        private string indexInfos = string.Empty;
        private List<string> boxNums = new List<string>();
        private List<int> unlockRewards = new List<int>();

        public QueryUpdateStoneWallGetInfo(int uid, int type, int hammerNum, int[][] indexInfoArr, Dictionary<int, int> boxesNumDic, List<int> unlockRewards)
        {
            this.uid = uid;
            this.type = type;
            this.hammerNum = hammerNum;
            
            if (indexInfoArr != null)
            {             
                for (int i = 0; i < indexInfoArr.Length; i++)
                {
                    for (int j = 0; j < indexInfoArr[i].Length; j++)
                    {
                        indexInfos += indexInfoArr[i][j] + "|";
                    }
                }
            }
            if (boxesNumDic != null)
            {
                string boxNum = string.Empty;
                foreach (var item in boxesNumDic)
                {
                    boxNum = item.Key + ":" + item.Value;
                    boxNums.Add(boxNum);
                }         
            }
            if (unlockRewards != null)
            {
                this.unlockRewards = unlockRewards;
            }
        }

        public override bool Execute()
        {
            //string indexList = string.Empty;
            //if (indexInfos.Count > 0)
            //{
            //    indexList = string.Join("|", indexInfos);
            //}
            string boxNumList = string.Empty;
            if (boxNums.Count > 0)
            {
                boxNumList = string.Join("|", boxNums);
            }
            string unlockRewardList = string.Empty;
            if (unlockRewards.Count > 0)
            {
                unlockRewardList = string.Join("|", unlockRewards);
            }

            cmd.CommandText = string.Format(@"UPDATE `stone_wall` SET `hammerNum`=@hammerNum, `indexInfos`=@indexInfos, `boxNums`=@boxNums, `unlockRewards`=@unlockRewards WHERE `uid`=@uid AND `type`=@type;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@hammerNum", hammerNum);
            cmd.Parameters.AddWithValue("@indexInfos", indexInfos);
            cmd.Parameters.AddWithValue("@boxNums", boxNumList);
            cmd.Parameters.AddWithValue("@unlockRewards", unlockRewardList);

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

    public class QueryClearStoneWall : AbstractDBQuery
    {
        private string indexInfos = string.Empty;
        public QueryClearStoneWall()
        {
            for (int i = 0; i < StoneWallLibrary.MaxLine; i++)
            {
                for (int j = 0; j < StoneWallLibrary.MaxColumn; j++)
                {
                    indexInfos += 0 + "|";
                }
            }
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `stone_wall` SET `hammerNum`=0, `indexInfos`=@indexInfos, `boxNums`='', `unlockRewards`='';");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@indexInfos", indexInfos);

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
