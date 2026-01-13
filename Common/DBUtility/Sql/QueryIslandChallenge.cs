using System;
using ServerModels;

namespace DBUtility
{
    public class QueryLoadIslandChallenge: AbstractDBQuery
    {
        private int uid;
        public IslandChallengeDBInfo IslandChallengeDBInfo { get; private set; }

        public QueryLoadIslandChallenge(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT nodeId,id, battlePower,task,reward,deadHero,shop,heroHp,startTime,heroPos,reviveCount,skillEnergy,
heroLevel,period,soulBoneList,winInfo,nodeRewarded FROM `island_challenge` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    IslandChallengeDBInfo = new IslandChallengeDBInfo();
                    IslandChallengeDBInfo.NodeId = reader.GetInt32(0);
                    IslandChallengeDBInfo.TaskId = reader.GetInt32(1);
                    IslandChallengeDBInfo.BattlePower = reader.GetInt32(2);
                    IslandChallengeDBInfo.NodeTaskInfo = reader.GetString(3);
                    IslandChallengeDBInfo.RewardList = reader.GetString(4);
                    IslandChallengeDBInfo.DeadHeroList = reader.GetString(5);
                    IslandChallengeDBInfo.ShopList = reader.GetString(6);
                    IslandChallengeDBInfo.HeroHp = reader.GetString(7);
                    IslandChallengeDBInfo.StartTime = reader.GetDateTime(8);
                    IslandChallengeDBInfo.HeroPos = reader.GetString(9);
                    IslandChallengeDBInfo.ReviveCount = reader.GetInt32(10);
                    IslandChallengeDBInfo.SkillEnergy = reader.GetString(11);
                    IslandChallengeDBInfo.HeroLevel = reader.GetInt32(12);
                    IslandChallengeDBInfo.Period = reader.GetInt32(13);
                    IslandChallengeDBInfo.SoulBoneList = reader.GetString(14);
                    IslandChallengeDBInfo.WinInfo = reader.GetString(15);
                    IslandChallengeDBInfo.NodeRewarded = reader.GetBoolean(16);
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

    public class QueryUpdateIslandChallengeSoulBoneInfo : AbstractDBQuery
    {
        int uid;
        string soulBoneList;

        public QueryUpdateIslandChallengeSoulBoneInfo(int uid, string soulBoneList)
        {
            this.uid = uid;
            this.soulBoneList = soulBoneList;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `island_challenge` SET `soulBoneList`=@soulBoneList WHERE `uid`=@uid;";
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
            return true;
        }
    }

    public class QueryUpdateIslandChallenge : AbstractDBQuery
    {
        int uid;
        IslandChallengeDBInfo info;

        public QueryUpdateIslandChallenge(int uid, IslandChallengeDBInfo info)
        {
            this.uid = uid;
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `island_challenge` SET `period`=@period,`nodeId`=@nodeId, `id`=@id, `battlePower`=@battlePower,`startTime`=@startTime,`reward`=@reward,`task`=@task,`deadHero`=@deadHero,
                                                `shop`=@shop,`heroPos`=@heroPos,`heroHp`=@heroHp,`reviveCount`=@reviveCount,`skillEnergy`=@skillEnergy,`soulBoneList`=@soulBoneList,`winInfo`=@winInfo,`nodeRewarded`=@nodeRewarded WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@nodeId", info.NodeId);
            cmd.Parameters.AddWithValue("@id", info.TaskId);
            cmd.Parameters.AddWithValue("@battlePower", info.BattlePower);
            cmd.Parameters.AddWithValue("@heroLevel", info.HeroLevel);
            cmd.Parameters.AddWithValue("@startTime", info.StartTime);
            cmd.Parameters.AddWithValue("@task", info.NodeTaskInfo);
            cmd.Parameters.AddWithValue("@reward", info.RewardList);
            cmd.Parameters.AddWithValue("@deadHero", info.DeadHeroList);
            cmd.Parameters.AddWithValue("@shop", info.ShopList);
            cmd.Parameters.AddWithValue("@heroPos", info.HeroPos);
            cmd.Parameters.AddWithValue("@heroHp", info.HeroHp);
            cmd.Parameters.AddWithValue("@reviveCount", info.ReviveCount);
            cmd.Parameters.AddWithValue("@skillEnergy", info.SkillEnergy);
            cmd.Parameters.AddWithValue("@period", info.Period);
            cmd.Parameters.AddWithValue("@soulBoneList", info.SoulBoneList);
            cmd.Parameters.AddWithValue("@winInfo", info.WinInfo);
            cmd.Parameters.AddWithValue("@nodeRewarded", info.NodeRewarded);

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

    public class QueryUpdateIslandChallengeWinInfo : AbstractDBQuery
    {
        int uid;
        string winInfo;
        private bool nodeRewarded;

        public QueryUpdateIslandChallengeWinInfo(int uid, string winInfo, bool reward)
        {
            this.uid = uid;
            this.winInfo = winInfo;
            this.nodeRewarded = reward;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `island_challenge` SET `winInfo`=@winInfo,`nodeRewarded`=@nodeRewarded WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@winInfo", winInfo);
            cmd.Parameters.AddWithValue("@nodeRewarded", nodeRewarded);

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

    public class QueryUpdateIslandChallengeHeroAndMonsterHP : AbstractDBQuery
    {
        int uid, reviveCount;
        string heroHp, deadHero, heroPos, skillEnergy,winInfo;

        public QueryUpdateIslandChallengeHeroAndMonsterHP(int uid, string heroPos, string heroHp, string deadHero, int reviveCount, string skillEnergy,string winInfo)
        {
            this.uid = uid;
            this.heroHp = heroHp;
            this.heroPos = heroPos;
            this.deadHero = deadHero;
            this.reviveCount = reviveCount;
            this.skillEnergy = skillEnergy;
            this.winInfo = winInfo;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `island_challenge` SET `heroPos`=@heroPos,`deadHero`=@deadHero,`heroHp`=@heroHp,`reviveCount`=@reviveCount,`skillEnergy`=@skillEnergy,`winInfo`=@winInfo WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroPos", heroPos);
            cmd.Parameters.AddWithValue("@heroHp", heroHp);
            cmd.Parameters.AddWithValue("@deadHero",deadHero);
            cmd.Parameters.AddWithValue("@reviveCount", reviveCount);
            cmd.Parameters.AddWithValue("@skillEnergy", skillEnergy);
            cmd.Parameters.AddWithValue("@winInfo", winInfo);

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

    public class QueryUpdateIslandChallengeShopItem : AbstractDBQuery
    {
        int uid;
        string shopInfo;

        public QueryUpdateIslandChallengeShopItem(int uid, string shopInfo)
        {
            this.uid = uid;
            this.shopInfo = shopInfo;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `island_challenge` SET `shop`=@shop WHERE `uid`=@uid;";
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
            return true;
        }
    }

    public class QueryUpdateIslandChallengeNodeTask : AbstractDBQuery
    {
        int uid, nodeId, taskId;
        string shopInfo, soulBoneList;

        public QueryUpdateIslandChallengeNodeTask(int uid, int nodeId, int taskId, string shopInfo, string soulBoneList)
        {
            this.uid = uid;
            this.nodeId = nodeId;
            this.taskId = taskId;
            this.shopInfo = shopInfo;
            this.soulBoneList = soulBoneList;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `island_challenge` SET `nodeId`=@nodeId,`id`=@Id,`shop`=@shop,`soulBoneList`=@soulBoneList WHERE `uid`=@uid;";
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
            return true;
        }
    }

    public class QueryUpdateIslandChallengeReward : AbstractDBQuery
    {
        int uid;
        string rewardInfo;
        private bool nodeRewarded;

        public QueryUpdateIslandChallengeReward(int uid, string rewardInfo, bool nodeReward)
        {
            this.uid = uid;
            this.rewardInfo = rewardInfo;
            this.nodeRewarded = nodeReward;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `island_challenge` SET `reward`=@reward, `nodeRewarded`=@nodeRewarded WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@reward", rewardInfo);
            cmd.Parameters.AddWithValue("@nodeRewarded", nodeRewarded);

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

    public class QueryIslandChallengeUpdateBattlePower : AbstractDBQuery
    {
        int uid, battlePower, heroLevel;

        public QueryIslandChallengeUpdateBattlePower(int uid, int battlePower, int heroLevel)
        {
            this.uid = uid;
            this.battlePower = battlePower;
            this.heroLevel = heroLevel;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `island_challenge` SET `battlePower`=@battlePower,`heroLevel`=@heroLevel WHERE `uid`=@uid;";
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
            return true;
        }
    }
}
