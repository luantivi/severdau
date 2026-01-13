using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class SkillEffectEnhancePolicy
    {
        public int Id
        { get; private set; }

        public int SkillId
        { get; private set; }

        public int BasicEffectId
        { get; private set; }

        public int EnhanceEffectId
        { get; private set; }

        public SkillEffectEnhanceCondition Condition
        { get; private set; }

        public int EnhanceParam
        { get; private set; }

        // 替换BasicEffect的AfterEvent
        public bool ReplaceAfterEvent
        { get; private set; }

        // 只执行AfterEvent逻辑，搜怪范围按照BasicEffect处理
        public bool OnlyAfterEvent
        { get; private set; }

        public SkillEffectEnhancePolicy(Data data)
        {
            Id = data.ID;
            SkillId = data.GetInt("SkillId");
            BasicEffectId = data.GetInt("BasicEffectId");
            EnhanceEffectId = data.GetInt("EnhanceEffectId");
            Condition = (SkillEffectEnhanceCondition)(data.GetInt("Condition"));
            EnhanceParam = data.GetInt("EnhanceParam");
            ReplaceAfterEvent = data.GetBoolean("ReplaceAfterEvent");
            OnlyAfterEvent = data.GetBoolean("OnlyAfterEvent");
        }
    }
}
