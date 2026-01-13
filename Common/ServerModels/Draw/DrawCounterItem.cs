using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DrawCounterItem
    {
        /// <summary>
        /// 类型
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 单次次数
        /// </summary>
        public int Single { get; set; }
        /// <summary>
        /// 连抽次数
        /// </summary>
        public int Continuous { get; set; }
        /// <summary>
        /// 祝福值
        /// </summary>
        public int Blessing { get; set; }
        /// <summary>
        /// 星图
        /// </summary>
        public int Constellation { get; set; }
        /// <summary>
        /// 特殊星星数
        /// </summary>
        public Dictionary<int, int> SpecialStar = new Dictionary<int, int>();
    }
}
