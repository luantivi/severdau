using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum SpaceTimeEventType
    {
        /// <summary>
        /// 默认（无事件）
        /// </summary>
        None = 0,
        /// <summary>
        /// 副本
        /// </summary>
        Dungeon = 1,
        /// <summary>
        /// 商店
        /// </summary>
        Shop = 2,
        /// <summary>
        /// 时空屋
        /// </summary>
        House = 3,
        /// <summary>
        /// 凶兽结算
        /// </summary>
        BeastSettlement = 4,
    }
}
