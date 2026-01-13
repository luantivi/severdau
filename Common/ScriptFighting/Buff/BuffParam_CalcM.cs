namespace ScriptFighting
{
    public partial class BuffParamCalculator
    {
        // 暴击战 流血爪击 流血
        private static int CalcM_1_03_1(int skillLevel, int m)
        {
            return skillLevel * 2 * m;
        }
    }
}
