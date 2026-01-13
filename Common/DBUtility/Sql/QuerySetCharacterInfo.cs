using System;
using CommonUtility;
using ServerModels;
using DataProperty;
using ServerModels.PlayerChar;
using ServerShared;

namespace DBUtility
{
    public class QuerySetMainId : AbstractDBQuery
    {
        int uid;
        int mainId;
        public QuerySetMainId(int uid, int main_id)
        {
            this.uid = uid;
            mainId = main_id;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET `main`=@main WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@main", mainId);
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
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

    public class QuerySetMap : AbstractDBQuery
    {
        int uid;
        int mapId;
        int channel;
        float posX;
        float posY;
        public QuerySetMap(int uid, int map_id, int channel, float pos_x, float pos_y)
        {
            this.uid = uid;
            mapId = map_id;
            this.channel = channel;
            posX = pos_x;
            posY = pos_y;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET `mapId`=@mapId,`channel`=@channel,`posX`=@posX,`posY`=@posY WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@mapId", mapId);
            cmd.Parameters.AddWithValue("@channel", channel);
            cmd.Parameters.AddWithValue("@posX", posX);
            cmd.Parameters.AddWithValue("@posY", posY);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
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

    public class QuerySetPlayerCharInfo : AbstractDBQuery
    {
        private PlayerCharInfo pc;
        private DateTime lastRefreshTime;
        private DateTime now;
        public QuerySetPlayerCharInfo(PlayerCharInfo pc, DateTime lastRefreshTime, DateTime now)
        {
            this.pc = pc;
            this.lastRefreshTime = lastRefreshTime;
            this.now = now;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET  `mapId`=@mapId, `posX`=@posX, `posY`=@posY, `channel`=@channel,
                `lastLoginTime`=@lastLoginTime,
                `lastOfflineTime`= @lastOfflineTime,`lastPhyRecoveryTime`=@lastPhyRecoveryTime, `hero`=@hero, `cumulateDays`=@cumulateDays, `cumulateOnlineTime`=@cumulateOnlineTime WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", pc.Uid);
            cmd.Parameters.AddWithValue("@mapId", pc.MapId);
            cmd.Parameters.AddWithValue("@posX", pc.PosX);
            cmd.Parameters.AddWithValue("@posY", pc.PosY);
            cmd.Parameters.AddWithValue("@channel", pc.Channel);
            cmd.Parameters.AddWithValue("@lastLoginTime", pc.LastLoginTime.ToString());
            //cmd.Parameters.AddWithValue("@lastLevelUpTime", pc.LastLevelUpTime.ToString());
            //cmd.Parameters.AddWithValue("@lastRefreshTime", lastRefreshTime.ToString());
            cmd.Parameters.AddWithValue("@lastOfflineTime", now.ToString());
            cmd.Parameters.AddWithValue("@lastPhyRecoveryTime", pc.LastPhyRecoveryTime);
            cmd.Parameters.AddWithValue("@hero", pc.HeroInfo);
            //cmd.Parameters.AddWithValue("@LAST_OFFLINE_TIME", _pc.LastOfflineTime.ToString());
            //cmd.Parameters.AddWithValue("@OFFLINE_MINUTES", _pc.OfflineMinutes);
            cmd.Parameters.AddWithValue("@cumulateDays", pc.CumulateDays);
            cmd.Parameters.AddWithValue("@cumulateOnlineTime", pc.CumulateOnlineTime);

            try
            {
                cmd.ExecuteNonQuery();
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


    public class QuerySetFashion : AbstractDBQuery
    {
        int pcUid;
        int id;
        bool isEquip;

        public QuerySetFashion(int pc_uid, int fashionId, bool isEquip = true)
        {
            pcUid = pc_uid;
            this.id = fashionId;
            this.isEquip = isEquip;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET `fashionId`=@fashionId WHERE `uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@fashionId", id);
            cmd.Parameters.AddWithValue("@pcUid", pcUid);

            try
            {
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = -1;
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

    public class QuerySetBattlePower : AbstractDBQuery
    {
        int pcUid;
        int battlePower;

        public QuerySetBattlePower(int pc_uid, int battlePower)
        {
            pcUid = pc_uid;
            this.battlePower = battlePower;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET `battlePower`=@battlePower WHERE `uid`=@pcUid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@battlePower", battlePower);
            cmd.Parameters.AddWithValue("@pcUid", pcUid);

            try
            {
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = -1;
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

    public class QueryUpdateLastRefresh : AbstractDBQuery
    {
        private int uid;
        private DateTime lastRefreshTime;
        /// <summary>
        /// （借用），CoinLastRefresh现在代表不单单是货币，代表所有系统刷新的最后一次刷新时间；
        /// </summary>
        /// <param name="pc"></param>
        public QueryUpdateLastRefresh(int uid, DateTime lastRefreshTime)
        {
            this.uid = uid;
            this.lastRefreshTime = lastRefreshTime;
        }

        override public bool Execute()
        {
            cmd.CommandText = @"UPDATE `character` SET `lastRefreshTime` =@time WHERE uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@time", lastRefreshTime.ToString());

            try
            {
                cmd.ExecuteNonQuery();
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


//    public class QuerySyncDelayCurrencies : AbstractDBQuery
//    {
//        int uid;
//        int exp;
//        int gold;
//        int physical;
//        int fashionCoin;
//        string tableName;
//        public QuerySyncDelayCurrencies(string table_name, int uid, int exp, int gold, int physical, int fashionCoin)
//        {
//            this.uid = uid;
//            this.exp = exp;
//            this.gold = gold;
//            this.physical = physical;
//            this.fashionCoin = fashionCoin;
//            tableName = table_name;
//        }

//        override public bool Execute()
//        {
//            cmd.CommandText = string.Format("UPDATE `{0}` SET `Exp`=@exp, `GOLD`=@gold , `Physical`=@physical, `FashionCoin`=@fashionCoin WHERE `pc_uid`=@uid;COMMIT;", tableName);
//            cmd.CommandType = System.Data.CommandType.Text;
//            cmd.Parameters.AddWithValue("@uid", uid);
//            cmd.Parameters.AddWithValue("@exp", exp);
//            cmd.Parameters.AddWithValue("@gold", gold);
//            cmd.Parameters.AddWithValue("@physical", physical);
//            cmd.Parameters.AddWithValue("@fashionCoin", fashionCoin);
//            cmd.CommandType = System.Data.CommandType.Text;
//            try
//            {
//                cmd.ExecuteNonQuery();
//            }
//            catch (Exception e)
//            {
//                m_result = null;
//                ErrorText = ErrorLogText(e);
//                return false;
//            }

//            return true;
//        }
//    }



