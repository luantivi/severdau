using ServerModels;
using ServerShared;
using System;
using System.Collections.Generic;
using System.Linq;
using DataProperty;
using EnumerateUtility;

namespace DBUtility
{
    public class QueryGMCharacterBase : AbstractDBQuery
    {
        public CharAllInfo charAllInfo;

        public QueryGMCharacterBase(int uid, string name)
        {
            charAllInfo = new CharAllInfo();
            charAllInfo.uid = uid;
            charAllInfo.name = name;
        }

        public override bool Execute()
        {
            m_result = 0;
            if (charAllInfo.uid > 0)
            {
                cmd.CommandText =
                    @"SELECT `uid`,`accountName`,`charName`,`level`,`sex`,`camp`,`battlePower`,`createdTime`,`lastLoginTime`,`lastOfflineTime`,`freezeState`,`freezeTime`,`freezeReason`,`silenceTime`,`silenceReason` FROM `character` WHERE `uid`=@uid;
                                                              SELECT `accumulate_total` FROM `recharge` WHERE pc_uid = @uid";
                cmd.Parameters.AddWithValue("@uid", charAllInfo.uid);
            }
            else
            {
                cmd.CommandText =
                    @"SELECT `uid`,`accountName`,`charName`,`level`,`sex`,`camp`,`battlePower`,`createdTime`,`lastLoginTime`,`lastOfflineTime`,`freezeState`,`freezeTime`,`freezeReason`,`silenceTime`,`silenceReason` FROM `character` WHERE `charName`=@name limit 1;";
                cmd.Parameters.AddWithValue("@name", charAllInfo.name);
            }

            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                reader.Read();
                if (reader.HasRows)
                {
                    if (charAllInfo.uid == 0)
                    {
                        charAllInfo.uid = reader.GetInt32(0);
                        cmd.Parameters.AddWithValue("@uid", charAllInfo.uid);
                    }

                    charAllInfo.accountName = reader.GetString(1);
                    charAllInfo.name = reader.GetString(2);
                    charAllInfo.level = reader.GetInt32(3);
                    charAllInfo.sex = reader.GetInt32(4);
                    charAllInfo.camp = reader.GetInt32(5);
                    charAllInfo.battlePower = reader.GetInt32(6);
                    charAllInfo.timeCreated = reader.GetString(7);
                    charAllInfo.lastLoginTime = reader.GetString(8);
                    charAllInfo.lastOfflineTime = reader.GetString(9);
                    charAllInfo.freezeState = reader.GetInt32(10);
                    charAllInfo.freezeTime = reader.GetString(11);
                    charAllInfo.freezeReason = reader.GetString(12);
                    charAllInfo.silenceTime = reader.GetString(13);
                    charAllInfo.silenceReason = reader.GetString(14);

                    if (reader.NextResult())
                    {
                        if (reader.Read())
                        {
                            charAllInfo.accumulateTotal = reader.GetInt32(0);
                        }
                    }

                    reader.Close();
                }
                else
                {
                    // 未找到
                    m_result = null;
                    return true;
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText =
                "SELECT `exp`,`gold`,`diamond`,`soulCrystal`,`soulPower`,`soulDust`,`soulBreath`,`friendlyHeart`,`arenaCoin`,`secretAreaCoin`,`spaceTimePower`,`smeltCoin` FROM `character_resource` WHERE `uid` = @uid;";
            try
            {
                //conn.Open();
                reader = cmd.ExecuteReader();
                reader.Read();
                if (reader.HasRows)
                {
                    charAllInfo.exp = reader.GetInt32(0);
                    charAllInfo.gold = reader.GetInt32(1);
                    charAllInfo.diamond = reader.GetInt32(2);
                    charAllInfo.soulCrystal = reader.GetInt32(3);
                    charAllInfo.soulPower = reader.GetInt32(4);
                    charAllInfo.soulDust = reader.GetInt32(5);
                    charAllInfo.soulBreath = reader.GetInt32(6);
                    charAllInfo.friendlyHeart = reader.GetInt32(7);
                    charAllInfo.arenaCoin = reader.GetInt32(8);
                    charAllInfo.secretAreaCoin = reader.GetInt32(9);
                    charAllInfo.spaceTimePower = reader.GetInt32(10);
                    charAllInfo.smeltCoin = reader.GetInt32(11);
                }

                reader.Close();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            m_result = charAllInfo;
            return true;
        }
    }

    public class QueryGMHeroList : AbstractDBQuery
    {
        public HeroList HeroList;

        public QueryGMHeroList(int uid)
        {
            HeroList = new HeroList();
            HeroList.uid = uid;
        }

        override public bool Execute()
        {
            cmd.CommandText =
                string.Format(
                    @"SELECT `hero_id`,`equip_index`,`state`,`level`,`exp`,`awaken_level`,`title_level`,`steps_level`,`strength`,`physical`,`agility`,`outburst`,`isGod` FROM `hero` WHERE `owner_uid` = @uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", HeroList.uid);
            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Hero hero = new Hero();
                    hero.id = reader.GetInt32(0);
                    hero.equipIndex = reader.GetInt32(1);
                    hero.state = reader.GetInt32(2);
                    hero.level = reader.GetInt32(3);
                    hero.exp = reader.GetInt32(4);
                    hero.awakenLevel = reader.GetInt32(5);
                    hero.titleLevel = reader.GetInt32(5);
                    hero.stepsLevel = reader.GetInt32(6);
                    hero.strength = reader.GetInt32(7);
                    hero.physical = reader.GetInt32(8);
                    hero.agility = reader.GetInt32(9);
                    hero.outburst = reader.GetInt32(10);
                    hero.isGod = reader.GetBoolean(11);
                    HeroList.list.Add(hero);
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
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

    //public class QueryGMCharacterResource : AbstractDBQuery
    //{
    //    private int uid;
    //    public int Exp;
    //    public int Gold;
    //    public int Diamond;
    //    public int LadderScore;
    //    public QueryGMCharacterResource(int pc_uid)
    //    {
    //        this.uid = pc_uid;
    //    }

    //    public override bool Execute()
    //    {
    //        m_result = 0;
    //        cmd.CommandText = @"SELECT Exp,Gold,Diamond,LadderScore FROM `character_resource` WHERE pc_uid = @pc_uid ;";
    //        cmd.CommandType = System.Data.CommandType.Text;
    //        cmd.Parameters.AddWithValue("@pc_uid", uid);

    //        try
    //        {
    //            reader = cmd.ExecuteReader();
    //            while (reader.Read())
    //            {
    //                Exp = reader.GetInt32(0);
    //                Gold = reader.GetInt32(1);
    //                Diamond = reader.GetInt32(2);
    //                LadderScore = reader.GetInt32(3);
    //                m_result = 1;
    //            }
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
    //           //conn.Close();
    //        }
    //        return true;
    //    }
    //}

    public class QueryCharacterList : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int accountId;

        public QueryCharacterList(int account_id)
        {
            accountId = account_id;
        }

        //List<MSG_MG_CHARACTER_LIST.Types.CharSimpleInfo> list = new List<MSG_MG_CHARACTER_LIST.Types.CharSimpleInfo>();
        override public bool Execute()
        {
            cmd.CommandText =
                "SELECT a.uid, a.charName, a.jobID, b.Exp from `character` AS a INNER JOIN `character_resource` as b ON a.accountID = @accountId AND a.uid = b.pc_uid ORDER BY a.power DESC LIMIT 4;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@accountId", accountId);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    //MSG_MG_CHARACTER_LIST.Types.CharSimpleInfo info = new MSG_MG_CHARACTER_LIST.Types.CharSimpleInfo();
                    //info.Uid = reader.GetInt32(0);
                    //info.Name = reader.GetString(1);
                    //string job = reader.GetString(2);
                    //uint exp = reader.GetUInt32(3);
                    //info.Level = Calc.GetPCLevel(job, exp);
                    //list.Add(info);
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            //m_result = list;
            return true;
        }
    }

    public class QueryCharacterInfo : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int uid;

        string name = "";

        //MSG_MG_CHARACTER_INFO response;
        public QueryCharacterInfo(int uid, string name)
        {
            //MSG_MG_CHARACTER_INFO response
            this.uid = uid;
            this.name = name;
            //this.response = response;
        }

        //List<MSG_MG_CHARACTER_LIST.Types.CharSimpleInfo> list = new List<MSG_MG_CHARACTER_LIST.Types.CharSimpleInfo>();
        override public bool Execute()
        {
            if (uid > 0)
            {
                cmd.CommandText =
                    @"SELECT uid,charName,power,time_created,camp,jobID,lastLoginTime,Exp,GOLD,Diamond,UsedDiamond,Prestige
                                                    FROM character_resource_counter_view WHERE uid=@uid ;";
                cmd.Parameters.AddWithValue("@uid", uid);
            }
            else
            {
                cmd.CommandText =
                    @"SELECT uid,charName,power,time_created,camp,jobID,lastLoginTime,Exp,GOLD,Diamond,UsedDiamond,Prestige
                                                    FROM character_resource_counter_view WHERE charName=@name limit 1 ;";
                cmd.Parameters.AddWithValue("@name", name);
            }

            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                reader.Read();
                if (reader.HasRows)
                {
                    //response.Uid = reader.GetInt32(0);
                    //if (uid == 0)
                    //{
                    //    uid = response.Uid;
                    //    cmd.Parameters.AddWithValue("@uid", uid);
                    //}
                    //response.Name = reader.GetString(1);
                    //response.Power = reader.GetInt32(2);
                    //response.TimeCreated = reader.GetString(3);
                    //response.Camp = reader.GetInt32(4);
                    //response.Job = reader.GetString(5);
                    //if (response.Job[response.Job.Length - 1] == '2')
                    //{
                    //    // female
                    //    response.Sex = 1;
                    //}
                    //else
                    //{
                    //    // male
                    //    response.Sex = 0;
                    //}
                    //response.LastLoginTime = reader.GetString(6);
                    //uint exp = reader.GetUInt32(7);
                    //response.Level = Calc.GetPCLevel(response.Job, exp);
                    //response.Gold = reader.GetInt32(8);
                    //response.Diamond = reader.GetInt32(9);
                    //response.UsedDiamond = reader.GetInt32(10);
                    //response.Prestige = reader.GetInt32(11);
                    reader.Close();
                }
                else
                {
                    // 未找到
                    return true;
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            // 获取vip等级
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.CommandText = "SELECT accumulate_total FROM vip_recharge WHERE pc_uid = @uid;";
            try
            {
                conn.Open();
                reader = cmd.ExecuteReader();
                reader.Read();
                if (reader.HasRows)
                {
                    //response.Vip = RechargeLibrary.GetPcVip(reader.GetInt32(0)).Level;
                }

                reader.Close();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            // 获取家族名
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.CommandText =
                "SELECT a.`name` FROM family AS a INNER JOIN family_member AS b ON b.uid = @uid AND a.uid = b.fid;";
            try
            {
                conn.Open();
                reader = cmd.ExecuteReader();
                reader.Read();
                if (reader.HasRows)
                {
                    //response.Family = reader.GetString(0);
                }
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

            m_result = null;
            return true;
        }
    }


    public class QueryMovePlayer : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int uid;
        int mapId;
        float posX;
        float posY;

        public QueryMovePlayer(int uid, int map_id, float pos_x, float pos_y)
        {
            this.uid = uid;
            this.mapId = map_id;
            this.posX = pos_x;
            this.posY = pos_y;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET `mapId`=@mapId,`posX`=@posX,`posY`=@posY WHERE `uid` = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@mapId", mapId);
            cmd.Parameters.AddWithValue("@posX", posX);
            cmd.Parameters.AddWithValue("@posY", posY);
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            m_result = null;
            return true;
        }
    }


    public class QueryBag : AbstractDBQuery
    {
        private List<ItemInfo> list = new List<ItemInfo>();
        int ownerUid;

        public QueryBag(int owner_uid)
        {
            ownerUid = owner_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = "SELECT `uid`, `type_id`, `pileNum` FROM items WHERE owner_uid = @ownerUid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            try
            {
                reader = cmd.ExecuteReader();
                DateTime now = DateTime.Now;
                while (reader.Read())
                {
                    ItemInfo item = new ItemInfo();
                    item.Uid = reader.GetUInt64(0);
                    item.TypeId = reader.GetInt32(1);
                    item.PileNum = reader.GetInt32(2);
                    list.Add(item);
                }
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

            m_result = list;
            return true;
        }
    }

    public class QueryOrderState : AbstractDBQuery
    {
        int uid;
        string orderId;
        public string time;
        public int money;
        public int state;
        public int productId;
        public bool hasRecord = false;

        public QueryOrderState(int uid, string order_id)
        {
            this.uid = uid;
            this.orderId = order_id;
        }

        override public bool Execute()
        {
            cmd.CommandText =
                "SELECT  `money`, `time`, `state` ,`product_id` FROM `recharge_history` WHERE pc_uid=@uid AND order_id=@orderId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@orderId", orderId);
            try
            {
                reader = cmd.ExecuteReader();
                reader.Read();
                if (reader.HasRows)
                {
                    money = reader.GetInt32(0);
                    time = reader.GetString(1);
                    state = reader.GetInt32(2);
                    productId = reader.GetInt32(3);
                    hasRecord = true;
                }
            }
            catch (Exception e)
            {
                m_result = 0;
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

    public class QueryDeleteBagItem : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int ownerUid;
        UInt64 itemId;

        public QueryDeleteBagItem(int owner_uid, UInt64 item_id)
        {
            ownerUid = owner_uid;
            itemId = item_id;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"DELETE FROM `items` WHERE uid=@itemId AND owner_uid=@ownerUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@itemId", itemId);
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            m_result = null;
            return true;
        }
    }



    public class QueryInsertBadWord : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        string content;

        public QueryInsertBadWord(string content)
        {
            this.content = content;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"INSERT INTO sensitive_word (content) VALUES (@content)";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@content", content);
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            m_result = null;
            return true;
        }
    }

    public class QueryHKUserInfo : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int channelUid;

        public QueryHKUserInfo(int channel_uid)
        {
            this.channelUid = channel_uid;
        }

        //List<MSG_MG_HK_USER_INFO.Types.UserInfo> list = new List<MSG_MG_HK_USER_INFO.Types.UserInfo>();
        override public bool Execute()
        {
            // TODO sql需要二次修正
            cmd.CommandText =
                "SELECT a.uid, a.charName, a.jobID, a.power, b.Exp, b.Gold, b.Diamond from `character` AS a INNER JOIN `character_resource` as b ON a.accountName like '@channelUid$%' AND a.uid = b.pc_uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@channelUid", channelUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    //MSG_MG_HK_USER_INFO.Types.UserInfo info = new MSG_MG_HK_USER_INFO.Types.UserInfo();
                    //info.Uid = reader.GetInt32(0);
                    //info.Name = reader.GetString(1);
                    //string job = reader.GetString(2);
                    //info.Power = reader.GetInt32(3);
                    //uint exp = reader.GetUInt32(4);
                    //info.Level = DataUtility.Calc.GetPCLevel(job, exp);
                    //info.Gold = reader.GetInt32(5);
                    //info.Diamond = reader.GetInt32(6);
                    //list.Add(info);
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            //m_result = list;
            return true;
        }
    }

    public class QueryArenaInfo : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int uid;
        public int Rank = 0;
        public int HighestRank = 0;
        public int YesterdayRank = 0;
        public string Name = string.Empty;

        public QueryArenaInfo(int uid)
        {
            this.uid = uid;
        }

        override public bool Execute()
        {
            // TODO sql需要二次修正
            cmd.CommandText =
                string.Format(
                    "SELECT a.charName, b.rank, b.highest_rank, b.yesterday_rank FROM `character` AS a LEFT JOIN jjc_pc AS b on a.uid = b.uid WHERE a.uid = @uid");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (!reader.IsDBNull(0))
                    {
                        Name = reader.GetString(0);
                    }

                    if (!reader.IsDBNull(1))
                    {
                        Rank = reader.GetInt32(1);
                    }

                    if (!reader.IsDBNull(2))
                    {
                        HighestRank = reader.GetInt32(2);
                    }

                    if (!reader.IsDBNull(3))
                    {
                        YesterdayRank = reader.GetInt32(3);
                    }
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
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

    public class QueryGiftCode : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        public bool Received = false;
        int uid;
        int codeMode;
        string subCode;

        public QueryGiftCode(int uid, int code_mode, string sub_code)
        {
            this.uid = uid;
            codeMode = code_mode;
            subCode = sub_code;
        }

        override public bool Execute()
        {
            // TODO sql需要二次修正
            cmd.CommandText =
                string.Format(
                    @"SELECT pc_uid FROM activation_code_use WHERE pc_uid=@pc_uid AND code_mode=@code_mode AND sub_code=@sub_code LIMIT 1");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pc_uid", uid);
            cmd.Parameters.AddWithValue("@code_mode", codeMode);
            cmd.Parameters.AddWithValue("@sub_code", subCode);
            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Received = true;
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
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

    public class QueryGameCounterInfo : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int uid;

        public string Name = string.Empty;

        //public MSG_MG_GAME_COUNTER Msg = new MSG_MG_GAME_COUNTER();
        public QueryGameCounterInfo(int uid)
        {
            this.uid = uid;
        }

        override public bool Execute()
        {
            // TODO sql需要二次修正
            //            cmd.CommandText = string.Format(@"SELECT a.charName,b.CoinDungeonCount,b.ExpDungeonCount,b.TreasureDungeonCount,b.TeamNormalDungeonCount_1,b.TeamNormalDungeonCount_2,b.TeamNormalDungeonCount_3,
            //                                            b.TeamGuardDungeonCount,b.TeamBossDungeonCount,b.PveExpTime,b.PVPExp,b.PVPExpTime,b.FamilyBossCount,b.WeekDiamondObtainFreq,b.DiamondObtainFreq,
            //                                            d.challenged_time FROM `character` AS a LEFT JOIN game_counter AS b ON a.uid = b.pc_uid  LEFT JOIN wonderland_property AS c ON a.uid = c.pc_uid 
            //                                            LEFT JOIN jjc_pc AS d ON a.uid = d.uid WHERE a.uid = @uid");
            //            cmd.CommandType = System.Data.CommandType.Text;
            //            cmd.Parameters.AddWithValue("@uid", uid);
            //            try
            //            {
            //                reader = cmd.ExecuteReader();
            //                while (reader.Read())
            //                {
            //                    Msg.name = reader.GetString(0);
            //                    Msg.coinDungeonCount = reader.GetInt32(1);
            //                    Msg.expDungeonCount = reader.GetInt32(2);
            //                    Msg.treasureDunegonCount = reader.GetInt32(3);
            //                    Msg.teamNormalDungeonCount1 = reader.GetInt32(4);
            //                    Msg.teamNormalDunegonCount2 = reader.GetInt32(5);
            //                    Msg.teamNormalDunegonCount3 = reader.GetInt32(6);
            //                    Msg.teamGuardDungeonCount = reader.GetInt32(7);
            //                    Msg.teamBossDungeonCount = reader.GetInt32(8);
            //                    Msg.pveExpTime = reader.GetInt32(9);
            //                    Msg.pvpExp = reader.GetInt32(10);
            //                    Msg.pvpExpTime = reader.GetInt32(11);
            //                    Msg.familyBossCount = reader.GetInt32(12);
            //                    Msg.weekDiamondObtainFreq = reader.GetInt32(13);
            //                    Msg.diamondObtainFreq = reader.GetInt32(14);
            //                    Msg.challengeNumber = reader.GetInt32(15);
            //                }
            //            }
            //            catch (Exception e)
            //            {
            //                m_result = null;
            //                ErrorText = ErrorLogText(e);
            //                return true;
            //            }
            //            finally
            //            {
            //                if (reader != null)
            //                {
            //                    reader.Close();
            //                }
            //               //conn.Close();
            //            }
            return true;
        }
    }



    public class QueryItemTypeList : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int uid;

        int itemType;

        //MSG_MG_ITEM_TYPE_LIST msg;
        public QueryItemTypeList(int uid, int item_type)
        {
            //, MSG_MG_ITEM_TYPE_LIST msg
            this.uid = uid;
            itemType = item_type;
            //this.msg = msg;
        }

        override public bool Execute()
        {
            // TODO sql需要二次修正
            cmd.CommandText =
                string.Format(@"SELECT uid, pileNum FROM `items` WHERE owner_uid = @uid AND type_id = @type;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", itemType);
            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    //MSG_MG_ITEM_TYPE_LIST.Types.ITEM_INFO info = new MSG_MG_ITEM_TYPE_LIST.Types.ITEM_INFO();
                    //info.ItemUid = reader.GetUInt64(0);
                    //info.Num = reader.GetInt32(1);
                    //msg.ItemList.Add(info);
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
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

    public class QueryPetTypeList : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int uid;

        int petType;

        //MSG_MG_PET_TYPE_LIST msg;
        public QueryPetTypeList(int uid, int pet_type)
        {
            //, MSG_MG_PET_TYPE_LIST msg
            this.uid = uid;
            petType = pet_type;
            //this.msg = msg;
        }

        override public bool Execute()
        {
            // TODO sql需要二次修正
            cmd.CommandText =
                string.Format(@"SELECT uid, pileNum FROM `pet` WHERE owner_uid = @uid AND type_id = @type;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@type", petType);
            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    //MSG_MG_PET_TYPE_LIST.Types.PET_INFO info = new MSG_MG_PET_TYPE_LIST.Types.PET_INFO();
                    //info.PetUid = reader.GetUInt64(0);
                    //info.Num = reader.GetInt32(1);
                    //msg.PetList.Add(info);
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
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

    public class QueryPetMountList : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int uid;

        //MSG_MG_PET_MOUNT_LIST msg;
        public QueryPetMountList(int uid)
        {
            //, MSG_MG_PET_MOUNT_LIST msg
            this.uid = uid;
            //this.msg = msg;
        }

        override public bool Execute()
        {
            // TODO sql需要二次修正
            cmd.CommandText = string.Format(@"SELECT type_id FROM `pet_mount` WHERE pc_uid = @uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    //msg.PetMountList.Add(reader.GetInt32(0));
                    //if (reader.GetInt32(1) == 0)
                    //{
                    //    msg.CurPetMount = reader.GetInt32(0);
                    //}
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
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

    public class QueryGMDeletePet : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        ulong petUid;

        public QueryGMDeletePet(ulong pet_uid)
        {
            petUid = pet_uid;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"DELETE FROM `pet` WHERE uid=@petUid; DELETE FROM `pet_strengthen` WHERE uid=@petUid";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@petUid", petUid);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            m_result = null;
            return true;
        }
    }

    public class QueryGMDeletePetMount : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int ownerUid;
        int petMountType;

        public QueryGMDeletePetMount(int owner_uid, int pet_mount_type)
        {
            ownerUid = owner_uid;
            petMountType = pet_mount_type;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"DELETE FROM `pet_mount` WHERE pc_uid=@ownerUid AND type_id=@petMountType;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@petMountType", petMountType);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            m_result = null;
            return true;
        }
    }

    public class QueryEquipList : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int uid;

        //MSG_MG_EQUIP_LIST msg;
        public QueryEquipList(int uid)
        {
            //, MSG_MG_EQUIP_LIST msg
            this.uid = uid;
            //this.msg = msg;
        }

        override public bool Execute()
        {
            cmd.CommandText =
                string.Format(
                    @"SELECT a.type_id, b.strengthen_level, b.star_level, b.mosaics, b.vip_mosaics FROM items AS a LEFT JOIN items_strengthen AS b ON a.uid = b.uid WHERE a.owner_uid = @uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    //MSG_MG_EQUIP_LIST.Types.EquipInfo info = new MSG_MG_EQUIP_LIST.Types.EquipInfo();
                    //info.ItemType = reader.GetInt32(0);
                    //if (!reader.IsDBNull(1))
                    //{
                    //    info.StrengthLevel = reader.GetInt32(1);
                    //}
                    //if (!reader.IsDBNull(2))
                    //{
                    //    info.StarLevel = reader.GetInt32(2);
                    //}
                    //if (!reader.IsDBNull(3))
                    //{
                    //    info.Mosaics = reader.GetString(3);
                    //}
                    //if (!reader.IsDBNull(4))
                    //{
                    //    info.VipMosaics = reader.GetString(4);
                    //}
                    //msg.EquipList.Add(info);
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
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

    public class QueryPetList : AbstractDBQuery
    {
        int uid;

        public QueryPetList(int uid)
        {
            this.uid = uid;
        }

        override public bool Execute()
        {
            cmd.CommandText =
                string.Format(
                    @"SELECT a.type_id, b.exp, b.star_level FROM pet AS a LEFT JOIN pet_strengthen AS b ON a.uid = b.uid WHERE a.owner_uid = @uid ;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    //MSG_MG_PET_LIST.Types.PET_INFO info = new MSG_MG_PET_LIST.Types.PET_INFO();
                    //info.PetType = reader.GetInt32(0);
                    //if (!reader.IsDBNull(1))
                    //{
                    //    info.Exp = reader.GetUInt64(1);
                    //}
                    //info.Level = Calc.GetPetLevel((int)info.Exp);
                    //if (!reader.IsDBNull(2))
                    //{
                    //    info.StarLevel = reader.GetInt32(2);
                    //}
                    //msg.PetList.Add(info);
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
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

    public class QueryPetMountStrength : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int uid;

        //MSG_MG_PET_MOUNT_STRENGTH msg;
        public QueryPetMountStrength(int uid)
        {
            //, MSG_MG_PET_MOUNT_STRENGTH msg
            this.uid = uid;
            //this.msg = msg;
        }

        override public bool Execute()
        {
            cmd.CommandText =
                string.Format(
                    @"SELECT strengthen_exp, strengthen_level, star_level FROM `pet_mount_strengthen` WHERE pc_uid=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    //msg.Exp = reader.GetInt32(0);
                    //msg.Level = reader.GetInt32(1);
                    //msg.PetMountStarLevel = reader.GetInt32(2);
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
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

    public class QueryDeleteItem : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int ownerUid;
        UInt64 itemId;

        public QueryDeleteItem(int owner_uid, UInt64 item_id)
        {
            ownerUid = owner_uid;
            itemId = item_id;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"DELETE FROM `items` WHERE uid=@itemId AND owner_uid=@ownerUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@itemId", itemId);
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            m_result = null;
            return true;
        }
    }

    public class QueryDeleteChar : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int uid;

        public QueryDeleteChar(int uid)
        {
            this.uid = uid;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET state = 0 WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            m_result = null;
            return true;
        }
    }

    public class GMOrderInfo
    {
        public string orderId = string.Empty;
        public int uid;
        public int productId;
        public float money;
        public int state;
        public int getState;
        public int way;
        public string createTime = string.Empty;
        public string orderInfo = string.Empty;
    }

    public class QueryOrderList : AbstractDBQuery
    {
        int uid = 0;
        int page, pageSize;
        string orderId = string.Empty;
        private string orderInfo;
        string startTime = string.Empty;
        string endTime = string.Empty;

        public int TotalDataCount;
        public List<GMOrderInfo> orderInfos = new List<GMOrderInfo>();

        public QueryOrderList(int uid, string order_id, string orderInfo, int page, int pageSize, string start_time,
            string end_time)
        {
            this.uid = uid;
            this.page = page - 1;
            this.pageSize = pageSize;
            orderId = order_id;
            startTime = start_time;
            endTime = end_time;
            this.orderInfo = orderInfo;
        }

        override public bool Execute()
        {
            if (!string.IsNullOrEmpty(orderId))
            {
                cmd.CommandText =
                    string.Format(
                        "SELECT orderId, productId, money, createTime, makeState,way,orderInfo, getState FROM `recharge_history` WHERE uid=@uid AND orderId=@orderId;");
            }
            else if (!string.IsNullOrEmpty(orderInfo))
            {
                cmd.CommandText =
                    string.Format(
                        "SELECT orderId, productId, money, createTime, makeState,way,orderInfo, getState FROM `recharge_history` WHERE orderInfo=@orderInfo;");
            }
            else
            {
                cmd.CommandText = string.Format(
                    @"SELECT orderId, productId, money, createTime, makeState, way,orderInfo, getState  FROM `recharge_history` WHERE uid=@uid 
                AND createTime>=@startTime AND createTime<=@endTime ORDER BY createTime DESC LIMIT @beginLimit,@endLimit;
                SELECT COUNT(*) FROM `recharge_history` WHERE uid=@uid AND createTime>=@startTime AND createTime<=@endTime;");
            }

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@orderId", orderId);
            cmd.Parameters.AddWithValue("@orderInfo", orderInfo);
            cmd.Parameters.AddWithValue("@startTime", startTime);
            cmd.Parameters.AddWithValue("@endTime", endTime);
            cmd.Parameters.AddWithValue("@beginLimit", page * pageSize);
            cmd.Parameters.AddWithValue("@endLimit", pageSize);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    GMOrderInfo info = new GMOrderInfo()
                    {
                        orderId = reader.GetString(0),
                        productId = reader.GetInt32(1),
                        money = reader.GetFloat(2),
                        createTime = reader.GetString(3),
                        state = reader.GetInt32(4),
                        way = reader.GetInt32(5),
                        orderInfo = reader.GetString(6),
                        getState = reader.GetInt32(7)
                    };
                    orderInfos.Add(info);
                }

                if (reader.NextResult())
                {
                    reader.Read();
                    TotalDataCount = reader.GetInt32(0);
                }

                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = 0;
                ErrorText = ErrorLogText(e);
                return true;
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

    public class QuerySpecItem : AbstractDBQuery
    {
        //MSG_MG_SPEC_ITEM msg;
        //public QuerySpecItem()
        //{
        //    MSG_MG_SPEC_ITEM msg
        //    this.msg = msg;
        //}
        override public bool Execute()
        {
            cmd.CommandText =
                string.Format(
                    @"SELECT a.type_id, b.strengthen_level, b.star_level, b.mosaics, b.vip_mosaics, a.owner_uid FROM items AS a LEFT JOIN items_strengthen AS b ON a.uid = b.uid WHERE a.uid = @uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            //cmd.Parameters.AddWithValue("@uid", msg.ItemUid);
            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    //msg.ItemType = reader.GetInt32(0);
                    //if (!reader.IsDBNull(1))
                    //{
                    //    msg.StrengthLevel = reader.GetInt32(1);
                    //}
                    //if (!reader.IsDBNull(2))
                    //{
                    //    msg.StarLevel = reader.GetInt32(2);
                    //}
                    //if (!reader.IsDBNull(3))
                    //{
                    //    msg.Mosaics = reader.GetString(3);
                    //}
                    //if (!reader.IsDBNull(4))
                    //{
                    //    msg.VipMosaics = reader.GetString(4);
                    //}
                    //if (!reader.IsDBNull(5))
                    //{
                    //    msg.OwnerUid = reader.GetInt32(5);
                    //}
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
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

    public class QuerySpecPet : AbstractDBQuery
    {
        //MSG_MG_SPEC_PET msg;
        //public QuerySpecPet(MSG_MG_SPEC_PET msg)
        //{
        //    this.msg = msg;
        //}
        override public bool Execute()
        {
            cmd.CommandText =
                string.Format(
                    @"SELECT a.type_id, b.exp, b.star_level, a.owner_uid FROM pet AS a LEFT JOIN pet_strengthen AS b ON a.uid = b.uid WHERE a.uid = @uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            //cmd.Parameters.AddWithValue("@uid", msg.PetUid);
            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    //    msg.PetType = reader.GetInt32(0);
                    //    if (!reader.IsDBNull(1))
                    //    {
                    //        msg.Exp = reader.GetUInt64(1);
                    //    }
                    //    msg.Level = DataUtility.Calc.GetPetLevel((int)msg.Exp);
                    //    if (!reader.IsDBNull(2))
                    //    {
                    //        msg.StarLevel = reader.GetInt32(2);
                    //    }
                    //    if (!reader.IsDBNull(3))
                    //    {
                    //        msg.OwnerUid = reader.GetInt32(3);
                    //    }
                }
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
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



    public class QueryUpdateCharData : AbstractDBQuery
    {
        //private MySqlDataReader reader;
        int uid;
        int value;
        GMUpdateCharDataType type;

        public QueryUpdateCharData(int uid, GMUpdateCharDataType type, int value)
        {
            this.uid = uid;
            this.value = value;
            this.type = type;
        }

        override public bool Execute()
        {
            switch (type)
            {
                case GMUpdateCharDataType.Diamond:
                    cmd.CommandText = @"UPDATE `character_resource` SET Diamond = @value WHERE pc_uid=@uid;";
                    break;
                case GMUpdateCharDataType.AccumulateDaily:
                    cmd.CommandText = @"UPDATE `vip_recharge` SET accumulate_daily = @value WHERE pc_uid=@uid;";
                    break;
                case GMUpdateCharDataType.AccumulateFreq:
                    cmd.CommandText = @"UPDATE `vip_recharge` SET accumulate_current = @value WHERE pc_uid=@uid;";
                    break;
                case GMUpdateCharDataType.RechargeMoney:
                    cmd.CommandText = @"UPDATE `vip_recharge` SET accumulate_total = @value WHERE pc_uid=@uid;";
                    break;
                default:
                    return true;
            }

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@value", value);
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            m_result = null;
            return true;
        }
    }

    public class QueryUpdateSilenceTime : AbstractDBQuery
    {
        int uid;
        string time;
        string reason;

        public QueryUpdateSilenceTime(int uid, string time, string reason)
        {
            this.uid = uid;
            this.time = time;
            this.reason = reason;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET `silenceTime`=@time, `silenceReason`=@reason WHERE uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@time", time);
            cmd.Parameters.AddWithValue("@reason", reason);
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return true;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            m_result = null;
            return true;
        }
    }

    public class ItemProduceConsumeInfo
    {
        public int uid;
        public string time;
        public int level;
        public string way;
        public string channel;
        public string type;
        public int currNum;
        public int changeNum;
        public string modelId;
    }

    public class QueryItmeProduce : AbstractDBQuery
    {
        int ownerUid;
        string produceWay, tableName;

        public List<ItemProduceConsumeInfo> list = new List<ItemProduceConsumeInfo>();

        public QueryItmeProduce(int owner_uid, string way, string tableName)
        {
            ownerUid = owner_uid;
            this.produceWay = way;
            this.tableName = tableName;
        }

        public override bool Execute()
        {
            if (produceWay.Equals("All"))
            {
                cmd.CommandText =
                    "SELECT `level`, `channel`, `itemType`, `obtainType`,`count`, `currCount`,`dateTime`,`moduleId` FROM " +
                    tableName + " WHERE uid = @ownerUid ;";
            }
            else
            {
                cmd.CommandText =
                    "SELECT `level`, `channel`, `itemType`, `obtainType`, `count`, `currCount`,`dateTime`,`moduleId` FROM " +
                    tableName + " WHERE uid = @ownerUid and obtainType = @way;";
            }

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@way", produceWay);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ItemProduceConsumeInfo item = new ItemProduceConsumeInfo()
                    {
                        uid = ownerUid,
                        level = reader.GetInt32(0),
                        channel = reader.GetString(1),
                        type = reader.GetString(2),
                        way = reader.GetString(3),
                        changeNum = reader.GetInt32(4),
                        currNum = reader.GetInt32(5),
                        time = reader.GetString(6),
                        modelId = reader.GetString(7),
                    };
                    list.Add(item);
                }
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

            m_result = list;
            return true;
        }
    }

    public class QueryItmeConsume : AbstractDBQuery
    {
        int ownerUid;
        string consumeWay, tableName;

        public List<ItemProduceConsumeInfo> list = new List<ItemProduceConsumeInfo>();

        public QueryItmeConsume(int owner_uid, string way, string tableName)
        {
            ownerUid = owner_uid;
            this.consumeWay = way;
            this.tableName = tableName;
        }

        public override bool Execute()
        {
            if (consumeWay.Equals("All"))
            {
                cmd.CommandText =
                    "SELECT `level`, `channel`, `itemType`, `consumeType`, `count`, `currCount`, `dateTime`,`moduleId` FROM " +
                    tableName + " WHERE uid = @ownerUid;";
            }
            else
            {
                cmd.CommandText =
                    "SELECT `level`, `channel`, `itemType`, `consumeType`, `count`, `currCount`, `dateTime`,`moduleId` FROM " +
                    tableName + " WHERE uid = @ownerUid and consumeType = @way ;";
            }

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@way", consumeWay);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ItemProduceConsumeInfo item = new ItemProduceConsumeInfo()
                    {
                        uid = ownerUid,
                        level = reader.GetInt32(0),
                        channel = reader.GetString(1),
                        type = reader.GetString(2),
                        way = reader.GetString(3),
                        changeNum = reader.GetInt32(4),
                        currNum = reader.GetInt32(5),
                        time = reader.GetString(6),
                        modelId = reader.GetString(7),
                    };
                    list.Add(item);
                }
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

            m_result = list;
            return true;
        }
    }

    public class QueryCurrencyProduce : AbstractDBQuery
    {
        int ownerUid;
        string produceWay, tableName;

        public List<ItemProduceConsumeInfo> list = new List<ItemProduceConsumeInfo>();

        public QueryCurrencyProduce(int owner_uid, string way, string tableName)
        {
            ownerUid = owner_uid;
            this.produceWay = way;
            this.tableName = tableName;
        }

        public override bool Execute()
        {
            if (produceWay.Equals("All"))
            {
                cmd.CommandText =
                    "SELECT `level`, `channel`, `currencyType`, `obtainWay`,`count`, `currCount`,`dateTime`,`moduleId` FROM " +
                    tableName + " WHERE uid = @ownerUid;";
            }
            else
            {
                cmd.CommandText =
                    "SELECT `level`, `channel`, `currencyType`, `obtainWay`, `count`, `currCount`,`dateTime`,`moduleId` FROM " +
                    tableName + " WHERE uid = @ownerUid and obtainWay = @way ;";
            }

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@way", produceWay);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ItemProduceConsumeInfo item = new ItemProduceConsumeInfo()
                    {
                        uid = ownerUid,
                        level = reader.GetInt32(0),
                        channel = reader.GetString(1),
                        type = reader.GetString(2),
                        way = reader.GetString(3),
                        changeNum = reader.GetInt32(4),
                        currNum = reader.GetInt32(5),
                        time = reader.GetString(6),
                        modelId = reader.GetString(7),
                    };
                    list.Add(item);
                }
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

            m_result = list;
            return true;
        }
    }

    public class QueryCurrencyConsume : AbstractDBQuery
    {
        int ownerUid;
        string consumeWay, tableName;

        public List<ItemProduceConsumeInfo> list = new List<ItemProduceConsumeInfo>();

        public QueryCurrencyConsume(int owner_uid, string way, string tableName)
        {
            ownerUid = owner_uid;
            this.consumeWay = way;
            this.tableName = tableName;
        }

        public override bool Execute()
        {
            if (consumeWay.Equals("All"))
            {
                cmd.CommandText =
                    "SELECT `level`, `channel`, `currencyType`, `consumeWay`, `count`, `currCount`, `dateTime`,`moduleId` FROM " +
                    tableName + " WHERE uid = @ownerUid;";
            }
            else
            {
                cmd.CommandText =
                    "SELECT `level`, `channel`, `currencyType`, `consumeWay`, `count`, `currCount`, `dateTime`,`moduleId` FROM " +
                    tableName + " WHERE uid = @ownerUid and consumeWay = @way;";
            }

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);
            cmd.Parameters.AddWithValue("@way", consumeWay);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ItemProduceConsumeInfo item = new ItemProduceConsumeInfo()
                    {
                        uid = ownerUid,
                        level = reader.GetInt32(0),
                        channel = reader.GetString(1),
                        type = reader.GetString(2),
                        way = reader.GetString(3),
                        changeNum = reader.GetInt32(4),
                        currNum = reader.GetInt32(5),
                        time = reader.GetString(6),
                        modelId = reader.GetString(7),
                    };
                    list.Add(item);
                }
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

            m_result = list;
            return true;
        }
    }

    public class LoginLogoutInfo
    {
        public int uid;
        public string accountId;
        public string name; //
        public string serverId; //
        public int level;
        public string channel;
        public string time;
        public bool isLogin;
        public string ip;
        public int exp; //
        public int diamond; //
        public int gold; //
    }

    public class QueryLoginLogoutLog : AbstractDBQuery
    {
        int ownerUid;
        string tableName;
        bool isLogin;

        public List<LoginLogoutInfo> list = new List<LoginLogoutInfo>();

        public QueryLoginLogoutLog(int owner_uid, bool isLogin, string tableName)
        {
            ownerUid = owner_uid;
            this.tableName = tableName;
            this.isLogin = isLogin;
        }

        public override bool Execute()
        {
            if (isLogin)
            {
                cmd.CommandText =
                    "SELECT `accountId`, `name`, `channel`, `serverId`, `loginIp`, `level`, `diamond`, `gold`, `exp`, `dateTime` FROM " +
                    tableName + " WHERE uid = @ownerUid;";
            }
            else
            {
                cmd.CommandText =
                    "SELECT `accountId`, `name`, `channel`, `serverId`, `logoutIp`, `level`, `diamond`, `gold`, `exp`, `dateTime` FROM " +
                    tableName + " WHERE uid = @ownerUid ;";
            }

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", ownerUid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    LoginLogoutInfo item = new LoginLogoutInfo()
                    {
                        uid = ownerUid,
                        accountId = reader.GetString(0),
                        name = reader.GetString(1),
                        channel = reader.GetString(2),
                        serverId = reader.GetString(3),
                        ip = reader.GetString(4),
                        level = reader.GetInt32(5),
                        diamond = reader.GetInt32(6),
                        gold = reader.GetInt32(7),
                        exp = reader.GetInt32(8),
                        time = reader.GetString(9),
                    };
                    list.Add(item);
                }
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

            m_result = list;
            return true;
        }
    }

    #region GM 修改数据


    public abstract class QueryPlayerItemBaseInfo : AbstractDBQuery
    {
        public class PlayerItemInfo
        {
            public ulong Id;
            public string ItemName { get; set; }
            public int ItemId { get; set; } //道具id（配置表Id）
            public int Num { get; set; } //道具数量

            public int Year { get; set; }
            public int MainNature { get; set; }
            public int SpecNature1 { get; set; } //特殊属性1
            public int SpecNature2 { get; set; } //特殊属性2
            public int SpecNature3 { get; set; } //特殊属性3
            public int SpecNature4 { get; set; } //特殊属性4
            public int Level { get; set; } //强化等级

            public PlayerItemInfo()
            {
            }

            public PlayerItemInfo(ulong id, int itemId, int num)
            {
                Id = id;
                Num = num;
                ItemId = itemId;
            }
        }

        protected int uid, mainType, itemId;

        public List<PlayerItemInfo> list = new List<PlayerItemInfo>();

        public QueryPlayerItemBaseInfo(int uid, int mainType, int itemId)
        {
            this.uid = uid;
            this.mainType = mainType;
            this.itemId = itemId;
        }
    }

    public class QueryPlayerCurrenciesInfo : QueryPlayerItemBaseInfo
    {

        public QueryPlayerCurrenciesInfo(int uid, int mainType, int itemId) : base(uid, mainType, itemId)
        {
        }

        public override bool Execute()
        {
            string currencies = ((CurrenciesType) itemId).ToString().FirstCharTower();
            cmd.CommandText = $@"SELECT {currencies} as Num FROM character_resource WHERE uid = @ownerUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@ownerUid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    PlayerItemInfo info = new PlayerItemInfo()
                    {
                        Id = (ulong) itemId,
                        ItemId = itemId,
                        ItemName = currencies,
                        Num = reader.GetInt32(0)
                    };
                    list.Add(info);
                }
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

            m_result = list;
            return true;
        }
    }

    public class QueryPlayerNormalItemInfo : QueryPlayerItemBaseInfo
    {
        public QueryPlayerNormalItemInfo(int uid, int mainType, int itemId) : base(uid, mainType, itemId)
        {
        }

        public override bool Execute()
        {
            cmd.CommandText = $@"SELECT uid,pileNum as Num FROM items WHERE ownerUid = {uid} AND typeId = {itemId};";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    PlayerItemInfo info = new PlayerItemInfo()
                    {
                        Id = reader.GetUInt64(0),
                        ItemId = itemId,
                        Num = reader.GetInt32(1),
                        ItemName = DataListManager.inst.GetData("Item", itemId).GetString("CEHUA"),
                    };
                    list.Add(info);
                }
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

            m_result = list;
            return true;
        }
    }

    public class QueryPlayerEquipInfo : QueryPlayerItemBaseInfo
    {
        public QueryPlayerEquipInfo(int uid, int mainType, int itemId) : base(uid, mainType, itemId)
        {
        }

        public override bool Execute()
        {
            cmd.CommandText =
                $@"SELECT uid FROM equipment WHERE ownerUid = {uid} AND typeId = {itemId} AND equipHeroId=0;";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    PlayerItemInfo info = new PlayerItemInfo()
                    {
                        Id = reader.GetUInt64(0),
                        ItemId = itemId,
                        Num = 1,
                        ItemName = DataListManager.inst.GetData("Equipment", itemId).GetString("CEHUA")
                    };
                    list.Add(info);
                }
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

            m_result = list;
            return true;
        }
    }


    public class QueryPlayerSoulRingInfo : QueryPlayerItemBaseInfo
    {
        public QueryPlayerSoulRingInfo(int uid, int mainType, int itemId) : base(uid, mainType, itemId)
        {
        }

        public override bool Execute()
        {
            cmd.CommandText =
                $@"SELECT uid,year FROM soul_ring WHERE ownerUid = {uid} AND typeId = {itemId} AND equipHeroId=-1;";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    PlayerItemInfo info = new PlayerItemInfo()
                    {
                        Id = reader.GetUInt64(0),
                        ItemId = itemId,
                        Num = 1,
                        ItemName = DataListManager.inst.GetData("SoulRing", itemId).GetString("CEHUA"),
                        Year = reader.GetInt32(1)
                    };
                    list.Add(info);
                }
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

            m_result = list;
            return true;
        }
    }

    public class QueryPlayerSoulBoneInfo : QueryPlayerItemBaseInfo
    {
        public QueryPlayerSoulBoneInfo(int uid, int mainType, int itemId) : base(uid, mainType, itemId)
        {
        }

        public override bool Execute()
        {
            cmd.CommandText =
                $@"SELECT uid,mainNatureValue,specId1,specId2,specId3,specId4 FROM soul_bone WHERE ownerUid = {uid} AND typeId = {itemId} AND equipHeroId=-1;";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    PlayerItemInfo info = new PlayerItemInfo()
                    {
                        Id = reader.GetUInt64(0),
                        ItemId = itemId,
                        Num = 1,
                        ItemName = DataListManager.inst.GetData("SoulBoneItems", itemId).GetString("CEHUA"),
                        MainNature = reader.GetInt32(1),
                        SpecNature1 = reader.GetInt32(2),
                        SpecNature2 = reader.GetInt32(3),
                        SpecNature3 = reader.GetInt32(4),
                        SpecNature4 = reader.GetInt32(5),
                    };
                    list.Add(info);
                }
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

            m_result = list;
            return true;
        }
    }

    public class QueryPlayerHiddenWeaponInfo : QueryPlayerItemBaseInfo
    {
        public QueryPlayerHiddenWeaponInfo(int uid, int mainType, int itemId) : base(uid, mainType, itemId)
        {
        }

        public override bool Execute()
        {
            cmd.CommandText =
                $@"SELECT uid,level FROM hidden_weapon WHERE ownerUid = {uid} AND typeId = {itemId} AND equipHeroId=0;";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    PlayerItemInfo info = new PlayerItemInfo()
                    {
                        Id = reader.GetUInt64(0),
                        ItemId = itemId,
                        Num = 1,
                        ItemName = DataListManager.inst.GetData("HiddenWeapon", itemId).GetString("CEHUA"),
                        Level = reader.GetInt32(1)
                    };
                    list.Add(info);
                }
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

            m_result = list;
            return true;
        }
    }


    public class QueryPlayerChatFrameInfo : QueryPlayerItemBaseInfo
    {
        public QueryPlayerChatFrameInfo(int uid, int mainType, int itemId) : base(uid, mainType, itemId)
        {
        }

        public override bool Execute()
        {
            cmd.CommandText = $@"SELECT uid FROM items_chatframe WHERE ownerUid = {uid} AND typeId = {itemId};";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    PlayerItemInfo info = new PlayerItemInfo()
                    {
                        Id = reader.GetUInt64(0),
                        ItemId = itemId,
                        Num = 1,
                        ItemName = DataListManager.inst.GetData("Item", itemId).GetString("CEHUA"),
                    };
                    list.Add(info);
                }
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

            m_result = list;
            return true;
        }
    }

    public class QueryPlayerHeroFragmentInfo : QueryPlayerItemBaseInfo
    {
        public QueryPlayerHeroFragmentInfo(int uid, int mainType, int itemId) : base(uid, mainType, itemId)
        {
        }

        public override bool Execute()
        {
            cmd.CommandText = $@"SELECT uid,pileNum FROM items_herofragment WHERE ownerUid = {uid} AND typeId = {itemId};";
            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    PlayerItemInfo info = new PlayerItemInfo()
                    {
                        Id = reader.GetUInt64(0),
                        ItemId = itemId,
                        Num = reader.GetInt32(1),
                        ItemName = DataListManager.inst.GetData("HeroFragment", itemId).GetString("CEHUA"),
                    };
                    list.Add(info);
                }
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

            m_result = list;
            return true;
        }
    }

