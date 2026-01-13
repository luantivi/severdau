using MySql.Data.MySqlClient;
using ServerModels;
using System;

namespace DBUtility
{
    public class QueryLoadTower : AbstractDBQuery
    {
        private int uid;
        public TowerDBInfo TowerDBInfo { get; private set; }

        public QueryLoadTower(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT nodeId,id, battlePower,task,reward,buff,deadHero,shop,heroHp,monsterHp,startTime,heroPos,reviveCount,skillEnergy,heroLevel,period,soulBoneList FROM `tower` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    TowerDBInfo = new TowerDBInfo();
                    TowerDBInfo.NodeId = reader.GetInt32(0);
                    TowerDBInfo.TaskId = reader.GetInt32(1);
                    TowerDBInfo.BattlePower = reader.GetInt32(2);
                    TowerDBInfo.NodeTaskInfo = reader.GetString(3);
                    TowerDBInfo.RewardList = reader.GetString(4);
                    TowerDBInfo.BuffListList = reader.GetString(5);
                    TowerDBInfo.DeadHeroList = reader.GetString(6);
                    TowerDBInfo.ShopList = reader.GetString(7);
                    TowerDBInfo.HeroHp = reader.GetString(8);
                    TowerDBInfo.MonsterHP = reader.GetString(9);
                    TowerDBInfo.StartTime = reader.GetDateTime(10);
                    TowerDBInfo.HeroPos = reader.GetString(11);
                    TowerDBInfo.ReviveCount = reader.GetInt32(12);
                    TowerDBInfo.SkillEnergy = reader.GetString(13);
                    TowerDBInfo.HeroLevel = reader.GetInt32(14);
                    TowerDBInfo.Period = reader.GetInt32(15);
                    TowerDBInfo.SoulBoneList = reader.GetString(16);
                    break;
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

    public class QueryUpdateTowerSoulBoneInfo : AbstractDBQuery
    {
        int uid;
        string soulBoneList;

        public QueryUpdateTowerSoulBoneInfo(int uid, string soulBoneList)
        {
            this.uid = uid;
            this.soulBoneList = soulBoneList;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `tower` SET `soulBoneList`=@soulBoneList WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@soulBoneList", soulBoneList);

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

    public class QueryUpdateTower : AbstractDBQuery
    {
        int uid;
        TowerDBInfo info;

        public QueryUpdateTower(int uid, TowerDBInfo info)
        {
            this.uid = uid;
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `tower` SET `period`=@period,`nodeId`=@nodeId, `id`=@id, `battlePower`=@battlePower,`startTime`=@startTime,`reward`=@reward,`task`=@task,`buff`=@buff,`deadHero`=@deadHero,
                                                `shop`=@shop,`heroPos`=@heroPos,`heroHp`=@heroHp,`monsterHp`=@monsterHp,`reviveCount`=@reviveCount,`skillEnergy`=@skillEnergy,`soulBoneList`=@soulBoneList WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@nodeId", info.NodeId);
            cmd.Parameters.AddWithValue("@id", info.TaskId);
            cmd.Parameters.AddWithValue("@battlePower", info.BattlePower);
            cmd.Parameters.AddWithValue("@heroLevel", info.HeroLevel);
            cmd.Parameters.AddWithValue("@startTime", info.StartTime);
            cmd.Parameters.AddWithValue("@task", info.NodeTaskInfo);
            cmd.Parameters.AddWithValue("@reward", info.RewardList);
            cmd.Parameters.AddWithValue("@buff", info.BuffListList);
            cmd.Parameters.AddWithValue("@deadHero", info.DeadHeroList);
            cmd.Parameters.AddWithValue("@shop", info.ShopList);
            cmd.Parameters.AddWithValue("@heroPos", info.HeroPos);
            cmd.Parameters.AddWithValue("@heroHp", info.HeroHp);
            cmd.Parameters.AddWithValue("@monsterHp", info.MonsterHP);
            cmd.Parameters.AddWithValue("@reviveCount", info.ReviveCount);
            cmd.Parameters.AddWithValue("@skillEnergy", info.SkillEnergy);
            cmd.Parameters.AddWithValue("@period", info.Period);
            cmd.Parameters.AddWithValue("@soulBoneList", info.SoulBoneList);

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

    public class QueryUpdateTowerBuff : AbstractDBQuery
    {
        int uid;
        string buffInfo;

        public QueryUpdateTowerBuff(int uid, string buffInfo)
        {
            this.uid = uid;
            this.buffInfo = buffInfo;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `tower` SET `buff`=@buff WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@buff", buffInfo);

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

    public class QueryUpdateTowerHeroAndMonsterHP : AbstractDBQuery
    {
        int uid, reviveCount;
        string heroHp, monsterHp, deadHero, heroPos, skillEnergy;

        public QueryUpdateTowerHeroAndMonsterHP(int uid, string heroPos, string heroHp, string monsterHp, string deadHero, int reviveCount, string skillEnergy)
        {
            this.uid = uid;
            this.heroHp = heroHp;
            this.heroPos = heroPos;
            this.monsterHp = monsterHp;
            this.deadHero = deadHero;
            this.reviveCount = reviveCount;
            this.skillEnergy = skillEnergy;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `tower` SET `heroPos`=@heroPos,`deadHero`=@deadHero,`heroHp`=@heroHp,`monsterHp`=@monsterHp,`reviveCount`=@reviveCount,`skillEnergy`=@skillEnergy WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroPos", heroPos);
            cmd.Parameters.AddWithValue("@heroHp", heroHp);
            cmd.Parameters.AddWithValue("@deadHero",deadHero);
            cmd.Parameters.AddWithValue("@monsterHp", monsterHp);
            cmd.Parameters.AddWithValue("@reviveCount", reviveCount);
            cmd.Parameters.AddWithValue("@skillEnergy", skillEnergy);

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

    public class QueryUpdateTowerShopItem : AbstractDBQuery
    {
        int uid;
        string shopInfo;

        public QueryUpdateTowerShopItem(int uid, string shopInfo)
        {
            this.uid = uid;
            this.shopInfo = shopInfo;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `tower` SET `shop`=@shop WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@shop", shopInfo);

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

    public class QueryUpdateTowerNodeTask : AbstractDBQuery
    {
        int uid, nodeId, taskId;
        string shopInfo, soulBoneList;

        public QueryUpdateTowerNodeTask(int uid, int nodeId, int taskId, string shopInfo, string soulBoneList)
        {
            this.uid = uid;
            this.nodeId = nodeId;
            this.taskId = taskId;
            this.shopInfo = shopInfo;
            this.soulBoneList = soulBoneList;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `tower` SET `nodeId`=@nodeId,`id`=@Id,`shop`=@shop,`soulBoneList`=@soulBoneList WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@nodeId", nodeId);
            cmd.Parameters.AddWithValue("@id", taskId);
            cmd.Parameters.AddWithValue("@shop", shopInfo);
            cmd.Parameters.AddWithValue("@soulBoneList", soulBoneList);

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

    public class QueryUpdateTowerReward : AbstractDBQuery
    {
        int uid;
        string rewardInfo;

        public QueryUpdateTowerReward(int uid, string rewardInfo)
        {
            this.uid = uid;
            this.rewardInfo = rewardInfo;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `tower` SET `reward`=@reward WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@reward", rewardInfo);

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

    public class QueryTowerUpdateBattlePower : AbstractDBQuery
    {
        int uid, battlePower, heroLevel;

        public QueryTowerUpdateBattlePower(int uid, int battlePower, int heroLevel)
        {
            this.uid = uid;
            this.battlePower = battlePower;
            this.heroLevel = heroLevel;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `tower` SET `battlePower`=@battlePower,`heroLevel`=@heroLevel WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@battlePower", battlePower);
            cmd.Parameters.AddWithValue("@heroLevel", heroLevel);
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
