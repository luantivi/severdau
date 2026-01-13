using CommonUtility;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadCrossBossCounter : AbstractDBQuery
    {
        private int uid;
        public CrossBossCounterInfo Info = new CrossBossCounterInfo();

        public QueryLoadCrossBossCounter(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `score`, `passReward`, `blessingNum`, `blessingMultiple`, `itemList`,`hiddenWeaponNum`,`hiddenWeaponGet`,`rewardList`,`hiddenWeaponRingNum`,`seaTreasureNum`,`seaTreasureNumRewards` FROM `cross_boss_counter` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Info.Score = reader.GetInt32(0);
                    Info.PassReward = reader.GetInt32(1);
                    Info.BlessingNum = reader.GetInt32(2);
                    Info.BlessingMultiple = reader.GetInt32(3);
                    string items = reader.GetString(4);
                    string[] list = StringSplit.GetArray("|", items);
                    foreach (var item in list)
                    {
                        Info.ItemList.Add(int.Parse(item));
                    }
                    Info.HiddenWeaponNum = reader.GetInt32(5);
                    Info.HiddenWeaponGet = reader.GetInt32(6);
                    string rewards = reader.GetString(7);
                    string[] rewardList = StringSplit.GetArray("|", rewards);
                    foreach (var item in rewardList)
                    {
                        Info.HiddenWeaponNumRewards.Add(int.Parse(item));
                    }
                    Info.HiddenWeaponRingNum = reader.GetInt32(8);
                    Info.SeaTreasureNum = reader.GetInt32(9);
                    string seaTreaureRewards = reader.GetString(10);
                    string[] seaTreaureRewardList = StringSplit.GetArray("|", seaTreaureRewards);
                    foreach (var item in seaTreaureRewardList)
                    {
                        Info.SeaTreasureNumRewards.Add(int.Parse(item));
                    }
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

    public class QueryUpdateCrossBossReward : AbstractDBQuery
    {
        private int uid;       
        private int passReward;
        private int score;
        public QueryUpdateCrossBossReward(int uid, int passReward, int score)
        {
            this.uid = uid;
            this.passReward = passReward;
            this.score = score;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `cross_boss_counter` SET `passReward`=@passReward,`score`=@score WHERE `uid`=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@passReward", passReward);
            cmd.Parameters.AddWithValue("@score", score);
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

    public class QuerySetCrossBossPassReward : AbstractDBQuery
    {
        private int passReward;
        public QuerySetCrossBossPassReward(int passReward)
        {
            this.passReward = passReward;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `cross_boss_counter` SET `passReward`=@passReward ;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@passReward", passReward);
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

    public class QuerySetCrossBossRankReward : AbstractDBQuery
    {
        private int score;
        public QuerySetCrossBossRankReward(int score)
        {
            this.score = score;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `cross_boss_counter` SET `score`=@score ;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@score", score);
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

        public class QueryUpdateSeaTreasureBlessing : AbstractDBQuery
        {
            private int uid;
            private int blessingNum;
            private int blessingMultiple;
            private List<int> itemList;
            private int seaTreasureNum;
            public QueryUpdateSeaTreasureBlessing(int uid, int num, int multiple, List<int> itemList, int seaTreasureNum)
            {
                this.uid = uid;
                this.blessingNum = num;
                this.blessingMultiple = multiple;
                this.itemList = itemList;
                this.seaTreasureNum = seaTreasureNum;
            }

            public override bool Execute()
            {
                string items = string.Empty;
                //foreach (var item in itemList)
                //{
                //    items += item + "|";
                //}
                if (itemList.Count > 0)
                {
                    items = string.Join("|", itemList);
                }

                cmd.CommandText = string.Format(@"UPDATE `cross_boss_counter` SET `blessingNum`=@blessingNum,`blessingMultiple`=@blessingMultiple, 
                                            itemList=@itemList, `seaTreasureNum`=@seaTreasureNum WHERE `uid`=@uid;");
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@uid", uid);
                cmd.Parameters.AddWithValue("@blessingNum", blessingNum);
                cmd.Parameters.AddWithValue("@blessingMultiple", blessingMultiple);
                cmd.Parameters.AddWithValue("@itemList", items);
                cmd.Parameters.AddWithValue("@seaTreasureNum", seaTreasureNum);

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

        public class QueryUpdateHiddenWeapon : AbstractDBQuery
        {
            private int uid;
            private int hiddenWeaponNum;
            private int hiddenWeaponGet;
            private int hiddenWeaponRingNum;
            private List<int> mumRewards;
            public QueryUpdateHiddenWeapon(int uid, int num, int get, List<int> mumRewards, int ringNum)
            {
                this.uid = uid;
                this.hiddenWeaponNum = num;
                this.hiddenWeaponGet = get;
                this.mumRewards = mumRewards;
                this.hiddenWeaponRingNum = ringNum;
            }

            public override bool Execute()
            {
                string rewardList = string.Empty;
                if (mumRewards.Count > 0)
                {
                    rewardList = string.Join("|", mumRewards);
                }

                cmd.CommandText = string.Format(@"UPDATE `cross_boss_counter` SET `hiddenWeaponNum`=@hiddenWeaponNum,`hiddenWeaponGet`=@hiddenWeaponGet ,
                                                            `rewardList`=@rewardList,`hiddenWeaponRingNum`=@hiddenWeaponRingNum   WHERE `uid`=@uid;");
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@uid", uid);
                cmd.Parameters.AddWithValue("@hiddenWeaponNum", hiddenWeaponNum);
                cmd.Parameters.AddWithValue("@hiddenWeaponGet", hiddenWeaponGet);
                cmd.Parameters.AddWithValue("@rewardList", rewardList);
                cmd.Parameters.AddWithValue("@hiddenWeaponRingNum", hiddenWeaponRingNum);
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

        public class QueryClearHiddenWeapon : AbstractDBQuery
        {
            //public QueryClearHiddenWeapon()
            //{
            //}

            public override bool Execute()
            {
                cmd.CommandText = string.Format(@"UPDATE `cross_boss_counter` SET `hiddenWeaponNum`=0,`hiddenWeaponGet`=0 ,
                                                            `rewardList`='',`hiddenWeaponRingNum`=0;");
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

        public class QueryClearSeaTreasureBlessing : AbstractDBQuery
        {
            public override bool Execute()
            {

                cmd.CommandText = string.Format(@"UPDATE `cross_boss_counter` SET `blessingNum`=0,`blessingMultiple`=1, itemList='',
                                                        `seaTreasureNum`=0, `seaTreasureNumRewards`='' ;");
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

        public class QueryClearGarden : AbstractDBQuery
        {
            public override bool Execute()
            {
                cmd.CommandText = string.Format(@"UPDATE `garden` SET `score`=0,`seedInfo`='', scoreReward='';");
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

        public class QueryUpdateSeaTreasureNumRewards : AbstractDBQuery
        {
            private int uid;
            private List<int> mumRewardList;
            public QueryUpdateSeaTreasureNumRewards(int uid, List<int> mumRewardList)
            {
                this.uid = uid;             
                this.mumRewardList = mumRewardList;
            }

            public override bool Execute()
            {
                string numRewards = string.Empty;
                //foreach (var item in itemList)
                //{
                //    items += item + "|";
                //}
                if (mumRewardList.Count > 0)
                {
                    numRewards = string.Join("|", mumRewardList);
                }

                cmd.CommandText = string.Format(@"UPDATE `cross_boss_counter` SET `seaTreasureNumRewards`=@seaTreasureNumRewards WHERE `uid`=@uid;");
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@uid", uid);
                cmd.Parameters.AddWithValue("@seaTreasureNumRewards", numRewards);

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
}