    public class QueryDeletePlayerItem : AbstractDBQuery
    {
        protected ulong id;
        protected int uid, mainType, itemId, num;

        public QueryDeletePlayerItem(ulong id, int ownerUid, int mainType, int itemId, int num)
        {
            this.id = id;
            this.uid = ownerUid;
            this.mainType = mainType;
            this.itemId = itemId;
            this.num = num;
        }

        public override bool Execute()
        {
            switch ((RewardType) mainType)
            {
                case RewardType.Currencies:
                    string currencies = ((CurrenciesType) itemId).ToString().FirstCharTower();
                    cmd.CommandText = $@"update  `character_resource` set {currencies} = {currencies} - {num}  WHERE uid = {uid} and {currencies} >= {num};";
                    break;
                case RewardType.NormalItem:
                    cmd.CommandText = $@"update `items` set pileNum = pileNum - {num}  WHERE ownerUid = {uid} AND typeId = {itemId} and pileNum >= {num};";
                    break;
                case RewardType.HeroFragment:
                    cmd.CommandText = $@"update `items_herofragment` set pileNum = pileNum - {num}  WHERE ownerUid = {uid} AND typeId = {itemId} and pileNum >= {num};";
                    break;
                case RewardType.SoulRing:
                    cmd.CommandText = $@"DELETE FROM `soul_ring` WHERE uid = {id};";
                    break;
                case RewardType.SoulBone:
                    cmd.CommandText = $@"DELETE FROM `soul_bone` WHERE uid = {id};";
                    break;
                case RewardType.HiddenWeapon:
                    cmd.CommandText = $@"DELETE FROM `hidden_weapon` WHERE uid = {id};";
                    break;
                case RewardType.Equip:
                    cmd.CommandText = $@"DELETE FROM `equipment` WHERE uid = {id};";
                    break;
                case RewardType.ChatFrame:
                    cmd.CommandText = $@"DELETE FROM `items_chatframe` WHERE uid = {id};";
                    break;

            }

            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = 0;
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

    public class QueryDeleteActivityProgress : AbstractDBQuery
    {
        protected int uid, activityType, num;
        private  float price;

        public int OldNum { get; private set; }

        public QueryDeleteActivityProgress(int ownerUid, int activityType, int num, float price)
        {
            this.uid = ownerUid;
            this.num = num;
            this.price = price;
            this.activityType = activityType;
        }

        public override bool Execute()
        {
            bool needUpdate = false;
            string updateSql = string.Empty;
            switch ((GMDelActivityType)activityType)
            {
                case GMDelActivityType.SevenDaysBuy:
                    {
                        needUpdate = false;
                        int period = 0;
                        RechargeGiftModel model;
                        if (RechargeLibrary.CheckInRechargeActivityTime(RechargeGiftType.LuckyFlipCard, DateTime.Now,
                            out model) || RechargeLibrary.CheckInRechargeActivityTime(RechargeGiftType.TreasureFlipCard, DateTime.Now,
                            out model))
                        {
                            period = model.SubType;
                        }
                        cmd.CommandText = $@"select ids,getStates from daily_recharge WHERE uid = {uid} AND period = {period}";
                    }
                    break;
                case GMDelActivityType.FlipCard:
                    {
                        needUpdate = false;
                        int period = 0;
                        RechargeGiftModel model;
                        if (RechargeLibrary.CheckInRechargeActivityTime(RechargeGiftType.LuckyFlipCard, DateTime.Now,
                            out model))
                        {
                            period = model.SubType;
                        }
                        cmd.CommandText = $@"select round from lucky_flip_card where uid = {uid} and period = {period};";

                    }
                    break;
                case GMDelActivityType.TreasureFlipCard:
                    needUpdate = false;
                    int Tperiod = 0;
                    RechargeGiftModel Tmodel;
                    if (RechargeLibrary.CheckInRechargeActivityTime(RechargeGiftType.LuckyFlipCard, DateTime.Now,
                            out Tmodel))
                    {
                        Tperiod = Tmodel.SubType;
                        cmd.CommandText = $@"select round from treasure_flip_card where uid = {uid} and period = {Tperiod};";
                    }
                    break;
                case GMDelActivityType.Trident:
                    needUpdate = true;
                    cmd.CommandText = $@"select pullTotalNum from trident where uid = {uid};";
                    updateSql =$"update trident set pullTotalNum = pullTotalNum - {num}  WHERE uid = {uid} AND pullTotalNum >= {num};";
                    break;
                case GMDelActivityType.Recharge:
                    needUpdate = true;
                    cmd.CommandText = $@"select accumulate_total from recharge where pc_uid = {uid};";
                    updateSql = $"update recharge set accumulate_total = accumulate_total - {num},accumulate_current=accumulate_total WHERE pc_uid = {uid} AND accumulate_total >= {num};" +
                                        $"update recharge set accumulate_price = accumulate_price - {price} WHERE pc_uid = {uid} AND accumulate_price >= {price}; ";
                    break;
            }

            cmd.CommandType = System.Data.CommandType.Text;

            try
            {
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    OldNum = reader.GetInt32(0);
                }
                else
                {
                    m_result = 0;
                    return false;
                }

                if (OldNum<num && needUpdate)
                {
                    m_result = 0;
                    return false;
                }

                reader.Close();

                if (needUpdate)
                {
                    cmd.CommandText = updateSql;
                    cmd.CommandType = System.Data.CommandType.Text;
                    m_result = cmd.ExecuteNonQuery();
                }
                else
                {
                    m_result = 1;
                }
            }
            catch (Exception e)
            {
                m_result = 0;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader?.IsClosed == false)
                {
                    reader.Close();
                }
            }
            return true;
        }
    }



