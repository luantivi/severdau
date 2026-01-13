using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum EventType
    {
        //1：金币、2：道具、3：专属怪、5：Boss、6：单人副本、7：没放生任何事件、8：组队副本
        /// <summary>
        /// 金币
        /// </summary>
        Gold =1,
        /// <summary>
        /// 道具
        /// </summary>
        Goods =2,
        /// <summary>
        /// 专属怪
        /// </summary>
        Monster =3,
        /// <summary>
        /// Boss
        /// </summary>
        Boss =5,
        /// <summary>
        /// 单人副本
        /// </summary>
        Dungeon =6,
        /// <summary>
        /// 没放生任何事件
        /// </summary>
        Nothing =7,
        /// <summary>
        /// 组队副本
        /// </summary>
        TeamDungeon = 8,
    }
}
