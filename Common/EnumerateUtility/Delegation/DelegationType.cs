using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum DelegationType
    {
        /// <summary>
        /// 未委派
        /// </summary>
        None = 0,
        /// <summary>
        /// 委派中
        /// </summary>
        OnDelegation = 1,
        /// <summary>
        /// 已完成
        /// </summary>
        Complete = 2,
    }

    public enum HeroDelegState
    {
        /// <summary>
        /// 空闲
        /// </summary>
        Idle = 0,
        /// <summary>
        /// 已上阵
        /// </summary>
        WaitDelegation = 1,
        /// <summary>
        /// 委派中
        /// </summary>
        OnDelegation = 2,
    }
}
