using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum ConsumablesType
    {
        //当Type=3，1-宝箱；2-非宝箱 6-宝图，7单人副本，8组队副本；
        
        /// <summary>
        /// 宝箱
        /// </summary>
        Box = 1,
        /// <summary>
        /// 非宝箱
        /// </summary>
        NotBox = 2,
        /// <summary>
        /// 宝图
        /// </summary>
        Treasure = 6,
        /// <summary>
        /// 单人副本
        /// </summary>
        Dungeon = 7,
        /// <summary>
        /// 组队副本
        /// </summary>
        TeamDungeon = 8,
        /// <summary>
        /// 称号
        /// </summary>
        Title = 9,
    }
}
