using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum ItemIdType
    {
        /// <summary>
        /// 技能
        /// </summary>
        Skill = 1,
        /// <summary>
        /// 誓灵
        /// </summary>
        Hero = 2,
        /// <summary>
        /// 货币
        /// </summary>
        Currencies = 3,
        /// <summary>
        /// 物品
        /// </summary>
        Item = 4,
        /// <summary>
        /// 物品RouteId
        /// </summary>
        ItemRoute = 5,
        /// <summary>
        /// 皮肤
        /// </summary>
        Skin = 6,
        /// <summary>
        /// 没找到
        /// </summary>
        NotFind = 999,
    }
}
