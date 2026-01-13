using ScriptInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommonUtility;

namespace ScriptWrapper
{
    public class CacluateBattlePower : IBattlePower
    {
        //        生命 攻击  防御 命中  闪避 暴击  暴抗 穿刺  护甲
        //70	1	0.5	0.46	0.46	0.42	0.42	1	0.5

        public static Dictionary<NatureType, float> natureParams = new Dictionary<NatureType, float>();

        public static List<NatureType> basicNatures = new List<NatureType>();

        public static int BattleScale = 5;
        public static int ScoreScale = 100;
        public static int FourDim = 10;

        static CacluateBattlePower()
        {
            natureParams.Add(NatureType.PRO_MAX_HP, 1f);
            natureParams.Add(NatureType.PRO_ATK, 27f);
            natureParams.Add(NatureType.PRO_DEF, 22.5f);
            natureParams.Add(NatureType.PRO_HIT, 31.5f);
            natureParams.Add(NatureType.PRO_FLEE, 31.2f);
            natureParams.Add(NatureType.PRO_CRI, 44.2f);
            natureParams.Add(NatureType.PRO_RES, 44.8f);
            natureParams.Add(NatureType.PRO_IMP, 40.2f);
            natureParams.Add(NatureType.PRO_ARM, 76.5f);
            natureParams.Add(NatureType.PRO_DAM, 541.2f);
            natureParams.Add(NatureType.PRO_RDC_DMG_RATIO, 541.2f);

            basicNatures.Add(NatureType.PRO_POW);
            basicNatures.Add(NatureType.PRO_CON);
            basicNatures.Add(NatureType.PRO_EXP);
            basicNatures.Add(NatureType.PRO_AGI);
        }

        public int CaculateBattlePower(Natures natureList)
        {
            double temp = 0;
            foreach (var item in natureParams)
            {
                temp += natureList.GetNatureValue(item.Key) * item.Value;
            }
            return (int)temp;
        }

        public int CaculateItemScore(Natures natureList)
        {
            double temp = 0;
            foreach (var item in natureParams)
            {
                temp += natureList.GetNatureValue(item.Key) / item.Value;
            }
            //type == NatureType.PRO_POW || type == NatureType.PRO_CON || type == NatureType.PRO_EXP || type == NatureType.PRO_AGI;
            return (int)(temp / ScoreScale + natureList.GetNatureValue(NatureType.PRO_POW) + natureList.GetNatureValue(NatureType.PRO_CON)
                + natureList.GetNatureValue(NatureType.PRO_EXP) + natureList.GetNatureValue(NatureType.PRO_AGI));
        }

        //public int CaculateItemScore2(Dictionary<NatureType, long> natureList)
        //{
        //    double temp = 0;
        //    foreach (var item in natureParams)
        //    {
        //        long natureValue = 0;
        //        natureList.TryGetValue(item.Key, out natureValue);
        //        temp += natureValue / item.Value;
        //    }
        //    temp = temp / ScoreScale;
        //    foreach(var item in basicNatures)
        //    {
        //        long natureValue = 0;
        //        natureList.TryGetValue(item, out natureValue);
        //        temp += natureValue;
        //    }
        //    return (int)temp;
        //}


        public int CaculateItemScore2(Dictionary<NatureType, long> natureList)
        {
            double temp = 0;
            foreach (var item in natureParams)
            {
                long natureValue = 0;
                natureList.TryGetValue(item.Key, out natureValue);
                temp += natureValue * item.Value;
            }
            //temp = temp / ScoreScale;
            //foreach (var item in basicNatures)
            //{
            //    long natureValue = 0;
            //    natureList.TryGetValue(item, out natureValue);
            //    temp += natureValue;
            //}
            return (int)temp;
        }

        public int CaculateSoulBoneScore(Dictionary<NatureType, long> natureList)
        {
            double temp = 0;
            //foreach (var item in natureParams)
            //{
            //    long natureValue = 0;
            //    natureList.TryGetValue(item.Key, out natureValue);
            //    temp += natureValue / item.Value;
            //}
            //temp = temp / ScoreScale;
            foreach (var item in basicNatures)
            {
                long natureValue = 0;
                natureList.TryGetValue(item, out natureValue);
                temp += natureValue;
            }
            return (int)(temp*650);
        }
    }
}
