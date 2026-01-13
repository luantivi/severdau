using System.Collections.Generic;

namespace ScriptFighting
{
    public partial class SkillEffectParamCalculator
    {
        public static int CalcAfterProbability(string skillName, int skillLevel, KeyValuePair<float, float> probability)
        {
            switch (skillName)
            {
                default:
                    return (int)(probability.Key * skillLevel + probability.Value);
            }
        }

        public static int CalcTargetMaxCount(string skillName, int skillLevel, int maxCount)
        {
            switch (skillName)
            {
                default:
                    return maxCount;
            }
        }
    }
}
