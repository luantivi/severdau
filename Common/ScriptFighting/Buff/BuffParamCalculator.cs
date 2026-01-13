using System.Collections.Generic;

namespace ScriptFighting
{
    public partial class BuffParamCalculator
    {
        //计算伤害	m
        public static int CalcM(string buffName, float skillLevel, KeyValuePair<float, float> m)
        {
            switch (buffName)
            {
                default:
                    return (int)(m.Key * skillLevel + m.Value);
            }
        }

        //计算半径	r
        public static float CalcR(string buffName, float skillLevel, float r)
        {
            switch (buffName)
            {
                default: return r;
            }
        }

        //时间	s
        public static float CalcS(string buffName, float skillLevel, KeyValuePair<float,float> s)
        {
            switch (buffName)
            {
                // 临时示例代码，待删除
                default: return s.Key * skillLevel + s.Value;
            }
        }

        //计算概率	x, 10000代表概率必然事件
        public static int CalcX(string buffName, float skillLevel, KeyValuePair<float, float> x)
        {
            switch (buffName)
            {
                // 临时示例代码，待删除
                default: return (int)(x.Key * skillLevel + x.Value);
            }
        }

        //计算直线距离	   d
        public static float CalcD(string buffName, float skillLevel, float d)
        {
            switch (buffName)
            {
                default: return d;
            }
        }

        //计算回复量	n
        public static int CalcN(string buffName, float skillLevel, KeyValuePair<float, float> n)
        {
            switch (buffName)
            {
                default: return (int)(n.Key * skillLevel + n.Value);
            }
        }

        //计算其他用数字的地方	通用数值c
        public static float CalcC(string buffName, float skillLevel, KeyValuePair<float, float> c)
        { 
            switch (buffName)
            {
                default: return c.Key * skillLevel + c.Value;
            }
        }


        // 用于某些buff特殊玩法计算的接口
        public static long SpecCalc(string buffName, float skillLevel, long param)
        {
            switch(buffName)
            {
                // 蛤蟆 气鼓鼓 受伤害值越高，输出伤害越高
                case "201_04_1":
                    return SpecCalc_201_04_1(skillLevel, param);
                // boss被控制次数越多越不容易再次被控制
                case "18":
                    return SpecCalc_18(skillLevel, param);
                default: return 0;
            }
        }
    }
}
