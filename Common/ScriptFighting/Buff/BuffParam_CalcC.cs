namespace ScriptFighting
{
    public partial class BuffParamCalculator
    {
        private static float CalcC_1_02_1(int skillLevel, float c)
        {
            return c * (1 + skillLevel);
        }
    }
}
