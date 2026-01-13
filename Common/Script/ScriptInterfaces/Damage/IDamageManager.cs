using CommonUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScriptInterfaces
{
    public interface IDamageManager : IBaseScript
    {
        float GetHuntingGrowth(List<int> researchList);

        //int GetTestDamage();
        //int GetAddAttackBuff(int level, Natures casterNature, Natures targetNature);
        //int GetAddMainHeroDamage(int level, Natures casterNature, Natures targetNature);
        //int GetTeammateAddHpDamage(int level, Natures casterNature, Natures targetNature);
        //int GetCampAddHpDamage(int level, Natures casterNature, Natures targetNature);
        //int GetAreaFrozenBreakDamage(int level, Natures casterNature, Natures targetNature);
        //int GetAttackAllEnemysDamage(int level, Natures casterNature, Natures targetNature);
        //int GetArcherAttackDamage(Natures casterNature, Natures targetNature);

        //int GetAssassinAttackDamage(Natures casterNature, Natures targetNature);

        //int GetBaseDamage(Natures casterNature, Natures targetNature);

        //int GetBombSeedDamage(int level, Natures casterNature, Natures targetNature);

        //int GetCallHeroDamage(int level, Natures casterNature, Natures targetNature);

        //int GetCDDamage(int level, Natures casterNature, Natures targetNature);

        //int GetCureDamage(int level, Natures casterNature, Natures targetNature);

        //int GetEnemyMainHeroDamage(int level, Natures casterNature, Natures targetNature);

        //int GetFireDamage(int level, Natures casterNature, Natures targetNature);

        //int GetFrozenBombDamage(int level, Natures casterNature, Natures targetNature);

        //int GetLeaveDamage(int level, Natures casterNature, Natures targetNature);

        //int GetPosionDamage(int level, Natures casterNature, Natures targetNature);

        //int GetThunderDamage(int level, Natures casterNature, Natures targetNature);

        //int GetPriestAttackDamage(Natures casterNature, Natures targetNature);

        //int GetTankAttackDamage(Natures casterNature, Natures targetNature);

        //int GetWarriorAttackDamage(Natures casterNature, Natures targetNature);
        //int GetLizardPosionDamage(int level, Natures casterNature, Natures targetNature);
        //int GetChargeDamage(int level, Natures casterNature, Natures targetNature, float distance);
        //int GetShieldDamage(int level, int value);

        //int GetAOEAddHpDamage(int level, Natures casterNature, Natures targetNature);
        //int GetLowestAddHpDamage(int level, Natures casterNature, Natures targetNature);

        //int GetRandomOneDamage(int level, Natures casterNature, Natures targetNature);

        //int GetDizzyDamage(int level, Natures casterNature, Natures targetNature);

        //int GetDeadAOEDamage(int level, Natures casterNature, Natures targetNature);

        //Dictionary<int, int>GetNextSummonNature(Dictionary<int, int> natures, int deadCount);
        //int GetKillAddAttack(int level);

        //int GetAOEAllDamage(Natures casterNature, int casterLevel);

        //int GetBornAOEDamage(int level, Natures casterNature, Natures targetNature);

        //// 组队BOSS脚本
        //int GetFireBallDamage(int level, Natures casterNature, Natures targetNature);
        //int GetFireBallPeriodDamage(int level, Natures casterNature, Natures targetNature);
        //int GetBreathDamage(int level, Natures casterNature, Natures targetNature);
        //int GetIcicleDamage(int level, Natures casterNature, Natures targetNature);
        //int GetArmourBreakDamage(int level, Natures casterNature, Natures targetNature);
        //int GetBloodGodDamage(int level, Natures casterNature, Natures targetNature);
        //int GetMagicBombDamage(int level, Natures casterNature, Natures targetNature);
        //int GetReduceHpDamage(int level, Natures casterNature, Natures targetNature);
        //int GetStampTriggerRemoteDamage(int level, Natures casterNature, Natures targetNature);
    }
}
