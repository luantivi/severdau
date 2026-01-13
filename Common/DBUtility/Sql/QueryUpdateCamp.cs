using CommonUtility;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryUpdateCamp : AbstractDBQuery
    {
        public int Camp;
        public int Uid;
        public QueryUpdateCamp(int uid,int camp)
        {
            if (camp < 3 && camp > 0)
            {
                Camp = camp;
            }
            Uid = uid;
        }
        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET `camp`=@camp WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", Uid);
            cmd.Parameters.AddWithValue("@camp", Camp);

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

    public class QueryUpdateHisPrestige : AbstractDBQuery
    {
        public int HisPrestige;
        public int Uid;
        public QueryUpdateHisPrestige(int uid, int hisPrestige)
        {
            HisPrestige = hisPrestige;
            Uid = uid;
        }
        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET `hisPrestige`=@hisPrestige WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", Uid);
            cmd.Parameters.AddWithValue("@hisPrestige", HisPrestige);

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

    public class QueryLoadWorshipBasic : AbstractDBQuery
    {
        public int uid { get; private set; }
        public int Rank;
        public int Score;

        public string CharName;
        //public int MainId;
        public int Sex;
        //public int Camp;
        public int Job;
        public int FashionId;
        public int HeroId;
        public int Level;
        public int Icon;
        public int GodType;


        public QueryLoadWorshipBasic(int uid,int rank,int score)
        {
            this.uid = uid;
            Rank = rank;
            Score = score;
        }


        public override bool Execute()
        {
            m_result = 0;
            this.cmd.Parameters.Clear();

            m_result = -1;
            this.cmd.CommandText = @"SELECT `charName`,`fashionId`,`sex`,`job`,`hero`,`faceIcon`,`level`, `godType` FROM `character` WHERE `uid` = @uid ;";
            this.cmd.CommandType = System.Data.CommandType.Text;
            this.cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = this.cmd.ExecuteReader();
                if (reader.Read())
                {
                    CharName = reader.GetString(0);
                    FashionId = reader.GetInt32(1);
                    Sex = reader.GetInt32(2);
                    Job = reader.GetInt32(3);
                    string[] heroInfo = StringSplit.GetArray("|", reader.GetString(4));
                    if (heroInfo.Length > 0)
                    {
                        HeroId = int.Parse(heroInfo[0]);
                    }
                    Icon = reader.GetInt32(5);
                    Level = reader.GetInt32(6);
                    GodType = reader.GetInt32(7);
                    m_result = 1;
                }
                else
                {
                    m_result = 0;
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

    public class QueryLoadCampCoins : AbstractDBQuery
    {
        public Dictionary<int, Dictionary<CampCoin, int>> CampCoins = new Dictionary<int, Dictionary<CampCoin, int>>();

        public QueryLoadCampCoins()
        {

        }

        public override bool Execute()
        {
            m_result = 0;
            CampCoins.Clear();
            this.cmd.Parameters.Clear();

            this.cmd.CommandText = @"SELECT `campId`,`grain`,`boxCount`,`buildValue` ,`battleScore`FROM `camp_coin`;";
            this.cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = this.cmd.ExecuteReader();
                while(reader.Read())
                {
                    int camp = reader.GetInt32(0);
                    int grain = reader.GetInt32(1);
                    int boxcount = reader.GetInt32(2);
                    int buildValue = reader.GetInt32(3);
                    int battleScore = reader.GetInt32(4);
                    Dictionary<CampCoin, int> campCoin = new Dictionary<CampCoin, int>();
                    campCoin.Add(CampCoin.Grain, grain);
                    campCoin.Add(CampCoin.BoxCount, boxcount);
                    campCoin.Add(CampCoin.BuildValue, buildValue);
                    campCoin.Add(CampCoin.BattleScore, battleScore);
                    CampCoins.Add(camp, campCoin);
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

    public class QueryUpdateCampCoins : AbstractDBQuery
    {
        public int Camp;
        Dictionary<CampCoin, int> currenciesList;
        public QueryUpdateCampCoins(int camp, Dictionary<CampCoin, int> currenciesList)
        {
            Camp = camp;
            this.currenciesList = currenciesList;
        }

        public override bool Execute()
        {
            m_result = 0;
            this.cmd.Parameters.Clear();

            this.cmd.CommandText = @"update camp_coin set `grain`=@Grain ,`boxCount`=@BoxCount,`buildValue`=@BuildValue,`battleScore`=@BattleScore  where campId=@campId;";
            this.cmd.CommandType = System.Data.CommandType.Text;

            cmd.Parameters.AddWithValue("@campId", Camp);
            foreach (var item in currenciesList)
            {
                cmd.Parameters.AddWithValue($"@{item.Key.ToString()}", item.Value);
            }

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
                if (reader != null)
                {
                    reader.Close();
                }
               //conn.Close();
            }
            return true;
        }

    }

  
}