    public class QueryUpdateFlipCardState : AbstractDBQuery
    {
        protected int uid, num, oldNum;

        public QueryUpdateFlipCardState(int ownerUid, int oldNum, int num)
        {
            this.uid = ownerUid;
            this.num = num;
            this.oldNum = oldNum;
        }

        public override bool Execute()
        {
            RechargeGiftModel model = null;
            if (!RechargeLibrary.CheckInRechargeActivityTime(RechargeGiftType.LuckyFlipCard, DateTime.Now, out model))
            {
                m_result = 0;
                return false;
            }

            try
            {
                cmd.CommandText = $@"select round,cumulateRewards,randRewards,rechargeIds from lucky_flip_card WHERE uid = {uid} AND period = {model.SubType}";
                cmd.CommandType = System.Data.CommandType.Text;
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int curNum = reader.GetInt32(0);
                    List<int> goReward = reader.GetString(1).ToList('|');
                    List<int> randRewardIds = reader.GetString(2).ToList('|').OrderByDescending(x => x).ToList();
                    List<int> rechargeIds = reader.GetString(3).ToList('|').OrderByDescending(x => x).ToList();

                    int maxSubType = GiftLibrary.GetLuckFlipCardRewardMaxSubType(model.SubType);
                    int flipCount =  maxSubType * oldNum + randRewardIds.Count;

                    if (flipCount <= num)
                    {
                        goReward.Clear();
                        randRewardIds.Clear();
                        rechargeIds.Clear();
                    }
                    else
                    {
                        GiftLibrary.RemoveRewardIdsOnRefund(goReward, model.SubType, flipCount, num);
                        List<int> rewardList = GiftLibrary.GetLuckyFlipCardCurPeriodIds(model.SubType).OrderByDescending(x => x).ToList();
                        if (rewardList.Count > 0)
                        {
                            int removeNum = 0;
                            for (int i = 0; i < Math.Min(num, randRewardIds.Count); i++)
                            {
                                removeNum++;
                                randRewardIds.RemoveAt(0);
                            }

                            for (int i = 0; i < Math.Min(num, rechargeIds.Count); i++)
                            {
                                rechargeIds.RemoveAt(0);
                            }

                            //还需要减的次数
                            num -= removeNum;
                            if(num > 0)
                            {
                                num = num % maxSubType;
                                curNum = Math.Max(0, curNum - num / maxSubType);
                                for (int i = 0; i < Math.Min(num, rewardList.Count); i++)
                                {
                                    rewardList.RemoveAt(0);
                                }

                                randRewardIds = rewardList;
                            }
                        }
                    }

                    reader.Close();

                    cmd.CommandText = $"update lucky_flip_card set round = @round, cumulateRewards = @rewardStr,randRewards=@randRewards,rechargeIds=@rechargeIds  WHERE uid = {uid} AND period = {model.SubType}"; ;
                    cmd.Parameters.AddWithValue("@round", curNum);
                    cmd.Parameters.AddWithValue("@rewardStr", string.Join("|", goReward));
                    cmd.Parameters.AddWithValue("@randRewards", string.Join("|", randRewardIds));
                    cmd.Parameters.AddWithValue("@rechargeIds", string.Join("|", rechargeIds));
                    cmd.CommandType = System.Data.CommandType.Text;
                    m_result = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                m_result = 0;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader?.IsClosed == false)
                {
                    reader.Close();
                }
            }

