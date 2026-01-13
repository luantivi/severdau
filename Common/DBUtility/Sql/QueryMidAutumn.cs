using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadMidAutumnInfo : AbstractDBQuery
    {
        private int uid;
        public MidAutumnInfo Info { get; private set; }

        public QueryLoadMidAutumnInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `score`, `curDiscount`, `freeUsed`, `scoreRewards`, `itemExchangeCounts`, `curSpecialDiscountRatio` FROM `mid_autumn` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Info = new MidAutumnInfo();
                    Info.Score = reader.GetInt32(0);
                    Info.CurDiscount = reader.GetInt32(1);
                    Info.FreeUsed = reader.GetBoolean(2);
                    Info.ScoreRewards = reader.GetString(3).ToList('|');
                    Info.ItemExchangeCounts = reader.GetString(4).ToDictionary('|', ':');
                    Info.CurSpecialDiscountRatio = reader.GetInt32(5);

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

    public class QueryUpdateMidAutumnDrawInfo : AbstractDBQuery
    {
        private int uid, score, curDiscount, specialDiscountRatio;
        private bool freeUsed;
        public QueryUpdateMidAutumnDrawInfo(int uid, int score, int curDiscount, bool freeUsed, int specialDiscountRatio)
        {
            this.uid = uid;          
            this.score = score;
            this.curDiscount = curDiscount;
            this.freeUsed = freeUsed;
            this.specialDiscountRatio = specialDiscountRatio;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `mid_autumn` SET score = @score, curDiscount = @curDiscount, freeUsed = @freeUsed, curSpecialDiscountRatio = @curSpecialDiscountRatio WHERE uid=@uid;";
       
            cmd.Parameters.AddWithValue("@score", score);
            cmd.Parameters.AddWithValue("@curDiscount", curDiscount);
            cmd.Parameters.AddWithValue("@freeUsed", freeUsed);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@curSpecialDiscountRatio", specialDiscountRatio);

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

    public class QueryUpdateMidAutumnScoreRewards : AbstractDBQuery
    {
        private int uid;
        private string scoreRewards;
        public QueryUpdateMidAutumnScoreRewards(int uid, string scoreRewards)
        {
            this.uid = uid;     
            this.scoreRewards = scoreRewards;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `mid_autumn` SET scoreRewards = @scoreRewards  WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@scoreRewards", scoreRewards);          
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

    public class QueryUpdateMidAutumnItemExchangeCount : AbstractDBQuery
    {
        private int uid;
        private string itemExchangeCounts;
        public QueryUpdateMidAutumnItemExchangeCount(int uid, string itemExchangeCounts)
        {
            this.uid = uid;
            this.itemExchangeCounts = itemExchangeCounts;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `mid_autumn` SET itemExchangeCounts = @itemExchangeCounts  WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@itemExchangeCounts", itemExchangeCounts);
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

    public class QueryUpdateMidAutumnFreeUsed : AbstractDBQuery
    {
        private int uid;
        private bool freeUsed;
        public QueryUpdateMidAutumnFreeUsed(int uid, bool freeUsed)
        {
            this.uid = uid;
            this.freeUsed = freeUsed;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `mid_autumn` SET freeUsed = @freeUsed  WHERE uid=@uid;";

            cmd.Parameters.AddWithValue("@freeUsed", freeUsed);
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

    public class QueryClearMidAutumn : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `mid_autumn` SET `score`=0, `curDiscount`=0, `freeUsed`=0, `curSpecialDiscountRatio`=0,`scoreRewards`='', `itemExchangeCounts`='';");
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
}
