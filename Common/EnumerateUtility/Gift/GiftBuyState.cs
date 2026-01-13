using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum GiftBuyState
    {
        /// <summary>
        /// 未购买
        /// </summary>
        NotBuy = 0,
        /// <summary>
        /// 已购买
        /// </summary>
        Bought = 1,
        /// <summary>
        /// 已领取
        /// </summary>
        Received = 3,
    }

    public enum RewardGetState
    {
        None = 0,
        GetOnce = 1,
        GetTwice = 2,
    }
}
