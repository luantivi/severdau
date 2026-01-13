using CommonUtility;
using DataProperty;
using MySql.Data.MySqlClient;
using ServerModels;
using ServerShared;
using System;
using System.Collections.Generic;

namespace DBUtility
{
    public class QueryCheckCharacterName : AbstractDBQuery
    {
        string charName;
        int uid;

        public QueryCheckCharacterName(string char_name, int uid)
        {
            charName = char_name;
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.CommandText = "SELECT charName FROM `character` where charName = @charName OR uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@charName", charName);
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    m_result = 1;
                }
                else
                {
                    m_result = 0;
                }
            }
            catch (Exception)
            {
                m_result = -1;
                //ErrorText = ErrorLogText(e);
                //return false;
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

    public class QueryCreateCharacter : AbstractDBQuery
    {
        // 简易版本创建角色 
        CreateCharacterModel info;

        public QueryCreateCharacter(CreateCharacterModel info)
        {
            this.info = info;
        }


        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();
            cmd.CommandText = @"INSERT INTO `character` 
            (`uid`,`accountName`,`channelName`,`charName`,`level`,`sex`,`job`,`hero`, `faceIcon`,`fashionId`,`main`,`channel`,
               `mapId`,`posX`,`posY`,`bagSpace`,`createdTime`,`lastRefreshTime`,`lastPhyRecoveryTime`,`lastLevelUpTime`,`powerLimit`,`powerRecoryLastTime`,`acroessOceanDiff`,`sdkUuid`,`sourceMain`)
            VALUES (@uid,@accountName,@channelName,@charName,@level,@sex,@job, @hero,@faceIcon,@fashionId,@main,@channel,
                @mapId,@posX,@posY,@bagSpace,NOW(),NOW(),NOW(),NOW(),@powerLimit,NOW(),@acrossOceanDiff,@sdkUuid,@sourceMain);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", info.Uid);
            cmd.Parameters.AddWithValue("@accountName", info.AccountName);
            if (string.IsNullOrEmpty(info.ChannelName))
            {
                cmd.Parameters.AddWithValue("@channelName", "default");
            }
            else
            {
                cmd.Parameters.AddWithValue("@channelName", info.ChannelName);
            }
            cmd.Parameters.AddWithValue("@charName", info.CharName);
            cmd.Parameters.AddWithValue("@level", info.Level);
            cmd.Parameters.AddWithValue("@sex", info.Sex);
            cmd.Parameters.AddWithValue("@job", info.Job);

            //string heroInfo = string.Format("{0}|{1}|{2}|{3}", info.HeroId, info.HeroLevel, info.HeroTitileLevel, info.HeroAwakenLevel);
            cmd.Parameters.AddWithValue("@hero", info.HeroId);

            cmd.Parameters.AddWithValue("@faceIcon", info.FaceIconId);
            cmd.Parameters.AddWithValue("@fashionId", info.FashionId);
            cmd.Parameters.AddWithValue("@main", info.MainId);
            cmd.Parameters.AddWithValue("@sourceMain", info.SourceMain);
            cmd.Parameters.AddWithValue("@channel", info.Channel);

            cmd.Parameters.AddWithValue("@mapId", info.MapId);
            cmd.Parameters.AddWithValue("@posX", info.PosX);
            cmd.Parameters.AddWithValue("@posY", info.PosY);
            cmd.Parameters.AddWithValue("@bagSpace", info.BagSpace);
            cmd.Parameters.AddWithValue("@powerLimit", info.PowerLimit);
            cmd.Parameters.AddWithValue("@acrossOceanDiff", info.AcrossOceanDiff);

            cmd.Parameters.AddWithValue("@sdkUuid", info.SDKUuid);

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

    public class QueryCreateResource : AbstractDBQuery
    {
        // 简易版本
        int uid;
        public QueryCreateResource(int uid)
        {
            this.uid = uid;
        }

       
        public override bool Execute()
        {
            m_result = 0;
            try
            {
                cmd.Parameters.Clear();

                string sqlString = CurrenciesLibrary.GetSelectSql();
                string sqlParametersString = CurrenciesLibrary.GetSelectParametersSql();

                cmd.CommandText = string.Format(@"INSERT INTO `character_resource` (`uid`,{0}) VALUES (@uid,{1});", sqlString, sqlParametersString);

                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@uid", uid);

                for (int i = 0; i < CurrenciesLibrary.Ids.Count; i++)
                {
                    int key = CurrenciesLibrary.Ids[i];
                    int value = CharacterInitLibrary.GetInitCurrencies(key);
                    string name = CurrenciesLibrary.Names[i];
                    cmd.Parameters.AddWithValue("@" + name, value);
                }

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

    public class QueryInsertDefaultCounter : AbstractDBQuery
    {
        // 简易版本创建角色 
        //string tableName;
        int uid;
        Dictionary<string, int> countList;

        public QueryInsertDefaultCounter(int uid, Dictionary<string, int> countList)
        {
            this.uid = uid;
            this.countList = countList;
        }
     

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();
            string column = string.Empty;
            string values = string.Empty;

            foreach (var kv in countList)
            {
                column += string.Format(",`{0}`", kv.Key);
                values += string.Format(",{0}", kv.Value);
            }

            cmd.CommandText = string.Format(@"INSERT INTO `game_counter` (`uid` {0}) VALUES (@uid {1});
                               INSERT INTO `game_counter_time` (`uid`) VALUES (@uid); ", column, values);

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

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

    public class QueryInsertDefaultRecharge : AbstractDBQuery
    {
        // 简易版本创建角色 
        int uid;

        public QueryInsertDefaultRecharge(int uid)
        {
            this.uid = uid;
        }
      
        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"INSERT INTO `recharge` (`pc_uid`) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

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


    class QueryGetOldAccountReward : AbstractDBQuery
    {
        // 简易版本创建角色 
        string tableName;
        string id;
        string channelName;
        public string rewards = "";

        public QueryGetOldAccountReward(string id, string table_name, string channelName)
        {
            this.id = id;
            tableName = table_name;
            this.channelName = channelName;
            if (string.IsNullOrEmpty(channelName))
            {
                this.channelName = "default";
            }
        }
        public override bool Execute()
        {
            m_result = 0;
            this.cmd.Parameters.Clear();

            this.cmd.CommandText = string.Format("SELECT rewards FROM {0} WHERE id=@id and channel_name=@channelName;", tableName);
            this.cmd.CommandType = System.Data.CommandType.Text;
            this.cmd.Parameters.AddWithValue("@id", id);
            this.cmd.Parameters.AddWithValue("@channelName", channelName);

            try
            {
                reader = this.cmd.ExecuteReader();
                while (reader.Read())
                {
                    rewards += reader.GetString(0);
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

    class QueryUpdateOldAccountReward : AbstractDBQuery
    {
        // 简易版本创建角色 
        string tableName;
        string id;
        string channelName;
        public string rewards = "";

        public QueryUpdateOldAccountReward(string id, string table_name, string channelName)
        {
            this.id = id;
            tableName = table_name;
            this.channelName = channelName;
            if (string.IsNullOrEmpty(channelName))
            {
                this.channelName = "default";
            }
        }
        public override bool Execute()
        {
            m_result = 0;
            this.cmd.Parameters.Clear();

            this.cmd.CommandText = string.Format("update  {0} set state=1 WHERE id=@id and channel_name=@channelName;", tableName);
            this.cmd.CommandType = System.Data.CommandType.Text;
            this.cmd.Parameters.AddWithValue("@id", id);
            this.cmd.Parameters.AddWithValue("@channelName", channelName);

            try
            {
                cmd.ExecuteNonQuery();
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

    public class QueryInsertDefaultHeros : AbstractDBQuery
    {
        public int ownerUid;
        List<HeroCreateModel> herosList = new List<HeroCreateModel>();

        public QueryInsertDefaultHeros(int uid, List<HeroCreateModel> herosList = null)
        {
            this.ownerUid = uid;
            if (herosList != null)
            {
                this.herosList = herosList;
            }
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            string itemString = "";
            if (herosList.Count > 0)
            {
                itemString = @"INSERT INTO `hero` (owner_uid, hero_id, equip_index, state, level, title_level, 
                    strength, physical, agility, outburst, awaken_level) VALUES ";

                for (int i = 0; i < herosList.Count; ++i)
                {
                    if (i != herosList.Count - 1)
                    {
                        itemString += String.Format("({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}),",
                            ownerUid, herosList[i].id, herosList[i].equipIndex, herosList[i].state, herosList[i].level, herosList[i].titleLevel,
                            herosList[i].strength, herosList[i].physical, herosList[i].agility, herosList[i].outburst, herosList[i].awakenLevel);
                    }
                    else
                    {
                        // 最后一条记录以分号结尾
                        itemString += String.Format("({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10});",
                            ownerUid, herosList[i].id, herosList[i].equipIndex, herosList[i].state, herosList[i].level, herosList[i].titleLevel,
                            herosList[i].strength, herosList[i].physical, herosList[i].agility, herosList[i].outburst, herosList[i].awakenLevel);
                    }
                }
                cmd.CommandText = itemString;
                cmd.CommandType = System.Data.CommandType.Text;
            }

            try
            {
                if (herosList != null && herosList.Count > 0)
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

    public class QueryInsertDefaultItems : AbstractDBQuery
    {
        public int ownerUid;
        List<ItemCreateModel> itemList = new List<ItemCreateModel>();

        public QueryInsertDefaultItems(int uid, List<ItemCreateModel> itemList = null)
        {
            this.ownerUid = uid;
            if (itemList != null)
            {
                this.itemList = itemList;
            }
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            string itemString = "";
            if (itemList.Count > 0)
            {
                itemString = @"INSERT INTO `items` (uid, ownerUid, typeId, equipIndex, pileNum, generateTime) VALUES ";

                for (int i = 0; i < itemList.Count; ++i)
                {
                    if (i != itemList.Count - 1)
                    {
                        itemString += String.Format("({0},{1},{2},{3},{4},{5}),", itemList[i].uid, ownerUid, itemList[i].typeId, itemList[i].equipIndex, itemList[i].num, itemList[i].time);
                    }
                    else
                    {
                        // 最后一条记录以分号结尾
                        itemString += String.Format("({0},{1},{2},{3},{4},{5});", itemList[i].uid, ownerUid, itemList[i].typeId, itemList[i].equipIndex, itemList[i].num, itemList[i].time);
                    }
                }
                cmd.CommandText = itemString;
                cmd.CommandType = System.Data.CommandType.Text;
            }

            try
            {
                if (itemList != null && itemList.Count > 0)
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

    public class QueryInsertDefaultHeroSlots : AbstractDBQuery
    {
        public int ownerUid;
        List<HeroCreateModel> herosList = new List<HeroCreateModel>();

        public QueryInsertDefaultHeroSlots(int uid, List<HeroCreateModel> herosList = null)
        {
            this.ownerUid = uid;
            if (herosList != null)
            {
                this.herosList = herosList;
            }
        }

       
        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            string itemString = "";
            if (herosList.Count > 0)
            {
                itemString = @"INSERT INTO `equip_slot` (ownerUid, heroId) VALUES ";

                for (int i = 0; i < herosList.Count; ++i)
                {
                    if (i != herosList.Count - 1)
                    {
                        itemString += String.Format("({0},{1}),",
                            ownerUid, herosList[i].id);
                    }
                    else
                    {
                        // 最后一条记录以分号结尾
                        itemString += String.Format("({0},{1});",
                            ownerUid, herosList[i].id);
                    }
                }
                cmd.CommandText = itemString;
                cmd.CommandType = System.Data.CommandType.Text;
            }

            try
            {
                if (herosList != null && herosList.Count > 0)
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

    public class QueryInsertDefaultHeroPos : AbstractDBQuery
    {
        public int ownerUid;
        public int heroId;
        public int pos;

        public QueryInsertDefaultHeroPos(int uid, int heroId, int pos = 7)
        {
            ownerUid = uid;
            this.heroId = heroId;
            this.pos = pos;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            string itemString = "";
            itemString = $"INSERT INTO `hero_pos` (uid, hero,posId) VALUES ({ownerUid},{heroId},{pos})";

            cmd.CommandText = itemString;
            cmd.CommandType = System.Data.CommandType.Text;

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

    public class QueryInsertArena : AbstractDBQuery
    {
        // 简易版本创建角色 
        //string tableName;
        int uid;

        public QueryInsertArena(int uid)
        {
            this.uid = uid;
        }
        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"INSERT INTO `arena` (`uid`) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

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

    public class QueryInsertCrossBattle : AbstractDBQuery
    {
        // 简易版本创建角色 
        //string tableName;
        int uid;

        public QueryInsertCrossBattle(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"INSERT INTO `cross_battle` (`uid`) VALUES (@uid); INSERT INTO `cross_boss_counter` (`uid`) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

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

    public class QueryInsertSecretArea : AbstractDBQuery
    {
        int uid;

        public QueryInsertSecretArea(int uid)
        {
            this.uid = uid;
        }
      
        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"INSERT INTO `secret_area` (`uid`) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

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

    public class QueryInsertPassCardRewardBase : AbstractDBQuery
    {
        int uid;
        int period;
        public QueryInsertPassCardRewardBase(int pcUid, int period)
        {
            uid = pcUid;
            this.period = period;
        }
        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"INSERT INTO passcard (uid,period) VALUES (@pcUid,@period);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", uid);
            cmd.Parameters.AddWithValue("@period", period);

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

    public class QueryInsertDraw : AbstractDBQuery
    {
        // 简易版本创建角色 
        //string tableName;
        int uid;

        public QueryInsertDraw(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"INSERT INTO `draw` (`uid`) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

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

    public class QueryInsertTower : AbstractDBQuery
    {
        int uid;

        public QueryInsertTower(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"INSERT INTO `tower` (`uid`,`nodeId`) VALUES (@uid,@nodeId);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@nodeId", 0);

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

    public class QueryInsertOnhook : AbstractDBQuery
    {
        int uid;

        public QueryInsertOnhook(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"INSERT INTO `onhook` (`uid`, `tireId`, `lastRewardTime`, `lastLookTime`, `lastRandomTime`) VALUES 
                                                (@uid,@tireId,@lastRewardTime,@lastLookTime,@lastRandomTime);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@tireId", 0);
            cmd.Parameters.AddWithValue("@lastRewardTime", DateTime.Now);
            cmd.Parameters.AddWithValue("@lastLookTime", 0);
            cmd.Parameters.AddWithValue("@lastRandomTime", 0);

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

    public class QueryInsertPushFigure : AbstractDBQuery
    {
        int uid;

        public QueryInsertPushFigure(int uid)
        {
            this.uid = uid;
        }
    
        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"INSERT INTO `push_figure` (`uid`, `id`, `status`) VALUES (@uid,@id,@status);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@id", PushFigureLibrary.FirstId);
            cmd.Parameters.AddWithValue("@status", (int)PushFigureStatus.NotOpen);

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

    public class QueryInsertHunting : AbstractDBQuery
    {
        int uid;

        public QueryInsertHunting(int uid)
        {
            this.uid = uid;
        }
       
        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"INSERT INTO `hunting` (`uid`, `research`) VALUES (@uid,@research);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@research", 0);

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

    public class QueryInsertActivityFinishState : AbstractDBQuery
    {
        int uid;

        public QueryInsertActivityFinishState(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `task_finish_state` (uid) VALUES (@uid);
                                INSERT INTO `activity` (uid) VALUES (@uid);";


            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertGarden : AbstractDBQuery
    {
        int uid;

        public QueryInsertGarden(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `garden` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertIslandHigh : AbstractDBQuery
    {
        int uid;

        public QueryInsertIslandHigh(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `islandhigh` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertIslandHighGift : AbstractDBQuery
    {
        int uid;

        public QueryInsertIslandHighGift(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `island_high_gift` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertTrident : AbstractDBQuery
    {
        private int uid;

        public QueryInsertTrident(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = "INSERT INTO `trident` (`uid`) VALUES (@uid);";
            cmd.CommandType = System.Data.CommandType.Text;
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
            return true;
        }
    }

    public class QueryInsertDragoonBoat : AbstractDBQuery
    {
        int uid;

        public QueryInsertDragoonBoat(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `dragon_boat` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertIslandChallenge: AbstractDBQuery
    {
        int uid;

        public QueryInsertIslandChallenge(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"INSERT INTO `island_challenge` (`uid`,`nodeId`) VALUES (@uid,@nodeId);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@nodeId", 0);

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

    public class QueryInsertCarnivalBoss : AbstractDBQuery
    {
        int uid;

        public QueryInsertCarnivalBoss(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `carnival_boss` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertCarnivalRecharge : AbstractDBQuery
    {
        int uid;

        public QueryInsertCarnivalRecharge(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `carnival_recharge` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertRoulette : AbstractDBQuery
    {
        int uid;

        public QueryInsertRoulette(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO roulette (uid) VALUES (@uid);";
            cmd.CommandType = System.Data.CommandType.Text;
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
            return true;
        }
    }

    public class QueryInsertCanoe : AbstractDBQuery
    {
        int uid;

        public QueryInsertCanoe(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `canoe` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertMainBattleQueue : AbstractDBQuery
    {
        int uid,queueNum;
        string queueName;

        public QueryInsertMainBattleQueue(int uid, int queueNum, string queueName)
        {
            this.uid = uid;
            this.queueNum = queueNum;
            this.queueName = queueName;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `main_battle_queue` (uid, queueNum, queueName, battleState) VALUES (@uid,@queueNum,@queueName,1);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@queueNum", queueNum);
            cmd.Parameters.AddWithValue("@queueName", queueName);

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

            return true;
        }
    }

    public class QueryInsertMidAutumn : AbstractDBQuery
    {
        int uid;

        public QueryInsertMidAutumn(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `mid_autumn` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertThemeFirework : AbstractDBQuery
    {
        int uid;

        public QueryInsertThemeFirework(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `theme_firework` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }


    public class QueryInsertCrossChallenge : AbstractDBQuery
    {
        int uid;

        public QueryInsertCrossChallenge(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"INSERT INTO `cross_challenge` (`uid`) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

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


    public class QueryInsertNineTest : AbstractDBQuery
    {
        int uid;

        public QueryInsertNineTest(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `nine_test` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertWarehouseResource : AbstractDBQuery
    {
        // 简易版本
        int uid;
        public QueryInsertWarehouseResource(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `warehouse_resource` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertSchoolTaskFinish : AbstractDBQuery
    {
        int uid;

        public QueryInsertSchoolTaskFinish(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `school_task_finish` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertDefaultSchoolTasks : AbstractDBQuery
    {
        public int uid;
        List<CommonTaskModel> list = new List<CommonTaskModel>();

        public QueryInsertDefaultSchoolTasks(int uid, Dictionary<int, CommonTaskModel> dic)
        {
            this.uid = uid;
            if (dic != null)
            {
                foreach (var item in dic)
                {
                    list.Add(item.Value);
                }
            }
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            string itemString = "";
            if (list.Count > 0)
            {
                itemString = @"INSERT INTO `school_task` (uid, taskId, taskType) VALUES ";             

                for (int i = 0; i < list.Count; ++i)
                {
                    if (i != list.Count - 1)
                    {
                        itemString += string.Format("({0},{1},{2}),",
                            uid, list[i].Id, list[i].TaskType);
                    }
                    else
                    {
                        // 最后一条记录以分号结尾
                        itemString += string.Format("({0},{1},{2});",
                            uid, list[i].Id, list[i].TaskType);
                    }
                }
                cmd.CommandText = itemString;
                cmd.CommandType = System.Data.CommandType.Text;
            }

            try
            {
                if (list != null && list.Count > 0)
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

    public class QueryInsertAnswerQuestion : AbstractDBQuery
    {
        int uid;

        public QueryInsertAnswerQuestion(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `answer_question` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertWebPayRechargeRebate : AbstractDBQuery
    {
        int uid;

        public QueryInsertWebPayRechargeRebate(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `webpay_recharge_rebate` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertDiamondRebate : AbstractDBQuery
    {
        int uid;

        public QueryInsertDiamondRebate(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `diamond_rebate` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertXuanBox : AbstractDBQuery
    {
        int uid;

        public QueryInsertXuanBox(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `xuan_box` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertWishLantern : AbstractDBQuery
    {
        int uid;

        public QueryInsertWishLantern(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `wish_lantern` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertDaysRecharge: AbstractDBQuery
    {
        int uid;

        public QueryInsertDaysRecharge(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `days_recharge` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertShrekland : AbstractDBQuery
    {
        int uid;

        public QueryInsertShrekland(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `shrekland` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }

    public class QueryInsertSpaceTimeTower : AbstractDBQuery
    {
        int uid;

        public QueryInsertSpaceTimeTower(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `space_time_tower` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }
    
    public class QueryInsertDomainBenediction : AbstractDBQuery
    {
        int uid;

        public QueryInsertDomainBenediction(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `domain_benediction` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }
    public class QueryInsertDriftExplore : AbstractDBQuery
    {
        int uid;

        public QueryInsertDriftExplore(int pc_uid)
        {
            uid = pc_uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `drift_explore` (uid) VALUES (@uid);";

            cmd.CommandType = System.Data.CommandType.Text;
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

            return true;
        }
    }
}
