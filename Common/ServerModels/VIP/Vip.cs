using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataProperty;
namespace ServerModels
{
    /// <summary>
    /// Vip相关
    /// </summary>
    public class VIP
    {
        public VIP(Data data)
        {
            this.data = data;
            accumulateCount = data.GetInt("AccumulateCount");
            privInstruct = data.GetInt("PrivInstruct");
            coinBuyFreq = data.GetInt("CoinBuyFreq");
            physicalBuyFreq = data.GetInt("PhysicalBuyFreq");
            outstandingBuyFreq = data.GetInt("OutstandingBuyFreq");
            jJCBuyFreq = data.GetInt("JJCBuyFreq");
            unrealBuyFreq = data.GetInt("UnrealBuyFreq");
            prayBuyFreq = data.GetInt("PrayBuyFreq");
            hunterBuyFreq = data.GetInt("HunterBuyFreq");
            wipeoutObtainFreq = data.GetInt("WipeoutObtainFreq");
            virtueValueBuyFreq = data.GetInt("VirtueValueBuyFreq");
            wisdomValueBuyFreq = data.GetInt("WisdomValueBuyFreq");
            inventoryMaxCount = data.GetInt("InventoryMaxCount");
            coinDungeonBuyFreq = data.GetInt("CoinDungeonBuyFreq");
            expDungeonBuyFreq = data.GetInt("ExpDungeonBuyFreq");
            treasureDungeonBuyFreq = data.GetInt("TreasureDungeonBuyFreq");
            teamNormalDungeonBuyFreq_1 = data.GetInt("TeamNormalDungeonBuyFreq_1");
            teamNormalDungeonBuyFreq_2 = data.GetInt("TeamNormalDungeonBuyFreq_2");
            teamNormalDungeonBuyFreq_3 = data.GetInt("TeamNormalDungeonBuyFreq_3");
            teamGuardDungeonBuyFreq = data.GetInt("TeamGuardDungeonBuyFreq");
            teamTreasureDungeonBuyFreq = data.GetInt("TeamTreasureDungeonBuyFreq");
            campShopRefreshMaxCount = data.GetInt("CampShopRefreshMaxCount");
            arenaShopRefreshMaxCount = data.GetInt("ArenaShopRefreshMaxCount");
            wonderlandShopRefreshMaxCount = data.GetInt("WonderlandShopRefreshMaxCount");
            badgeId = data.GetInt("BadgeID");
            firReward = data.GetString("FirReward");
            offlineRewardDiamond = data.GetInt("OfflineRewardDiamond");
            familyBossBuyMaxCount = data.GetInt("FamilyDungeonBuyFreq");
        }

        //public void Init(int AccumulateCount)
        //{
        //    this.accumulateCount = AccumulateCount;
        //    var collection = DataListManager.inst.GetDataList("VIP");
        //    foreach (var item in collection)
        //    {
        //        int count = item.Value.GetInt("AccumulateCount");
        //        if (accumulateCount >= count)
        //        {
        //            data = item.Value;
        //        }
        //        else
        //        {
        //            break;
        //        }
        //    }
        //}

        //public void ChangeGrade(int grade)
        //{
        //    //QueryChangeVip query = new QueryChangeVip(client.account.Uid,grade);
        //    //client.Server.db.Call(query, ret =>
        //    //{
        //    //    if ((int)ret == 1)
        //    //    {
        //    //        this.grade = grade;
        //    //    }
        //    //});
        //}

        #region IVip 成员

        Data data;
        public Data Data
        {
            get { return data; }
        }
        /// <summary>
        /// VIP 等级
        /// </summary>
        public int Level
        {
            get { return data.ID; }
        }

        private int offlineRewardDiamond = 0;

        public int OfflineRewardDiamond
        {
            get { return offlineRewardDiamond; }
        }


        private int accumulateCount = 0;
        /// <summary>
        /// 累计值
        /// </summary>
        public int AccumulateCount
        {
            get { return accumulateCount; }
        }
        
        private int privInstruct = 0;
        /// <summary>
        /// VIP特权说明
        /// </summary>
        public int PrivInstruct
        {
            get { return privInstruct; }
        }

        private int coinBuyFreq = 0;
        /// <summary>
        /// 金币购买次数
        /// </summary>
        public int CoinBuyFreq
        {
            get
            {
                return coinBuyFreq;
            }
        }

        private int physicalBuyFreq = 0;
        /// <summary>
        /// 精力购买次数
        /// </summary>
        public int PhysicalBuyFreq
        {
            get
            {
                return physicalBuyFreq;
            }
        }

        private int outstandingBuyFreq = 0;
        /// <summary>
        /// 精英副本购买次数
        /// </summary>
        public int OutstandingBuyFreq
        {
            get { return outstandingBuyFreq; }
        }

        private int jJCBuyFreq = 0;
        /// <summary>
        /// 竞技场购买次数
        /// </summary>
        public int JJCBuyFreq
        {
            get { return jJCBuyFreq; }
        }

