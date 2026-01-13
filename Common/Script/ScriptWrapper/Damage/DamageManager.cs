using CommonUtility;
using ScriptInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ScriptFunctions.Damage
{
    public class DamageManager : IDamageManager
    {
        public List<float> NgrowParam = new List<float>() { 1, 1.025f, 1.075f, 1.15f, 1.25f, 1.375f, 1.525f, 1.7f, 1.9f, 2.125f, 2.375f, 2.65f, 2.95f, 3.275f, 3.625f };//N卡等级系数
        public List<float> RgrowParam = new List<float>() { 1, 1.06f, 1.154f, 1.284f, 1.446f, 1.642f, 1.872f, 2.137f, 2.435f, 2.77f, 3.137f, 3.537f };//R卡等级系数
        public List<float> SRgrowParam = new List<float>() { 1, 1.125f, 1.291f, 1.499f, 1.747f, 2.037f, 2.368f, 2.739f, 3.152f };//R卡等级系数
        public List<float> SSRgrowParam = new List<float>() { 1, 1.22f, 1.52f, 1.9f, 2.36f, 2.9f };//R卡等级系数

        public float GetHuntingGrowth(List<int> researchList)//猎杀魂兽，更具探索度来计算副本难度系数
        {
            int research = researchList.Max();

            List<float> growths = new List<float>() { 0.03f, 0.03f, 0.04f, 0.08f, 0.09f, 0.09f, 0.1f, 0.1f, 0.21f, 0.21f, 0.22f, 0.23f, 0.23f, 0.3f, 0.31f, 0.32f, 0.33f, 0.34f, 0.56f, 0.57f, 0.58f, 0.6f, 0.61f, 0.75f, 0.76f, 0.77f, 0.79f, 0.79f, 0.79f, 0.79f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f };

            if (research == 0)
            {
                research = 1;
            }

            float growth = 1f;

            if (research <= 40)
            {
                growth = growths[research - 1];
            }
            else if (research <= 500)
            {
                growth = ((research - 40) * 4608 + 102859f) / 114288f;
            }
            else if (research <= 2222)
            {
                growth = ((research - 500) * 9515 + 2137324f) / 114288f;
            }
            else if (research <= 4200)
            {
                growth = ((research - 2222) * 14674 + 16667982f) / 114288f;
            }
            else
            {
                growth = ((research - 4200) * 9210 + 42445361f) / 114288f;
            }


            return growth;
        }


        //public int GetTestDamage()
        //{
        //    int damage = -400;

        //    return damage;
        //}
        //public int GetAttackAllEnemysDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    float damage = 433 * NgrowParam[level - 1];

        //    return (int)damage;
        //}
        //public int GetAddMainHeroDamage(int level, Natures casterNature, Natures targetNature)//主角回复（现在貌似走xml配置了）（已改）
        //{
        //    float damage = -140 * NgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetTeammateAddHpDamage(int level, Natures casterNature, Natures targetNature)//巴顿技能（已改）
        //{
        //    float damage = -641 * SRgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public Int64 GetCampAddHpDamage(int level, Natures casterNature, Natures targetNature)//百分比加血
        //{
        //    Int64 damage = casterNature.GetNatureValue(NatureType.PRO_MAX_HP);
        //    damage = -(Int64)(damage * 0.5);
        //    return damage;
        //}

        //public int GetAreaFrozenBreakDamage(int level, Natures casterNature, Natures targetNature)//冰山破碎伤害
        //{
        //    return 4452;
        //}


        //public Int64 GetArcherAttackDamage(Natures casterNature, Natures targetNature)
        //{
        //    Int64 damage = 0;
        //    if (casterNature != null)
        //    {
        //        damage = casterNature.GetNatureValue(NatureType.PRO_ATK);
        //    }
        //    return damage;
        //}

        //public int GetAssassinAttackDamage(Natures casterNature, Natures targetNature)
        //{
        //    int damage = 0;
        //    if (casterNature != null)
        //    {
        //        damage = casterNature.GetNatureValue(NatureType.PRO_ATK);
        //    }
        //    return damage;
        //}

        //public int GetBaseDamage(Natures casterNature, Natures targetNature)
        //{
        //    int damage = 0;
        //    if (casterNature != null)
        //    {
        //        damage = casterNature.GetNatureValue(NatureType.PRO_ATK);
        //    }
        //    return damage;
        //}

        //public int GetBombSeedDamage(int level, Natures casterNature, Natures targetNature)//炸弹种子（技能已取消）
        //{
        //    float damage = 2223 * NgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetCallHeroDamage(int level, Natures casterNature, Natures targetNature)//???
        //{
        //    float damage = 1000 * NgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetCDDamage(int level, Natures casterNature, Natures targetNature)//蜡烛技能
        //{
        //    float damage = 322 * NgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetCureDamage(int level, Natures casterNature, Natures targetNature)//回复技能（已改）
        //{
        //    float damage = -245 * NgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetEnemyMainHeroDamage(int level, Natures casterNature, Natures targetNature)//乔司技能
        //{
        //    float damage = 494 * SRgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetFireDamage(int level, Natures casterNature, Natures targetNature)//火焰术技能（已改）
        //{
        //    float damage = 204 * NgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetFrozenBombDamage(int level, Natures casterNature, Natures targetNature)//冰冻爆炸（已改）
        //{
        //    float damage = 433 * SRgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetLeaveDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    float damage = 50 * NgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetPosionDamage(int level, Natures casterNature, Natures targetNature)//主角技能中毒（已改）
        //{
        //    float damage = 134 * NgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetThunderDamage(int level, Natures casterNature, Natures targetNature)//雷电术（已改）
        //{
        //    float damage = 122 * NgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetPriestAttackDamage(Natures casterNature, Natures targetNature)
        //{
        //    int damage = 0;
        //    if (casterNature != null)
        //    {
        //        damage = casterNature.GetNatureValue(NatureType.PRO_ATK);
        //    }
        //    return -damage;
        //}

        //public int GetTankAttackDamage(Natures casterNature, Natures targetNature)
        //{
        //    int damage = 0;
        //    if (casterNature != null)
        //    {
        //        damage = casterNature.GetNatureValue(NatureType.PRO_ATK);
        //    }
        //    return damage;
        //}

        //public int GetWarriorAttackDamage(Natures casterNature, Natures targetNature)
        //{
        //    int damage = 0;
        //    if (casterNature != null)
        //    {
        //        damage = casterNature.GetNatureValue(NatureType.PRO_ATK);
        //    }
        //    return damage;
        //}
        //public int GetLizardPosionDamage(int level, Natures casterNature, Natures targetNature)//毒蜥蜴技能中毒
        //{
        //    float damage = 122 * RgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetChargeDamage(int level, Natures casterNature, Natures targetNature, float distance)//草尼鹿技能
        //{
        //    float damage = 1444 * distance / 18 * SRgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetShieldDamage(int level, int value)
        //{
        //    float damage = value * NgrowParam[level - 1]; 

        //    return (int)damage;
        //}

        //public int GetAOEAddHpDamage(int level, Natures casterNature, Natures targetNature)//主角治疗技能
        //{
        //    float damage = -245 * NgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public int GetLowestAddHpDamage(int level, Natures casterNature, Natures targetNature)//圣疗之光技能
        //{
        //    float damage = -788 * SRgrowParam[level - 1];

        //    return (int)damage;
        //}
        

        //public int GetAOEAllDamage(Natures casterNature, int casterLevel)//卡洛技能
        //{
        //    int damage = (int)(400 * SSRgrowParam[casterLevel - 1]);
        //    return damage;
        //}

        ///// <summary>
        ///// 随机攻击一个目标
        ///// </summary>
        ///// <param name="level"></param>
        ///// <param name="casterNature"></param>
        ///// <param name="targetNature"></param>
        ///// <returns></returns>
        //public int GetRandomOneDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    float damage = 506 * SRgrowParam[level - 1];

        //    return (int)damage;
        //}

        ///// <summary>
        ///// 眩晕造成伤害
        ///// </summary>
        ///// <param name="level"></param>
        ///// <param name="casterNature"></param>
        ///// <param name="targetNature"></param>
        ///// <returns></returns>
        //public int GetDizzyDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    float damage = 248 * SSRgrowParam[level - 1];

        //    return (int)damage;
        //}

        ///// <summary>
        ///// 死亡后AOE伤害
        ///// </summary>
        ///// <param name="level"></param>
        ///// <param name="casterNature"></param>
        ///// <param name="targetNature"></param>
        ///// <returns></returns>
        //public int GetDeadAOEDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    float damage = 389 * NgrowParam[level - 1];

        //    return (int)damage;
        //}

        //public Dictionary<int, int> GetNextSummonNature(Dictionary<int, int> natures, int deadCount)
        //{
        //    double[] param = new double[] { 3.34, 5.91, 8.59, 11.44 };

        //    Dictionary<int, int> nextNatures = new Dictionary<int, int>();
        //    int originMaxHp = 0;
        //    int nextMaxHp = 0;
        //    int index = Math.Min(param.Length - 1, deadCount - 1);
        //    if (natures.TryGetValue((int)NatureType.PRO_MAX_HP, out originMaxHp))
        //    {
        //        // 计算下次召唤maxHp 
        //        nextMaxHp = (int)(param[index] * originMaxHp);
        //        nextNatures.Add((int)NatureType.PRO_MAX_HP, nextMaxHp);
        //    }
        //    int originAtk = 0;
        //    int nextAtk = 0;
        //    if (natures.TryGetValue((int)NatureType.PRO_ATK, out originAtk))
        //    {
        //        // 计算下次召唤maxHp 
        //        nextAtk = (int)(param[index] * originAtk);
        //        nextNatures.Add((int)NatureType.PRO_ATK, nextAtk);
        //    }

        //    return nextNatures;
        //}

        ///// <summary>
        ///// 攻击目标死亡（助攻也算）后，攻击增加
        ///// </summary>
        ///// <param name="level"></param>
        ///// <returns></returns>
        //public int GetKillAddAttack(int level)
        //{
        //    int AddAttack = (int)(41.5 * RgrowParam[level - 1]);
        //    return AddAttack;
        //}

        //public int GetAddAttackBuff(int level, Natures casterNature, Natures targetNature)
        //{   
        //    int AddAttack= (int)(133 * SSRgrowParam[level - 1]);
        //    return AddAttack;
        //}

        ///// <summary>
        ///// 伊蒙 出生AOE伤害
        ///// </summary>
        ///// <param name="level"></param>
        ///// <param name="casterNature"></param>
        ///// <param name="targetNature"></param>
        ///// <returns></returns>
        //public int GetBornAOEDamage(int level, Natures casterNature, Natures targetNature)//伊蒙技能AOE伤害
        //{
        //    float damage = 410 * NgrowParam[level - 1];

        //    return (int)damage;
        //}

        //private bool GetListValue<T>(List<T> list, int index, out T value)
        //{
        //    if (list == null || index < 0 || index >= list.Count)
        //    {
        //        value = default(T);
        //        return false;
        //    }
        //    value = list[index];
        //    return true;
        //}

        //// 巨龙-火球一次性伤害
        //public int GetFireBallDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    return 2799;
        //}
        //// 巨龙-火球持续性伤害
        //public int GetFireBallPeriodDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    return 187;
        //}

        //public int GetBreathDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    return 746;
        //}

        //public int GetIcicleDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    return 3339;
        //}

        //public int GetArmourBreakDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    return 557;
        //}

        //public int GetBloodGodDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    return 1712;
        //}

        //public int GetMagicBombDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    return 823;
        //}

        //public int GetReduceHpDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    return 549;
        //}

        //public int GetStampTriggerRemoteDamage(int level, Natures casterNature, Natures targetNature)
        //{
        //    return 5488;
        //}
    }
}
