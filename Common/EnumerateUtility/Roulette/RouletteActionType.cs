using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum RouletteActionType
    {
        None = 0,
        /// <summary>
        /// 直接给奖励
        /// </summary>
        Reward = 1,
        /// <summary>
        /// 额外步数
        /// </summary>
        ExtraStep = 2,
    }
}