            return true;
        }
    }

    public class QueryUpdateTridentState : AbstractDBQuery
    {
        protected int uid, num, oldNum;

        public QueryUpdateTridentState(int ownerUid, int oldNum, int num)
        {
            this.uid = ownerUid;
            this.num = num;
            this.oldNum = oldNum;
        }

        public override bool Execute()
        {
            RechargeGiftModel model = null;
            if (!RechargeLibrary.CheckInRechargeActivityTime(RechargeGiftType.Trident, DateTime.Now, out model))
            {
                m_result = 0;
                return false;
            }

            try
            {
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.CommandText = $@"select pullTotalNum,totalGotReward from trident WHERE uid = {uid}";

                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int curNum = reader.GetInt32(0);
                    List<int> goReward = reader.GetString(1).ToList('|').OrderByDescending(x => x).ToList(); ;

                    //数量不够扣除的
                    if (oldNum < num) return false;

                    TridentLibrary.RemoveRewardIdsOnRefund(goReward, model.SubType, oldNum, num);

                    reader.Close();

                    cmd.CommandText = $"update trident set totalGotReward = @rewardStr  WHERE uid = {uid} AND period = {model.SubType}";
                    cmd.Parameters.AddWithValue("@rewardStr", string.Join("|", goReward));
                    cmd.CommandType = System.Data.CommandType.Text;
                    m_result = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                m_result = 0;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader?.IsClosed == false)
                {
                    reader.Close();
                }
            }

