using CommonUtility;
using System.Collections.Generic;

namespace ScriptFighting
{
    public partial class TriggerCreatedBySkillCalculator
    {
        public static int CalcProbability(string triggerName, int skillLevel, KeyValuePair<float, float> probability)
        {
            switch (triggerName)
            {
                default:
                    return (int)(probability.Key * skillLevel + probability.Value);
            }
        }

        public static int CalcParam(string triggerName, TriggerHandlerType type, int skillLevel, int param)
        {
            switch (triggerName)
            {
                case "1":
                    return (int)(param * (1 + skillLevel * 0.05) + 1);
                case "31_01_1":
                    return (int)(skillLevel * 0.05 + param);
                default:
                    return param;
            }
        }

        public static int CalcParam(string triggerName, TriggerCondition condition, int skillLevel, int param)
        {
            switch (triggerName)
            {
                case "1":
                    return (int)(param * (1 + skillLevel * 0.05) + 1);
                case "33_08_1":
                    return (int)((param * (1 + skillLevel * 0.05) + 1));
                default:
                    return param;
            }
        }
    }
}
