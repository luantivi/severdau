using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum ShopChestType
    {
        /// <summary>
        /// 普通宝箱
        /// </summary>
        Normal = 1,
        /// <summary>
        /// 多金
        /// </summary>
        Gold = 2,
        /// <summary>
        /// 多钻石
        /// </summary>
        Diamond = 3,

        /// <summary>
        /// 付费宝箱
        /// </summary>
        Expend1 = 4,
        /// <summary>
        /// 付费宝箱
        /// </summary>
        Expend2 = 5,
        /// <summary>
        /// 付费宝箱
        /// </summary>
        Expend3 = 6,

        /// <summary>
        /// 勾引宝箱
        /// </summary>
        Attract1 = 7,
        /// <summary>
        /// 勾引宝箱
        /// </summary>
        Attract2 = 8,
        /// <summary>
        /// 勾引宝箱
        /// </summary>
        Attract3 = 9,

        /// <summary>
        /// 回归宝箱
        /// </summary>
        Return1 = 10,
        /// <summary>
        /// 回归宝箱
        /// </summary>
        Return2 = 11,

        /// <summary>
        /// 流失宝箱
        /// </summary>
        Leave = 12,
    }
}
