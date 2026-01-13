using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    // 种怪的事件
    public enum MonsterGenType
    {
        /// <summary>
        /// 通用刷怪 地图创建后经过GenParam秒后刷怪
        /// </summary>
        Common = 1,

        /// <summary>
        /// 手动刷怪 通过触发器或其他逻辑进行刷怪，不需要通过Regen来主动创建
        /// </summary>
        Mannual = 2,

        /// <summary>
        /// 直到其他某些Regen区域的怪小于某个数量 101:2|103:1
        /// </summary>
        UntilMonsterLess = 3,

        /// <summary>
        /// 更具成神hero数量
        /// </summary>
        GodHeroCount = 4,
    }

    public enum MonsterGenPosType
    {
        // 最通用的种怪点, 在出生点画Range的圆圈 随机出生点
        CircleRandom = 1,
        
        // 按配置好的一系列坐标点，摆好队形出生 PosParam 1:1|2.3:2.5
        Queue = 2,

        Target = 3,//在目标附近生成
        
    }

    public enum MonsterRegenType
    {
        None = 0,      // 不会重刷
        GenToMin = 1,  // 当该区域存活的怪<RegenParam时，重新补全到RegenParam
        GenToMax = 2,  // 当该区域存活的怪<RegenParam时，重新补全到GenCount
    }
}
