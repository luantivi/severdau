using CommonUtility;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class SkillEffect
    {
        private float fixT = 0f;
        public SkillEffectEnhancePolicy EnhancePolicy
        { get; private set; }
        public SkillEffectModel BasicModel
        { get; private set; }
        public SkillEffectModel EnhanceModel
        { get; private set; }
        public int BasicLevel
        { get; private set; }
        public int EnhanceLevel
        { get; private set; }
        public bool Enable
        { get; private set; }

        public float FixT => fixT;

        public SkillEffect (SkillEffectModel basic, int basicLevel)
        {
            BasicModel = basic;
            BasicLevel = basicLevel;
            EnhanceModel = null;
            EnhanceLevel = 0;
            fixT = basic.T;
        }

        public void SetEnhancePolicy(SkillEffectEnhancePolicy policy)
        {
            EnhancePolicy = policy;
        }
        public void SetEnhanceModel(SkillEffectModel enhance)
        {
            EnhanceModel = enhance;
        }
        public void SetEnhanceLevel(int level)
        {
            EnhanceLevel = level;
        }
        public void EnbaleEnhance(bool enable)
        {
            Enable = enable;
        }

        public void SetBasicLevel(int level)
        {
            BasicLevel = level;
        }

        public SkillEffectModel GetModel()
        {
            if (Enable && EnhanceModel != null && EnhancePolicy != null && !EnhancePolicy.OnlyAfterEvent)
            {
                return EnhanceModel;
            } 
            return BasicModel;
        }

        public bool DoBasicAfterEvent()
        {
            if (Enable && EnhancePolicy != null && EnhancePolicy.ReplaceAfterEvent)
            {
                return false;
            }
            return true;
        }


        public void AddFixT(float addV)
        {
            fixT += addV;
        }
    }
}
