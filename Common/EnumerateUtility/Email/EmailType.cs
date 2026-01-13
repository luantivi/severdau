using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum EmailType
    {
        /// <summary>
        /// 系统发送
        /// </summary>
        System = 1,
        /// <summary>
        /// 每日任务
        /// </summary>
        Daily = 3,
        /// <summary>
        /// 个人
        /// </summary>
        Person = 4,
        /// <summary>
        /// 自定义
        /// </summary>
        Custom = 5,
        /// <summary>
        /// 自定义参数
        /// </summary>
        Param = 6,
    }

    public enum EmailDbTable
    {
        System = 0,
        Item = 1,
    }


}
