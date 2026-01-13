using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum ActivateType
    {
        /// <summary>
        /// 无条件
        /// </summary>
        None = 0,
        /// <summary>
        /// Vip等级开启
        /// </summary>
        VIP = 1,
        /// <summary>
        /// 阵营领袖专属
        /// </summary>
        CampLeader = 2,
        /// <summary>
        /// 消耗金币开启
        /// </summary>
        Gold = 3,
        /// <summary>
        /// 消耗钻石开启
        /// </summary>
        Dianmond = 4,
        /// <summary>
        /// 幻境币
        /// </summary>
        WonderlandCoin = 36,
        /// <summary>
        /// 阵营币
        /// </summary>
        CampCoin = 38,
        /// <summary>
        /// 活动
        /// </summary>
        Activity = 100,
        /// <summary>
        /// 坐骑碎片1
        /// </summary>
        MountCurrency1 = 54002,
        /// <summary>
        /// 圣诞坐骑碎片
        /// </summary>
        MountCurrency2 = 55011,
        /// <summary>
        /// 春节坐骑碎片
        /// </summary>
        MountCurrency3 = 55014,
        /// <summary>
        /// 情侣坐骑碎片
        /// </summary>
        MountCurrency4 = 55018,
    }
}