            return true;
        }
    }

    public class QueryUpdateSevenDaysBuyState : AbstractDBQuery
    {
        protected int uid, num, oldNum;

        public QueryUpdateSevenDaysBuyState(int ownerUid, int oldNum, int num)
        {
            this.uid = ownerUid;
            this.num = num;
            this.oldNum = oldNum;
        }

        public override bool Execute()
        {
            RechargeGiftModel model = null;
            if (!RechargeLibrary.CheckInRechargeActivityTime(RechargeGiftType.DailyRecharge, DateTime.Now, out model))
            {
                m_result = 0;
                return false;
            }

            try
            {
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.CommandText = $@"select ids from daily_recharge WHERE uid = {uid} AND period = {model.SubType}";
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    List<int> ids = reader.GetString(0).ToList('|').OrderByDescending(x => x).ToList();

                    reader.Close();

                    for (int i = 0; i < Math.Min(num, ids.Count); i++)
                    {
                        ids.RemoveAt(0);
                    }

                    List<int> getStates = GiftLibrary.GetDailyRechargeIds(model.SubType, ids.Count);

                    cmd.CommandText = $"update daily_recharge set ids = @ids,getStates=@getStates  WHERE uid = {uid} AND period = {model.SubType}";
                    cmd.Parameters.AddWithValue("@ids", string.Join("|", ids));
                    cmd.Parameters.AddWithValue("@getStates", string.Join("|", getStates));
                    cmd.CommandType = System.Data.CommandType.Text;
                    m_result = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                m_result = 0;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader?.IsClosed == false)
                {
                    reader.Close();
                }
            }

            return true;
        }
    }
    public class QueryUpdateTreasureFlipCardState : AbstractDBQuery
    {
        protected int uid, num, oldNum;

        public QueryUpdateTreasureFlipCardState(int ownerUid, int oldNum, int num)
        {
            this.uid = ownerUid;
            this.num = num;
            this.oldNum = oldNum;
        }

        public override bool Execute()
        {
            RechargeGiftModel model = null;
            if (!RechargeLibrary.CheckInRechargeActivityTime(RechargeGiftType.TreasureFlipCard, DateTime.Now, out model))
            {
                m_result = 0;
                return false;
            }

            try
            {
                cmd.CommandText = $@"select round,cumulateRewards,randRewards,rechargeIds,flipCardNum from treasure_flip_card WHERE uid = {uid} AND period = {model.SubType}";
                cmd.CommandType = System.Data.CommandType.Text;
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int curNum = reader.GetInt32(0);
                    List<int> goReward = reader.GetString(1).ToList('|');
                    List<int> randRewardIds = reader.GetString(2).ToList('|').OrderByDescending(x => x).ToList();
                    List<int> rechargeIds = reader.GetString(3).ToList('|').OrderByDescending(x => x).ToList();
                    int flipCardNum = reader.GetInt32(4);

                    int maxSubType = GiftLibrary.GetLuckFlipCardRewardMaxSubType(model.SubType);
                    int flipCount = maxSubType * (oldNum - 1) + randRewardIds.Count;
                    flipCardNum = 0;
                    if (flipCount <= num)
                    {
                        goReward.Clear();
                        randRewardIds.Clear();
                        rechargeIds.Clear();
                        
                    }
                    else
                    {
                        GiftLibrary.RemoveTreasureRewardIdsOnRefund(goReward, model.SubType, flipCount, num);
                        List<int> rewardList = GiftLibrary.GetTreasureFlipCardCurPeriodIds(model.SubType).OrderByDescending(x => x).ToList();
                        if (rewardList.Count > 0)
                        {
                            int removeNum = 0;
                            for (int i = 0; i < Math.Min(num, randRewardIds.Count); i++)
                            {
                                removeNum++;
                                randRewardIds.RemoveAt(0);
                            }

                            for (int i = 0; i < Math.Min(num, rechargeIds.Count); i++)
                            {
                                rechargeIds.RemoveAt(0);
                            }

                            //还需要减的次数
                            num -= removeNum;
                            if (num > 0)
                            {
                                num = num % maxSubType;
                                curNum = Math.Max(0, curNum - num / maxSubType);
                                for (int i = 0; i < Math.Min(num, rewardList.Count); i++)
                                {
                                    rewardList.RemoveAt(0);
                                }

                                randRewardIds = rewardList;
                            }
                        }
                    }

                    reader.Close();

                    cmd.CommandText = $"update treasure_flip_card set round = @round, cumulateRewards = @rewardStr,randRewards=@randRewards,rechargeIds=@rechargeIds,flipCardNum=@flipCardNum  WHERE uid = {uid} AND period = {model.SubType}"; ;
                    cmd.Parameters.AddWithValue("@round", curNum);
                    cmd.Parameters.AddWithValue("@rewardStr", string.Join("|", goReward));
                    cmd.Parameters.AddWithValue("@randRewards", string.Join("|", randRewardIds));
                    cmd.Parameters.AddWithValue("@rechargeIds", string.Join("|", rechargeIds));
                    cmd.Parameters.AddWithValue("@flipCardNum", string.Join("|", flipCardNum));
                    cmd.CommandType = System.Data.CommandType.Text;
                    m_result = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                m_result = 0;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader?.IsClosed == false)
                {
                    reader.Close();
                }
            }

            return true;
        }
    }


    #endregion
}

