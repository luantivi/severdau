using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    public class ChestParam
    {
        /// <summary>
        /// 玩家金币
        /// </summary>
        public int Gold { get; set; }
        /// <summary>
        /// 玩家钻石
        /// </summary>
        public int Diamond { get; set; }
        /// <summary>
        /// 累计充值
        /// </summary>
        public int AccumulatedRecharge { get; set; }
        /// <summary>
        /// 离线天数
        /// </summary>
        public int OfflineDays { get; set; }
        /// <summary>
        /// 7天开始宝箱数
        /// </summary>
        public int SevenDayOpenChestCount { get; set; }
        /// <summary>
        /// 多金宝箱出现天数
        /// </summary>
        public int GoldChestDay { get; set; }
        /// <summary>
        /// 多钻石宝箱出现天数
        /// </summary>
        public int DiamondChestDay { get; set; }

        /// <summary>
        /// 付费宝箱1出现次数
        /// </summary>
        public int ExpendChest1Count { get; set; }
        /// <summary>
        /// 付费宝箱2出现次数
        /// </summary>
        public int ExpendChest2Count { get; set; }
        /// <summary>
        /// 付费宝箱3出现次数
        /// </summary>
        public int ExpendChest3Count { get; set; }
        /// <summary>
        /// 勾引宝箱1出现次数
        /// </summary>
        public int AttractChest1Count { get; set; }
        /// <summary>
        /// 勾引宝箱2出现次数
        /// </summary>
        public int AttractChest2Count { get; set; }
        /// <summary>
        /// 勾引宝箱3出现次数
        /// </summary>
        public int AttractChest3Count { get; set; }
        /// <summary>
        /// 回归宝箱1出现次数
        /// </summary>
        public int ReturnChest1Count { get; set; }
        /// <summary>
        /// 回归宝箱2出现次数
        /// </summary>
        public int ReturnChest2Count { get; set; }
        /// <summary>
        /// 流失宝箱出现次数
        /// </summary>
        public int LeaveChestCount { get; set; }

    }
}
