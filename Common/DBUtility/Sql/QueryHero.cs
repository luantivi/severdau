using EnumerateUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using ServerShared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadHero : AbstractDBQuery
    {
        private int uid;
        private string whereSql;
        private List<HeroInfo> heroList = new List<HeroInfo>();
        public List<HeroInfo> HeroList
        { get { return heroList; } }

        public QueryLoadHero(int uid, string whereSql = "")
        {
            this.uid = uid;
            this.whereSql = whereSql;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = $@"SELECT hero_id, equip_index, state, level, title_level, strength, physical, agility, outburst, awaken_level, steps_level, exp, isGod,resonance_index,soul_skill_level,
            defensive_queue_num,defensive_position_num,cross_queue_num,cross_position_num,theme_queue_num,theme_position_num,cross_boss_queue_num,cross_boss_position_num,carnival_boss_queue_num,carnival_boss_position_num,cross_challenge_queue_num,cross_challenge_position_num
             FROM `hero` WHERE owner_uid = @uid {whereSql};";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    HeroInfo info = new HeroInfo();
                    info.Id = reader.GetInt32(0);
                    info.EquipIndex = reader.GetInt32(1);
                    info.SetState(reader.GetInt32(2));
                    info.Level = reader.GetInt32(3);

                    info.TitleLevel = reader.GetInt32(4);

                    HeroTitleModel title = HeroLibrary.GetHeroTitle(info.TitleLevel);
                    if (title != null)
                    {
                        //增加天赋点
                        info.InitTalentManager(title.TotalTalent, reader.GetInt32(5), reader.GetInt32(6), reader.GetInt32(7), reader.GetInt32(8));
                    }
                    else
                    {
                        info.InitTalentManager(0, 0, 0, 0, 0);
                    }
                    info.AwakenLevel = reader.GetInt32(9);
                    info.StepsLevel = reader.GetInt32(10);
                    info.Exp = reader.GetInt32(11);
                    info.IsGod = reader.GetBoolean(12);
                    info.ResonanceIndex = reader.GetInt32(13);
                    info.SoulSkillLevel = reader.GetInt32(14);
                    info.DefensiveQueueNum = reader.GetInt32(15);
                    info.DefensivePositionNum = reader.GetInt32(16);
                    info.CrossQueueNum = reader.GetInt32(17);
                    info.CrossPositionNum = reader.GetInt32(18);
                    info.ThemeBossQueueNum = reader.GetInt32(19);
                    info.ThemeBossPositionNum = reader.GetInt32(20);
                    info.CrossBossQueueNum = reader.GetInt32(21);
                    info.CrossBossPositionNum = reader.GetInt32(22);
                    info.CarnivalBossQueueNum = reader.GetInt32(23);
                    info.CarnivalBossPositionNum = reader.GetInt32(24);
                    info.CrossChallengeQueueNum = reader.GetInt32(25);
                    info.CrossChallengePositionNum = reader.GetInt32(26);
                    heroList.Add(info);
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

    //public class QueryLoadHeroByHeroIds : AbstractDBQuery
    //{
    //    private int uid;
    //    private List<int> heroIds = new List<int>();

    //    private List<HeroInfo> heroList = new List<HeroInfo>();
    //    public List<HeroInfo> HeroList
    //    { get { return heroList; } }

    //    public QueryLoadHeroByHeroIds(int uid, List<int> heroIds)
    //    {
    //        this.uid = uid;
    //        this.heroIds = heroIds;
    //    }

    //    public override bool Execute()
    //    {
    //        m_result = 0;
    //        cmd.Parameters.Clear();

    //        if (heroIds.Count > 0)
    //        {
    //            string ids = string.Empty;
    //            foreach (var item in heroIds)
    //            {
    //                ids += "," + item;
    //            }
    //            ids = ids.Substring(1);

    //            cmd.CommandText = @"SELECT hero_id, equip_index, state, level, title_level, strength, physical, agility, outburst, awaken_level, steps_level, exp, isGod,resonance_index,soul_skill_level,defensive_queue_num,defensive_position_num,cross_queue_num,cross_position_num,cross_challenge_queue_num,cross_challenge_position_num
    //         FROM `hero` WHERE owner_uid = @uid AND (equip_index > 0 OR hero_id in (" + ids + "));";
    //        }
    //        else
    //        {
    //            cmd.CommandText = @"SELECT hero_id, equip_index, state, level, title_level, strength, physical, agility, outburst, awaken_level, steps_level, exp, isGod,resonance_index,soul_skill_level,defensive_queue_num,defensive_position_num,cross_queue_num,cross_position_num,cross_challenge_queue_num,cross_challenge_position_num
    //         FROM `hero` WHERE owner_uid = @uid AND equip_index > 0;";
    //        }


    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@uid", uid);

    //        try
    //        {
    //            reader = cmd.ExecuteReader();
    //            while (reader.Read())
    //            {
    //                HeroInfo info = new HeroInfo();
    //                info.Id = reader.GetInt32(0);
    //                info.EquipIndex = reader.GetInt32(1);
    //                info.SetState(reader.GetInt32(2));
    //                info.Level = reader.GetInt32(3);

    //                info.TitleLevel = reader.GetInt32(4);
    //                HeroTitleModel title = HeroLibrary.GetHeroTitle(info.TitleLevel);
    //                if (title != null)
    //                {
    //                    //增加天赋点
    //                    info.InitTalentManager(title.TotalTalent, reader.GetInt32(5), reader.GetInt32(6), reader.GetInt32(7), reader.GetInt32(8));
    //                }
    //                else
    //                {
    //                    info.InitTalentManager(0, 0, 0, 0, 0);
    //                }
    //                info.AwakenLevel = reader.GetInt32(9);
    //                info.StepsLevel = reader.GetInt32(10);
    //                info.Exp = reader.GetInt32(11);
    //                info.IsGod = reader.GetBoolean(12);
    //                info.ResonanceIndex = reader.GetInt32(13);
    //                info.SoulSkillLevel = reader.GetInt32(14);
    //                info.DefensiveQueueNum = reader.GetInt32(15);
    //                info.DefensivePositionNum = reader.GetInt32(16);
    //                info.CrossQueueNum = reader.GetInt32(17);
    //                info.CrossPositionNum = reader.GetInt32(18);
    //                info.CrossChallengeQueueNum = reader.GetInt32(19);
    //                info.CrossChallengePositionNum = reader.GetInt32(20);
    //                heroList.Add(info);
    //            }
    //            m_result = 1;
    //        }
    //        catch (Exception e)
    //        {
    //            m_result = -1;
    //            ErrorText = ErrorLogText(e);
    //            return false;
    //        }
    //        finally
    //        {
    //            if (reader != null)
    //            {
    //                reader.Close();
    //            }
    //            //conn.Close();
    //        }
    //        return true;
    //    }

    //}

    public class QueryUpdateHeroIndex : AbstractDBQuery
    {
        int uid;
        int heroId;
        int index;

        public QueryUpdateHeroIndex(int uid, int heroId, int index)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.index = index;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `hero` SET equip_index=@index WHERE owner_uid=@uid and hero_id=@heroId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@index", index);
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

    public class QueryUpdateHeroResonance : AbstractDBQuery
    {
        int uid;
        int heroId;
        int resonanceIndex;

        public QueryUpdateHeroResonance(int uid, int heroId, int resonanceIndex)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.resonanceIndex = resonanceIndex;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `hero` SET resonance_index=@resonanceIndex WHERE owner_uid=@uid and hero_id=@heroId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@resonanceIndex", resonanceIndex);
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






    public class QueryUpdateHeroFollower : AbstractDBQuery
    {
        int uid;
        int heroId;
        public QueryUpdateHeroFollower(int uid, int heroId)
        {
            this.uid = uid;
            this.heroId = heroId;
        }
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `character` SET `follower`=@heroId WHERE `uid`=@uid ;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@uid", uid);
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

    public class QueryUpdateMainHero : AbstractDBQuery
    {
        int uid, godType;
        string heroInfo;
        public QueryUpdateMainHero(int uid, string heroInfo,int godType)
        {
            this.uid = uid;
            this.heroInfo = heroInfo;
            this.godType = godType;
        }
        public override bool Execute()
        {
            //cmd.CommandText = string.Format(@"UPDATE `character` SET `follower`=@heroId WHERE `uid`=@uid ;");
            //cmd.CommandType = System.Data.CommandType.Text;
            //cmd.Parameters.AddWithValue("@heroId", heroId);
            //cmd.Parameters.AddWithValue("@uid", uid);
            cmd.CommandText = @"UPDATE `character` SET `hero`=@hero,`godType`=@godType WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@godType", godType);
            cmd.Parameters.AddWithValue("@hero", heroInfo);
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

    public class QueryUpdateMainHeroGodType : AbstractDBQuery
    {
        int uid, godType;
        public QueryUpdateMainHeroGodType(int uid, int godType)
        {
            this.uid = uid;
            this.godType = godType;
        }
        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET `godType`=@godType WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@godType", godType);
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


    public class QueryInsertHeroInfo : AbstractDBQuery
    {
        int pcUid;
        HeroInfo hero;

        public QueryInsertHeroInfo(int pc_uid, HeroInfo hero)
        {
            pcUid = pc_uid;
            this.hero = hero;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `hero` (`owner_uid`,`hero_id`,`equip_index`,`state`,`level`,`awaken_level`,`title_level`,`steps_level`,`strength`,`physical`,`agility`,`outburst`,`exp`,`isGod`,`resonance_index`,`soul_skill_level`,`defensive_queue_num`,`defensive_position_num`,`cross_queue_num`,`cross_position_num`,`theme_queue_num`,`theme_position_num`,`cross_boss_queue_num`,`cross_boss_position_num`,`carnival_boss_queue_num`,`carnival_boss_position_num`) VALUES (@pcUid,@heroId,@equipIndex,@state,@level,@awakenLevel,@titleLevel,@stepsLevel,@strength,@physical,@agility,@outburst,@exp,@isGod,@resonanceIndex,@soulSkillLevel,@defensiveQueueNum,@defensivePositionNum,@crossQueueNum,@crossPositionNum,@themeQueueNum,@themePositionNum,@crossBossQueueNum,@crossBossPositionNum,@carnivalBossQueueNum,@carnivalBossPositionNum);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@heroId", hero.Id);
            cmd.Parameters.AddWithValue("@equipIndex", hero.EquipIndex);
            cmd.Parameters.AddWithValue("@state", (int)hero.State);
            cmd.Parameters.AddWithValue("@level", hero.Level);
            cmd.Parameters.AddWithValue("@awakenLevel", hero.AwakenLevel);
            cmd.Parameters.AddWithValue("@titleLevel", hero.TitleLevel);
            cmd.Parameters.AddWithValue("@strength", hero.TalentMng.StrengthNum);
            cmd.Parameters.AddWithValue("@physical", hero.TalentMng.PhysicalNum);
            cmd.Parameters.AddWithValue("@agility", hero.TalentMng.AgilityNum);
            cmd.Parameters.AddWithValue("@outburst", hero.TalentMng.OutburstNum);
            cmd.Parameters.AddWithValue("@stepsLevel", hero.StepsLevel);
            cmd.Parameters.AddWithValue("@exp", hero.Exp);
            cmd.Parameters.AddWithValue("@isGod", hero.IsGod);
            cmd.Parameters.AddWithValue("@resonanceIndex", hero.ResonanceIndex);
            cmd.Parameters.AddWithValue("@soulSkillLevel", hero.SoulSkillLevel);
            cmd.Parameters.AddWithValue("@defensiveQueueNum", hero.DefensiveQueueNum);
            cmd.Parameters.AddWithValue("@defensivePositionNum", hero.DefensivePositionNum);
            cmd.Parameters.AddWithValue("@crossQueueNum", hero.CrossQueueNum);
            cmd.Parameters.AddWithValue("@crossPositionNum", hero.CrossPositionNum);
            cmd.Parameters.AddWithValue("@themeQueueNum", hero.ThemeBossQueueNum);
            cmd.Parameters.AddWithValue("@themePositionNum", hero.ThemeBossPositionNum);
            cmd.Parameters.AddWithValue("@crossBossQueueNum", hero.CrossBossQueueNum);
            cmd.Parameters.AddWithValue("@crossBossPositionNum", hero.CrossBossPositionNum);
            cmd.Parameters.AddWithValue("@carnivalBossQueueNum", hero.CarnivalBossQueueNum);
            cmd.Parameters.AddWithValue("@carnivalBossPositionNum", hero.CarnivalBossPositionNum);
            cmd.Parameters.AddWithValue("@crossChallengeQueueNum", hero.CrossChallengeQueueNum);
            cmd.Parameters.AddWithValue("@crossChallengePositionNum", hero.CrossChallengePositionNum);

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

    public class QueryUpdateHeroInfo : AbstractDBQuery
    {
        int pcUid;
        HeroInfo hero;

        public QueryUpdateHeroInfo(int pc_uid, HeroInfo hero)
        {
            pcUid = pc_uid;
            this.hero = hero;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `hero` SET equip_index=@equipIndex,state=@state,level=@level,title_level=@titleLevel,exp=@exp,
                                    strength=@strength,physical=@physical,agility=@agility,outburst=@outburst,awaken_level=@awakenLevel,steps_level=@stepsLevel,
isGod=@isGod,resonance_index = @resonanceIndex,soul_skill_level=@soulSkillLevel,defensive_position_num=@defensivePositionNum,
defensive_queue_num=@defensiveQueueNum,cross_position_num=@crossPositionNum,cross_queue_num=@crossQueueNum,
theme_position_num=@themePositionNum,theme_queue_num=@themeQueueNum,cross_boss_position_num=@crossBossPositionNum,
cross_boss_queue_num=@crossBossQueueNum,carnival_boss_position_num=@carnivalBossPositionNum,carnival_boss_queue_num=@carnivalBossQueueNum,
cross_challenge_queue_num=@crossChallengeQueueNum,cross_challenge_position_num=@crossChallengePositionNum
                                    WHERE owner_uid=@pcUid AND hero_id=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@heroId", hero.Id);
            cmd.Parameters.AddWithValue("@equipIndex", hero.EquipIndex);
            cmd.Parameters.AddWithValue("@state", (int)hero.State);
            cmd.Parameters.AddWithValue("@level", hero.Level);
            cmd.Parameters.AddWithValue("@titleLevel", hero.TitleLevel);
            cmd.Parameters.AddWithValue("@exp", hero.Exp);
            cmd.Parameters.AddWithValue("@strength", hero.TalentMng.StrengthNum);
            cmd.Parameters.AddWithValue("@physical", hero.TalentMng.PhysicalNum);
            cmd.Parameters.AddWithValue("@agility", hero.TalentMng.AgilityNum);
            cmd.Parameters.AddWithValue("@outburst", hero.TalentMng.OutburstNum);
            cmd.Parameters.AddWithValue("@awakenLevel", hero.AwakenLevel);
            cmd.Parameters.AddWithValue("@stepsLevel", hero.StepsLevel);
            cmd.Parameters.AddWithValue("@isGod", hero.IsGod);
            cmd.Parameters.AddWithValue("@resonanceIndex", hero.ResonanceIndex);
            cmd.Parameters.AddWithValue("@soulSkillLevel", hero.SoulSkillLevel);
            cmd.Parameters.AddWithValue("@defensiveQueueNum", hero.DefensiveQueueNum);
            cmd.Parameters.AddWithValue("@defensivePositionNum", hero.DefensivePositionNum);
            cmd.Parameters.AddWithValue("@crossQueueNum", hero.CrossQueueNum);
            cmd.Parameters.AddWithValue("@crossPositionNum", hero.CrossPositionNum);
            cmd.Parameters.AddWithValue("@themeQueueNum", hero.ThemeBossQueueNum);
            cmd.Parameters.AddWithValue("@themePositionNum", hero.ThemeBossPositionNum);
            cmd.Parameters.AddWithValue("@crossBossQueueNum", hero.CrossBossQueueNum);
            cmd.Parameters.AddWithValue("@crossBossPositionNum", hero.CrossBossPositionNum);
            cmd.Parameters.AddWithValue("@carnivalBossQueueNum", hero.CarnivalBossQueueNum);
            cmd.Parameters.AddWithValue("@carnivalBossPositionNum", hero.CarnivalBossPositionNum);
            cmd.Parameters.AddWithValue("@crossChallengeQueueNum", hero.CrossChallengeQueueNum);
            cmd.Parameters.AddWithValue("@crossChallengePositionNum", hero.CrossChallengePositionNum);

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
            //finally
            //{
            //   //conn.Close();
            //}
            return true;
        }


        public class QueryUpdateHeroIsGod : AbstractDBQuery
        {
            int uid, heroId;
            bool isGod;

            public QueryUpdateHeroIsGod(int uid, int heroId, bool isGod)
            {
                this.uid = uid;
                this.heroId = heroId;
                this.isGod = isGod;
            }

            public override bool Execute()
            {
                m_result = 0;
                cmd.Parameters.Clear();

                cmd.CommandText = "UPDATE `hero` SET isGod=@isGod WHERE uid=@uid and heroId=@heroId;";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@uid", uid);
                cmd.Parameters.AddWithValue("@heroId", heroId);
                cmd.Parameters.AddWithValue("@isGod", isGod);

                try
                {
                    cmd.ExecuteNonQuery();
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
    }

    public class QueryUpdateHeroCrossChallengeInfo : AbstractDBQuery
    {
        int pcUid;
        HeroInfo hero;

        public QueryUpdateHeroCrossChallengeInfo(int pc_uid, HeroInfo hero)
        {
            pcUid = pc_uid;
            this.hero = hero;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `hero` SET cross_challenge_queue_num=@crossChallengeQueueNum,cross_challenge_position_num=@crossChallengePositionNum
                                    WHERE owner_uid=@pcUid AND hero_id=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@heroId", hero.Id);
            cmd.Parameters.AddWithValue("@crossChallengeQueueNum", hero.CrossChallengeQueueNum);
            cmd.Parameters.AddWithValue("@crossChallengePositionNum", hero.CrossChallengePositionNum);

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
            //finally
            //{
            //   //conn.Close();
            //}
            return true;
        }

    }
}
