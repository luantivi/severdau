using EnumerateUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using ServerShared;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryInsertWuhunResonanceInfo : AbstractDBQuery
    {
        int ownerUid;
        int gridIndex;

        public QueryInsertWuhunResonanceInfo(int ownerUid, int gridIndex)
        {
            this.ownerUid = ownerUid;
            this.gridIndex = gridIndex;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO wuhun_resonance (owner_uid,grid_index) VALUES (@ownerUid,@gridIndex);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@gridIndex", gridIndex);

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

    public class QueryInsertDefaultWuhunResonanceInfos : AbstractDBQuery
    {
        public int ownerUid;
        public int gridCount;

        public QueryInsertDefaultWuhunResonanceInfos(int uid,int gridCount)
        {
            this.ownerUid = uid;
            this.gridCount = gridCount;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            string itemString = "";
            if (gridCount > 0)
            {
                itemString = @"INSERT INTO wuhun_resonance (owner_uid,grid_index) VALUES ";

                for (int i = 1; i <= gridCount; ++i)
                {
                    if (i == gridCount)
                    {
                        // 最后一条记录以分号结尾
                        itemString += String.Format("({0},{1});",
                            ownerUid, i);
                    }
                    else
                    {
                        itemString += String.Format("({0},{1}),",
                            ownerUid,i);
                    }
                }
                cmd.CommandText = itemString;
                cmd.CommandType = System.Data.CommandType.Text;
            }

            try
            {
                if (gridCount > 0)
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            return true;
        }
    }




    public class QueryUpdateResonanceCdTime : AbstractDBQuery
    {
        int ownerUid;
        DateTime cdTime;
        int gridIndex;

        public QueryUpdateResonanceCdTime(int ownerUid, int gridIndex, DateTime cdTime)
        {
            this.ownerUid = ownerUid;
            this.gridIndex = gridIndex;
            this.cdTime = cdTime;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE wuhun_resonance SET cdTime=@cdTime WHERE owner_uid=@ownerUid and grid_index=@gridIndex;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@gridIndex", gridIndex);
            cmd.Parameters.AddWithValue("@cdTime", cdTime);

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

    public class QueryUpdateResonanceListInfo : AbstractDBQuery
    {
        int ownerUid;
        DateTime cdTime;
        int gridIndex;
        ResonanceHeroInfo hero;

        public QueryUpdateResonanceListInfo(int ownerUid, int gridIndex, DateTime cdTime, ResonanceHeroInfo hero = null)
        {
            this.ownerUid = ownerUid;
            this.gridIndex = gridIndex;
            this.cdTime = cdTime;
            this.hero = hero;
        }

        public override bool Execute()
        {

            cmd.CommandText = @"UPDATE `wuhun_resonance` SET cdTime=@cdTime,hero_id=@heroId,level=@level,exp=@exp,awaken_level=@awakenLevel
                                    WHERE owner_uid=@ownerUid AND grid_index=@gridIndex;";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@gridIndex", gridIndex);
            cmd.Parameters.AddWithValue("@cdTime", cdTime);

            if (hero == null)
            {
                //cmd.CommandText = string.Format(@"UPDATE `wuhun_resonance` SET cdTime=@cdTime WHERE owner_uid=@ownerUid and grid_index=@gridIndex;");
                cmd.Parameters.AddWithValue("@heroId", 0);
                cmd.Parameters.AddWithValue("@level", 0);
                cmd.Parameters.AddWithValue("@exp", 0);
                cmd.Parameters.AddWithValue("@awakenLevel", 0);
                //cmd.Parameters.AddWithValue("@equipIndex", 0);
                //cmd.Parameters.AddWithValue("@state", 0);
                //cmd.Parameters.AddWithValue("@titleLevel", 0);
                //cmd.Parameters.AddWithValue("@strength", 0);
                //cmd.Parameters.AddWithValue("@physical", 0);
                //cmd.Parameters.AddWithValue("@agility", 0);
                //cmd.Parameters.AddWithValue("@outburst", 0);
                //cmd.Parameters.AddWithValue("@stepsLevel", 0);
                //cmd.Parameters.AddWithValue("@isGod", 0);
            }
            else
            {
                cmd.Parameters.AddWithValue("@heroId", hero.Id);
                cmd.Parameters.AddWithValue("@level", hero.Level);
                cmd.Parameters.AddWithValue("@exp", hero.Exp);
                cmd.Parameters.AddWithValue("@awakenLevel", hero.AwakenLevel);
                //cmd.Parameters.AddWithValue("@equipIndex", hero.EquipIndex);
                //cmd.Parameters.AddWithValue("@state", (int)hero.State);
                //cmd.Parameters.AddWithValue("@titleLevel", hero.TitleLevel);
                //cmd.Parameters.AddWithValue("@strength", hero.TalentMng.StrengthNum);
                //cmd.Parameters.AddWithValue("@physical", hero.TalentMng.PhysicalNum);
                //cmd.Parameters.AddWithValue("@agility", hero.TalentMng.AgilityNum);
                //cmd.Parameters.AddWithValue("@outburst", hero.TalentMng.OutburstNum);
                //cmd.Parameters.AddWithValue("@stepsLevel", hero.StepsLevel);
                //cmd.Parameters.AddWithValue("@isGod", hero.IsGod);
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
               //conn.Close();
            }
            return true;
        }
    }


    public class QueryLoadResonanceInfo : AbstractDBQuery
    {
        private int ownerUid;

        public Dictionary<int, ResonanceGridInfo> ResonanceInfoDic;

        public QueryLoadResonanceInfo(int ownerUid)
        {
            this.ownerUid = ownerUid;
            this.ResonanceInfoDic = new Dictionary<int, ResonanceGridInfo>();
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT grid_index,cdtime,hero_id,level,awaken_level,exp  FROM `wuhun_resonance` WHERE owner_uid = @ownerUid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ResonanceGridInfo gridinfo = new ResonanceGridInfo(0);
                    gridinfo.Index = reader.GetInt32(0);
                    gridinfo.GridCdTime = Convert.ToDateTime(reader.GetString(1));

                    gridinfo.RollbackInfo.Id = reader.GetInt32(2);
                    gridinfo.RollbackInfo.Level = reader.GetInt32(3);
                    gridinfo.RollbackInfo.AwakenLevel = reader.GetInt32(4);
                    gridinfo.RollbackInfo.Exp = reader.GetInt32(5);


                    //gridinfo.RollbackInfo.EquipIndex = reader.GetInt32(3);
                    //gridinfo.RollbackInfo.SetState(reader.GetInt32(4));
                    //gridinfo.RollbackInfo.TitleLevel = reader.GetInt32(6);
                    //gridinfo.RollbackInfo.StrengthNum = reader.GetInt32(7);
                    //gridinfo.RollbackInfo.PhysicalNum = reader.GetInt32(8);
                    //gridinfo.RollbackInfo.AgilityNum = reader.GetInt32(9);
                    //gridinfo.RollbackInfo.OutburstNum = reader.GetInt32(10);

                    //gridinfo.RollbackInfo.StepsLevel = reader.GetInt32(12);
                    //gridinfo.RollbackInfo.IsGod = reader.GetBoolean(14);

                    //gridinfo.HeroInfoBak.Id = reader.GetInt32(2);
                    //gridinfo.HeroInfoBak.EquipIndex = reader.GetInt32(3);
                    //gridinfo.HeroInfoBak.SetState(reader.GetInt32(4));
                    //gridinfo.HeroInfoBak.Level = reader.GetInt32(5);
                    //gridinfo.HeroInfoBak.TitleLevel = reader.GetInt32(6);

                    //HeroTitleModel title = HeroLibrary.GetHeroTitle(gridinfo.HeroInfoBak.TitleLevel);
                    //if (title != null)
                    //{
                    //    //增加天赋点
                    //    gridinfo.HeroInfoBak.InitTalentManager(title.TotalTalent, reader.GetInt32(7), reader.GetInt32(8), reader.GetInt32(9), reader.GetInt32(10));
                    //}
                    //else
                    //{
                    //    gridinfo.HeroInfoBak.InitTalentManager(0, 0, 0, 0, 0);
                    //}
                    //gridinfo.HeroInfoBak.AwakenLevel = reader.GetInt32(11);
                    //gridinfo.HeroInfoBak.StepsLevel = reader.GetInt32(12);
                    //gridinfo.HeroInfoBak.Exp = reader.GetInt32(13);
                    //gridinfo.HeroInfoBak.IsGod = reader.GetBoolean(14);


                    ResonanceInfoDic.Add(gridinfo.Index, gridinfo);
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
}
