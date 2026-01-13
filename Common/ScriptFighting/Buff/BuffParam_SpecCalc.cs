namespace ScriptFighting
{
    public partial class BuffParamCalculator
    {
        // 蛤蟆 气鼓鼓 受伤害值越高，输出伤害越高
        private static long SpecCalc_201_04_1(float skillLevel, long param)
        {
            if (param !=0)
            {
                if (0 < param && param <= 4000)
                {
                    return param * 10;
                }
                else if (4000 < param && param <= 50000)
                {
                    return param * 15;
                }
                else
                {
                    return param * 25;
                }
            }
            return 0;
        }

        // BOSS受到控制效果的抵抗计算
        private static long SpecCalc_18(float skillLevel, long param)
        {
            if(param !=0)
            {
                if (param == 1)
                {
                    return param = 2000;
                }
                else if(param == 2)
                {
                    return param = 5000;
                }
                else
                {
                    return param = 10000;
                }
            }
            return 0;
        }
    }
}