using CommonUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScriptFighting
{
    public interface IFightingObject
    {
        int GetInstanceId();

        Natures GetNature();

        void AddBuff(IFightingObject caster, int buffId, int skillLevel);
        
        void EnhanceSkillEffect(int enhancePolicy, int enhanceSkillLevel);

        void AddTriggerCreatedBySkill(int triggerId, int skillLevel, IFightingObject caster);

        void HeroOwnerAddBuff(IFightingObject caster, int buffId, int skillLevel);

        void HeroOwnerAddTrigger(IFightingObject caster, int triggerId, int skillLevel);

        void AddtionalDamageInBuffState(IFightingObject caster, List<BuffType> buffType, long damage);

        void CleanAllBuff();

        void CleanAllDebuff();

        void FullUpHp();

        void ReplaceSkill(int newSkillId, int oldSkillId);

        void AddtionalDamageInmark(IFightingObject caster, int skillLevel, int markId, long damage);

        void AddtionalHalo(IFightingObject caster, int holaId, int skillLevel);

    }
}
