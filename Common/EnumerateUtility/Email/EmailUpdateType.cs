using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum EmailUpdateType
    {
        None = 0,
        /// <summary>
        /// 读
        /// </summary>
        Read = 1,
        /// <summary>
        /// 附件
        /// </summary>
        Get = 2,
        /// <summary>
        /// 删除
        /// </summary>
        Delete = 3,
        /// <summary>
        /// 执行
        /// </summary>
        Run = 4,
    }

    public enum EmailReadType
    {
        /// <summary>
        /// 未读
        /// </summary>
        NotRead = 0,
        /// <summary>
        /// 读
        /// </summary>
        Read = 1,
        /// <summary>
        /// 执行
        /// </summary>
        Run = 2,
    }

    public enum LocalizationType
    {
        /// <summary>
        /// 未设置
        /// </summary>
        NONE = 0,
        /// <summary>
        /// 简体中文
        /// </summary>
        CN = 1,
        /// <summary>
        /// 繁体中文
        /// </summary>
        HK = 2,
        /// <summary>
        /// 英文
        /// </summary>
        EN = 3,
        /// <summary>
        /// 泰语
        /// </summary>
        TH = 4
    }
}