        private int unrealBuyFreq = 0;
        /// <summary>
        /// 幻境购买次数
        /// </summary>
        public int UnrealBuyFreq
        {
            get { return unrealBuyFreq; }
        }

        private int prayBuyFreq = 0;
        /// <summary>
        /// 祈祷购买次数
        /// </summary>
        public int PrayBuyFreq
        {
            get { return prayBuyFreq; }
        }

        private int hunterBuyFreq = 0;
        /// <summary>
        /// 酒馆交易购买次数
        /// </summary>
        public int HunterBuyFreq
        {
            get
            {
                return hunterBuyFreq;
            }
        }

        private int wipeoutObtainFreq = 0;
        /// <summary>
        /// 活跃度扫荡券数量
        /// </summary>
        public int WipeoutObtainFreq
        {
            get
            {
                return wipeoutObtainFreq;
            }
        }

        private int virtueValueBuyFreq = 0;
        /// <summary>
        /// 美德值购买次数
        /// </summary>
        public int VirtueValueBuyFreq
        {
            get { return virtueValueBuyFreq; }
        }

        private int wisdomValueBuyFreq = 0;
        /// <summary>
        /// 智慧点购买次数
        /// </summary>
        public int WisdomValueBuyFreq
        {
            get
            {
                return wisdomValueBuyFreq;
            }
        }

        private int inventoryMaxCount = 0;
        /// <summary>
        /// 背包格子上限
        /// </summary>
        public int InventoryMaxCount
        {
            get { return inventoryMaxCount; }
        }

        private int coinDungeonBuyFreq = 0;
        /// <summary>
        /// 金币副本购买次数
        /// </summary>
        public int CoinDungeonBuyFreq
        {
            get { return coinDungeonBuyFreq; }
        }

        private int expDungeonBuyFreq = 0;
        /// <summary>
        /// 经验副本购买次数
        /// </summary>
        public int ExpDungeonBuyFreq
        {
            get { return expDungeonBuyFreq; }
        }

        private int treasureDungeonBuyFreq = 0;
        /// <summary>
        /// 宝藏副本购买次数
        /// </summary>
        public int TreasureDungeonBuyFreq
        {
            get { return treasureDungeonBuyFreq; }
        }


        private int teamNormalDungeonBuyFreq_1 = 0;
        /// <summary>
        /// 普通组队副本购买次数_1
        /// </summary>
        public int TeamNormalDungeonBuyFreq_1
        {
            get { return teamNormalDungeonBuyFreq_1; }
            set { teamNormalDungeonBuyFreq_1 = value; }
        }


        private int teamNormalDungeonBuyFreq_2 = 0;
        /// <summary>
        /// 普通组队副本购买次数_2
        /// </summary>
        public int TeamNormalDungeonBuyFreq_2
        {
            get { return teamNormalDungeonBuyFreq_2; }
        }

        private int teamNormalDungeonBuyFreq_3 = 0;
        /// <summary>
        /// 普通组队副本购买次数_3
        /// </summary>
        public int TeamNormalDungeonBuyFreq_3
        {
            get { return teamNormalDungeonBuyFreq_3; }
        }

        private int teamGuardDungeonBuyFreq = 0;
        /// <summary>
        /// 保卫组队副本购买次数
        /// </summary>
        public int TeamGuardDungeonBuyFreq
        {
            get { return teamGuardDungeonBuyFreq; }
        }

        private int teamTreasureDungeonBuyFreq = 0;
        /// <summary>
        /// 宝藏组队副本购买次数
        /// </summary>
        public int TeamTreasureDungeonBuyFreq
        {
            get { return teamTreasureDungeonBuyFreq; }
            set { teamTreasureDungeonBuyFreq = value; }
        }

        private int campShopRefreshMaxCount = 0;
        /// <summary>
        /// 阵营商店刷新次数上限
        /// </summary>
        public int CampShopRefreshMaxCount
        {
            get { return campShopRefreshMaxCount; }
        }

        private int arenaShopRefreshMaxCount = 0;
        /// <summary>
        /// 竞技场商店刷新次数上限
        /// </summary>
        public int ArenaShopRefreshMaxCount
        {
            get { return arenaShopRefreshMaxCount; }
        }

        private int wonderlandShopRefreshMaxCount = 0;
        /// <summary>
        /// 幻境商店刷新次数上限
        /// </summary>
        public int WonderlandShopRefreshMaxCount
        {
            get { return wonderlandShopRefreshMaxCount; }
        }

        private string firReward = string.Empty;
        /// <summary>
        /// 奖励
        /// </summary>
        public string FirReward
        {
            get { return firReward; }
        }

        private int badgeId = 0;

        public int BadgeId
        {
            get { return badgeId; }
        }

        private int familyBossBuyMaxCount = 0;
        /// <summary>
        /// 家族副本购买次数
        /// </summary>
        public int FamilyBossBuyMaxCount
        {
            get { return familyBossBuyMaxCount; }
            set { familyBossBuyMaxCount = value; }
        }
        #endregion
    }
}
