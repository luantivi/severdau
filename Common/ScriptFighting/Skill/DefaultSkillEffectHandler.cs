using CommonUtility;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ScriptFighting
{
    public class DefaultSkillEffectHandler
    {
        protected SkillDamage damage = new SkillDamage();

        private const float defenceK = 0.05f;
        private const float attackN = 0.01f;
        private const float damageMinRate = 0.99f;
        private const float damageMaxRate = 1.01f;
        private const float defalutMulCri = 0;

        public SkillDamage CalcDamages(IFightingObject caster, IFightingObject target, SkillEffect skillEffect, int skillUseCount, bool isNormalSkill,bool IsCritical, float skillGrowth, bool isMustHit)
        {
            damage.Reset();
            SkillEffectModel basic = skillEffect.BasicModel;
            SkillEffectModel enhance = skillEffect.EnhanceModel;
            int basicLevel = skillEffect.BasicLevel;
            int enhanceLevel = skillEffect.EnhanceLevel;
            //(basic.k * skillLevel + basic.b + natureCalc * basic.t)(1 + (enhance.k * enhanceLevel + enhance.b2) * 0.01)
            if (skillEffect.FixT > 0)
            {
                CalcNatureDamage(caster.GetNature(), target.GetNature(), isNormalSkill, IsCritical, isMustHit);
            }
            // 成功闪避，返回
            if (damage.Dodge)
            {
                return damage;
            }

            // 注意！ 使用enhance前，需要判断enhance是否为null
            float enhanceFactor = 0;
            if (enhance != null)
            {
                enhanceFactor = enhance.K * enhanceLevel + enhance.B;
            }
            float realDamage = ((skillUseCount * basic.C + basic.K) * skillGrowth + basic.B + damage.Damage * skillEffect.FixT) * (1 + enhanceFactor * 0.01f);
            damage.Damage = (int)realDamage;
            return damage;
        }

        private void CalcNatureDamage(Natures caster, Natures target, bool isNormalSkill, bool IsCritical, bool isMustHit)
        {
            Int64 casterHit = caster.GetNatureValue(NatureType.PRO_HIT);
            Int64 targetFlee = target.GetNatureValue(NatureType.PRO_FLEE);

            //不是必中，则需要做闪避判定
            if (!isMustHit)
            {
                // 闪避检查
                if (targetFlee > 0 && casterHit < targetFlee)
                {
                    // 有可能闪避 
                    int hitRate = (int)(casterHit * 1.0000f / targetFlee * 10000);
                    //最高闪避30%
                    hitRate = Math.Max(1000, hitRate);
                    if (RAND.Range(0, 10000) >= hitRate)
                    {
                        // 闪避成功
                        damage.Dodge = true;
                        return;
                    }
                }

                //闪避概率
                Int64 fleeRate = target.GetNatureValue(NatureType.PRO_FLEE_FIN_RATIO);
                if (fleeRate > 7000)
                {
                    fleeRate = 7000;
                }

                if (fleeRate > 0 && RAND.Range(1, 10000) < fleeRate)
                {
                    damage.Dodge = true;
                    return;
                }
            }

            Int64 casterImp = caster.GetNatureValue(NatureType.PRO_IMP);
            Int64 targetArm = target.GetNatureValue(NatureType.PRO_ARM);

            Int64 targetDef = target.GetNatureValue(NatureType.PRO_DEF);

            // 计算穿刺伤害
            if (casterImp > targetArm)
            {
                float impRatio = (casterImp - targetArm) * 1.0000f / casterImp;

                targetDef = (int)(targetDef * (1 - impRatio));
            }

            Int64 casterAtk = caster.GetNatureValue(NatureType.PRO_ATK);

            // 计算伤害
            damage.Damage = (int)Math.Max(casterAtk - targetDef, casterAtk * 0.05f + NewRAND.Next(45, 55));

            //if (casterAtk < targetDef * (1 + defenceK))
            //{
            //    damage.Damage = (int)(casterAtk * attackN);
            //}
            //else
            //{
            //    damage.Damage = casterAtk - targetDef;
            //}
            if (IsCritical)
            {
                damage.Critical = true;
                Int64 casterMulCri = caster.GetNatureValue(NatureType.PRO_MUL_CRI);
                // 暴击倍率
                float mulCri = casterMulCri * 0.0001f + defalutMulCri;
                if (mulCri > 1)
                {
                    damage.Damage = (int)(damage.Damage * mulCri);
                }
            }
            else
            {
                Int64 casterCri = caster.GetNatureValue(NatureType.PRO_CRI);
                Int64 targetRes = target.GetNatureValue(NatureType.PRO_RES);
                // 计算暴击              
                //if (casterCri > targetRes)
                //{
                Int64 res = 1;
                if (targetRes > 0)
                {
                    res = targetRes;
                }
                int criRate = (int)(casterCri - res);
                if (criRate < 0)
                {
                    criRate = 0;
                }
                criRate = (int)(criRate * 1.0000f / casterCri * 10000f);
                int criRateNature = (int)caster.GetNatureValue(NatureType.PRO_CRI_RATE);
                if (criRateNature > 0)
                {
                    criRate = criRate + criRateNature;
                }
                //最高暴击66%
                criRate = Math.Min(6600, criRate);
                if (RAND.Range(0, 10000) <= criRate)
                {
                    damage.Critical = true;
                    Int64 casterMulCri = caster.GetNatureValue(NatureType.PRO_MUL_CRI);
                    // 暴击倍率
                    float mulCri = casterMulCri * 0.0001f + defalutMulCri;
                    if (mulCri > 1)
                    {
                        damage.Damage = (int)(damage.Damage * mulCri);
                    }
                }
                //}
            }


            int minDamage = Math.Max((int)(damage.Damage * damageMinRate), 1);
            int maxDamage = Math.Max((int)(damage.Damage * damageMaxRate), 1);

            damage.Damage = RAND.Range(minDamage, maxDamage);
        }

        public void After(IFightingObject caster, IFightingObject target, SkillEffect skillEffect, int basicLevelGrowth, int enhanceLevelGrowth)
        {
            // enhance after event可能直接替换basic after event
            if (skillEffect.DoBasicAfterEvent())
            {
                if (CheckAfterHappened(caster, target, skillEffect.BasicModel, skillEffect.BasicLevel))
                {
                    After(caster, target, skillEffect.BasicModel, skillEffect.BasicLevel, basicLevelGrowth);
                    return;
                }
            }
            if (CheckAfterHappened(caster, target, skillEffect.EnhanceModel, skillEffect.EnhanceLevel))
            {
                After(caster, target, skillEffect.EnhanceModel, skillEffect.EnhanceLevel, enhanceLevelGrowth);
                return;
            }
        }

        private void After(IFightingObject caster, IFightingObject target, SkillEffectModel skillEffectModel, int skillLevel, int skillLevelGrowth)
        {
            //所有加buff，增加伤害，治疗相关都需要将技能等级成长参数传入
            //trigger，技能增强，增加技能效果的地方都需原始技能等级
            switch (skillEffectModel.AfterEventType)
            {
                case SkillAfterEventType.None:
                    break;
                case SkillAfterEventType.TargetAddBuff:
                    AddBuff(caster, target, skillEffectModel, skillLevelGrowth);
                    break;
                case SkillAfterEventType.TargetAddTrigger:
                    target.AddTriggerCreatedBySkill(skillEffectModel.AfterEventParam, skillLevel, caster);
                    break;
                case SkillAfterEventType.CasterAddBuff:
                    AddBuff(caster, caster, skillEffectModel, skillLevelGrowth);
                    break;
                case SkillAfterEventType.CasterAddTrigger:
                    caster.AddTriggerCreatedBySkill(skillEffectModel.AfterEventParam, skillLevel, caster);
                    break;
                case SkillAfterEventType.EnhanceSkillEffect:
                    caster.EnhanceSkillEffect(skillEffectModel.AfterEventParam, skillLevel);
                    break;
                case SkillAfterEventType.HeroOwnerAddBuff:
                    caster.HeroOwnerAddBuff(caster, skillEffectModel.AfterEventParam, skillLevelGrowth);
                    break;
                case SkillAfterEventType.HeroOwnerAddTrigger:
                    caster.HeroOwnerAddTrigger(caster, skillEffectModel.AfterEventParam, skillLevel);
                    break;
                case SkillAfterEventType.TargetInBuffAddtionalDamage:
                    //int addtionalDmg = CalcAddtionalDamage(skillEffectModel, skillLevel);
                    target.AddtionalDamageInBuffState(caster, skillEffectModel.AfterEventParamList.ConvertAll(x=>(BuffType)x), skillEffectModel.AfterEventParam_2 * skillLevelGrowth);
                    break;
                case SkillAfterEventType.CasterCleanAllDebuff:
                    caster.CleanAllDebuff();
                    break;
                case SkillAfterEventType.FullUpHp:
                    caster.FullUpHp();
                    break;
                case SkillAfterEventType.ReplaceSkill:
                    caster.ReplaceSkill(skillEffectModel.AfterEventParam, skillEffectModel.AfterEventParam_2);
                    break;
                case SkillAfterEventType.TargetCleanAllBuff:
                    target.CleanAllBuff();
                    break;
                case SkillAfterEventType.TargetCleanAllDeBuff:
                    target.CleanAllDebuff();
                    break;
                case SkillAfterEventType.TargetInMarkAddtionalDamage:
                    target.AddtionalDamageInmark(caster, skillLevelGrowth, skillEffectModel.AfterEventParam, skillEffectModel.AfterEventParam_2);
                    break;
                case SkillAfterEventType.Hola:
                    target.AddtionalHalo(caster, skillEffectModel.AfterEventParam, skillLevelGrowth);
                    break;
                default:
                    break;
            }
        }

        private void AddBuff(IFightingObject caster, IFightingObject target, SkillEffectModel skillEffectModel, int skillLevelGrowth)
        {
            target.AddBuff(caster, skillEffectModel.AfterEventParam, skillLevelGrowth);
        }

        protected virtual bool CheckAfterHappened(IFightingObject caster, IFightingObject target, SkillEffectModel skillEffectModel, int skillLevel)
        {
            if (skillEffectModel == null)
            {
                return false;
            }
            int probability = SkillEffectParamCalculator.CalcAfterProbability(skillEffectModel.Name, skillLevel, skillEffectModel.AfterProbability);
            if (probability <= 0)
            {
                return false;
            }
            if (probability >= 10000)
            {
                return true;
            }
            int rand = RAND.Range(1, 10000);
            if (rand <= probability)
            {
                return true;
            }
            return false; 
        }
        
        private int CalcAddtionalDamage(SkillEffectModel skillEff, int skillLevel)
        {
            int damage = 0;
            switch(skillEff.Name)
            {
                case "1_04_1":
                    damage = skillLevel * 10;
                    break;
            }
            return damage;
        }
    }
}
