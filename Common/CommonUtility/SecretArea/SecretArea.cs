using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    public enum SecretAreaState
    {
        /// <summary>
        /// 没有通关
        /// </summary>
        NotPassed = 0,
        /// <summary>
        /// 超时通关
        /// </summary>
        TimeOut = 1,
        /// <summary>
        /// 已经通关
        /// </summary>
        Passed = 2,
    }
}
