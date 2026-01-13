using CommonUtility;
using Logger;
using ScriptInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScriptWrapper
{
    public class SoulRingManager : ISoulRingManager
    {
        private int[] efficient = new int[10] { 10, 20, 30, 40, 50, 50, 50, 50, 50, 50 };
        private int coef = 3;
        //public int GetHelpAbsorbAbTime(int slot, int friendScore)
        public int GetHelpAbsorbAbTime(int slot, int battlePower)
        {
            //int Abtime = 0;
            //if (efficient.Count() < slot)
            //{
            //    return Abtime;
            //}
            //Abtime = (friendScore + 1) * coef * efficient[slot - 1];
            // abtime = battlePower /10  1.1次方，乘以0.02, + 10;
            return (int)(Math.Pow(battlePower*0.1 + 1, 1.1) * 0.02 + 10);
        }

        //属性与取值下标的映射 <属性，下标>
        private Dictionary<NatureType, int> attrIndexDic = new Dictionary<NatureType, int>{
            { NatureType.PRO_MAX_HP,0},
            { NatureType.PRO_ATK,1},
            { NatureType.PRO_DEF,2},
            { NatureType.PRO_HIT,3},
            { NatureType.PRO_FLEE,4},
            { NatureType.PRO_CRI,5},
            { NatureType.PRO_RES,6},
            { NatureType.PRO_IMP,7},
            { NatureType.PRO_ARM,8},
        };

        private int[] B = new int[9] { 4900, 700, 350, 320, 320, 291, 291, 700, 350 };
        private double[] a = new double[9] { 1.5, 1.5, 1.5, 1.5, 1.5, 1.5, 1.5, 1.5, 1.5 };
        private int[] T = new int[9] { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        private float P = 0.06f;
        private int C = 3;

        //最大年
        private int[] M = new int[10] { 1000000, 1000000, 1000000, 1000000, 1000000, 1000000, 1000000, 1000000, 1000000, 1000000 };


        private int[] maxEnhanceCount = new int[10] { 99, 99, 99, 99, 99, 99, 99, 99, 99, 99 };
        private float enhanceP = 0.16f;

        private int[] minLevel = new int[10] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };

        private float F = 0.03f;

        /// <summary>
        /// Z值的 修正值 
        /// </summary>
        private Dictionary<NatureType, int> attrBaseValues = new Dictionary<NatureType, int>{
            { NatureType.PRO_MAX_HP,200},
            { NatureType.PRO_ATK,150},
            { NatureType.PRO_DEF,120},
            { NatureType.PRO_HIT,150},
            { NatureType.PRO_FLEE,100},
            { NatureType.PRO_CRI,100},
            { NatureType.PRO_RES,100},
            { NatureType.PRO_IMP,150},
            { NatureType.PRO_ARM,120},
        };

        /// <summary>
        /// 基础属性
        /// </summary>
        /// <param name="slot"></param>
        /// <param name="year"></param>
        /// <param name="mainAttrTypes"></param>
        /// <returns></returns>
        public Dictionary<NatureType, int> GetBaseMainAttrs(int year, List<NatureType> mainAttrTypes)
        {
            Dictionary<NatureType, int> attrs = new Dictionary<NatureType, int>();
            foreach (var item in mainAttrTypes)
            {
                double Z1 = GetZ1(item);

                int Z = (int)(Z1 * year / M[0]) + attrBaseValues[item];
                attrs.Add(item, Z);
            }
            return attrs;
        }

        private double GetZ1(NatureType natureType)
        {
            double L = 100;
            int attrIndex;
            if (attrIndexDic.TryGetValue(natureType, out attrIndex))
            {
                float B1 = B[attrIndex];
                double a1 = a[attrIndex];
                float T1 = T[attrIndex];

                double Z1 = (B1 * Math.Pow(L, a1) + T1) * P / C;
                return Z1;
            }
            return 0;
        }


        float A = 0.05f;
        /// <summary>
        /// 强化主属性
        /// </summary>
        /// <param name="slot"></param>
        /// <param name="level"></param>
        /// <param name="mainAttrs">这是一个胚子，基础属性</param>
        /// <returns></returns>
        public Dictionary<NatureType, int> GetEnhanceMainAttrs(int level, Dictionary<NatureType, int> mainAttrs)
        {
            Dictionary<NatureType, int> attrs = new Dictionary<NatureType, int>();
            foreach (var item in mainAttrs)
            {
                //float Z = GetEnhanceZ(slot,item.Key);
                //int value = (int)((Z / maxEnhanceCount[slotPos]) * (level - minLevel[slotPos]) + item.Value);
                int Z = (int)(item.Value * (1 + level * A));
                attrs.Add(item.Key, Z);
            }
            return attrs;
        }

        //private float GetEnhanceZ(int slot,NatureType natureType)
        //{
        //    //double L = slot * 10;
        //    double L = 100;
        //    int attrIndex;
        //    if (attrIndexDic.TryGetValue(natureType, out attrIndex))
        //    {
        //        float B1 = B[attrIndex];
        //        double a1 = a[attrIndex];
        //        float T1 = T[attrIndex];

        //        double Z1 = (B1 * Math.Pow(L, a1) + T1) * P / C;

        //        float Z = (float)(((B1 * Math.Pow(100, a1) + T1) * 0.16) / C - Z1);
        //        return Z;
        //    }
        //    //float Z = item.Value * (1 / P * enhanceP - 1);
        //    return 0;
        //}

        public int GetMaxLevel(int year)
        {
            return 100;
        }

        public Dictionary<NatureType, int> GetUltAttrs(int level, List<NatureType> ultAttrTypes)
        {
            Dictionary<NatureType, int> attrs = new Dictionary<NatureType, int>();

            foreach (var item in ultAttrTypes)
            {
                int attrIndex;
                if (attrIndexDic.TryGetValue(item, out attrIndex))
                {
                    float B1 = B[attrIndex];
                    double a1 = a[attrIndex];
                    float T1 = T[attrIndex];
                    //int Z2 = (int)((B1 * Math.Pow(100, a1) + T1) * F * 0.33/ (maxEnhanceCount[slotPos] + 1) * (level - minLevel[slotPos] + 1));
                    int Z2 = (int)((B1 * Math.Pow(100, a1) + T1) * F * 0.33);
                    int Z = (int)(Z2 * (1 + level * A));
                    attrs.Add(item, Z2);
                }
            }
            return attrs;
        }

        //简单
        //private Dictionary<int, Dictionary<int, int>> dificulty1 = new Dictionary<int, Dictionary<int, int>>()
        //{
        //    {1, new Dictionary<int, int>() { { 50, 9000}, { 100, 9800}, { 150, 9900 }, { 200, 9950 }, { 250, 9990 }, { 300, 10000 } } },
        //    {2, new Dictionary<int, int>() { { 100, 9000}, { 200, 9800}, { 300, 9900 }, { 400, 9950 }, { 500, 9990 }, { 600, 10000 } } },
        //    {3, new Dictionary<int, int>() { { 200, 9000}, { 400, 9800}, { 600, 9900 }, { 800, 9950 }, { 1000, 9990 }, { 1200, 10000 } } },
        //    {4, new Dictionary<int, int>() { { 500, 9000}, { 1000, 9800}, { 1500, 9900 }, { 2000, 9950 }, { 2500, 9990 }, { 3000, 10000 } } },
        //    {5, new Dictionary<int, int>() { { 1000, 9000}, { 2000, 9800}, { 3000, 9900 }, { 4000, 9950 }, { 5000, 9990 }, { 6000, 10000 } } },
        //    {6, new Dictionary<int, int>() { { 2000, 9000}, { 4000, 9800}, { 6000, 9900 }, { 8000, 9950 }, { 10000, 9990 }, { 12000, 10000 } } },
        //    {7, new Dictionary<int, int>() { { 5000, 9000}, { 10000, 9800}, { 15000, 9900 }, { 20000, 9950 }, { 25000, 9990 }, { 30000, 10000 } } },
        //    {8, new Dictionary<int, int>() { { 10000, 9000}, { 20000, 9800}, { 30000, 9900 }, { 40000, 9950 }, { 50000, 9990 }, { 60000, 10000 } } },
        //    {9, new Dictionary<int, int>() { { 20000, 9000}, { 40000, 9800}, { 60000, 9900 }, { 80000, 9950 }, { 100000, 9990 }, { 120000, 10000 } } },
        //    {10, new Dictionary<int, int>() { { 100000, 9000}, { 200000, 9800}, { 300000, 9900 }, { 400000, 9950 }, { 500000, 9990 }, { 600000, 10000 } } }
        //};

        ////困难
        //private Dictionary<int, Dictionary<int, int>> dificulty2 = new Dictionary<int, Dictionary<int, int>>()
        //{
        //    {1, new Dictionary<int, int>() { { 100, 5000}, { 150, 7000 }, { 200, 8000 }, { 250, 9000 }, { 300, 9500 }, { 350, 9800 }, { 400, 10000 } } },
        //    {2, new Dictionary<int, int>() { { 200, 5000}, { 300, 7000 }, { 400, 8000 }, { 500, 9000 }, { 600, 9500 }, { 700, 9800 }, { 800, 10000 } } },
        //    {3, new Dictionary<int, int>() { { 400, 5000}, { 600, 7000 }, { 800, 8000 }, { 1000, 9000 }, { 1200, 9500 }, { 1400, 9800 }, { 1600, 10000 } } },
        //    {4, new Dictionary<int, int>() { { 1000, 5000}, { 1500, 7000 }, { 2000, 8000 }, { 2500, 9000 }, { 3000, 9500 }, { 3500, 9800 }, { 4000, 10000 } } },
        //    {5, new Dictionary<int, int>() { { 2000, 5000}, { 3000, 7000 }, { 4000, 8000 }, { 5000, 9000 }, { 6000, 9500 }, { 7000, 9800 }, { 8000, 10000 } } },
        //    {6, new Dictionary<int, int>() { { 4000, 5000}, { 6000, 7000 }, { 8000, 8000 }, { 10000, 9000 }, { 12000, 9500 }, { 14000, 9800 }, { 16000, 10000 } } },
        //    {7, new Dictionary<int, int>() { { 10000, 5000}, { 15000, 7000 }, { 20000, 8000 }, { 25000, 9000 }, { 30000, 9500 }, { 35000, 9800 }, { 40000, 10000 } } },
        //    {8, new Dictionary<int, int>() { { 20000, 5000}, { 30000, 7000 }, { 40000, 8000 }, { 50000, 9000 }, { 60000, 9500 }, { 70000, 9800 }, { 80000, 10000 } } },
        //    {9, new Dictionary<int, int>() { { 40000, 5000}, { 60000, 7000 }, { 80000, 8000 }, { 100000, 9000 }, { 120000, 9500 }, { 140000, 9800 }, { 160000, 10000 } } },
        //    {10, new Dictionary<int, int>() { { 200000, 5000}, { 300000, 7000 }, { 400000, 8000 }, { 500000, 9000 }, { 600000, 9500 }, { 700000, 9800 }, { 800000, 10000 } } }
        //};

        ////魔王
        //private Dictionary<int, Dictionary<int, int>> dificulty3 = new Dictionary<int, Dictionary<int, int>>()
        //{
        //    {1, new Dictionary<int, int>() { { 150, 3000 }, { 200, 5500 }, { 250, 7500 }, { 300, 8000 }, { 350, 9000 }, { 400, 10000 } } },
        //    {2, new Dictionary<int, int>() { { 300, 3000 }, { 400, 5500 }, { 500, 7500 }, { 600, 8000 }, { 700, 9000 }, { 800, 10000 } } },
        //    {3, new Dictionary<int, int>() { { 600, 3000 }, { 800, 5500 }, { 1000, 7500 }, { 1200, 8000 }, { 1400, 9000 }, { 1600, 10000 } } },
        //    {4, new Dictionary<int, int>() { { 1500, 3000 }, { 2000, 5500 }, { 2500, 7500 }, { 3000, 8000 }, { 3500, 9000 }, { 4000, 10000 } } },
        //    {5, new Dictionary<int, int>() { { 3000, 3000 }, { 4000, 5500 }, { 5000, 7500 }, { 6000, 8000 }, { 7000, 9000 }, { 8000, 10000 } } },
        //    {6, new Dictionary<int, int>() { { 6000, 3000 }, { 8000, 5500 }, { 10000, 7500 }, { 12000, 8000 }, { 14000, 9000 }, { 16000, 10000 } } },
        //    {7, new Dictionary<int, int>() { { 15000, 3000 }, { 20000, 5500 }, { 25000, 7500 }, { 30000, 8000 }, { 35000, 9000 }, { 40000, 10000 } } },
        //    {8, new Dictionary<int, int>() { { 30000, 3000 }, { 40000, 5500 }, { 50000, 7500 }, { 60000, 8000 }, { 70000, 9000 }, { 80000, 10000 } } },49
        //    {9, new Dictionary<int, int>() { { 60000, 3000 }, { 80000, 5500 }, { 100000, 7500 }, { 120000, 8000 }, { 140000, 9000 }, { 160000, 10000 } } },
        //    {10, new Dictionary<int, int>() { { 300000, 3000 }, { 400000, 5500 }, { 500000, 7500 }, { 600000, 8000 }, { 700000, 9000 }, { 800000, 10000 } } }
        //};

        private Dictionary<int, int> boxDiffculty = new Dictionary<int, int>
        {
            { 1,1},
            { 2,1},
            { 3,1},
            { 4,3},
            { 5,3},
            { 6,3},
        };

        private Dictionary<int, int> boxResearch = new Dictionary<int, int>
        {
            { 1,100},
            { 2,300},
            { 3,100},
            { 4,300},
            { 5,100},
            { 6,300},
        };

        private Dictionary<int, int> research2Year = new Dictionary<int, int>
        {
            {1,45},
            {2,45},
            {4,45},
            {6,45},
            {8,45},
            {14,45},
            {20,45},
            {25,45},
            {112,45},
            {224,45},
            {359,45},
            {475,45},
            {648,45},
            {922,45},
            {1325,45},
            {1744,45},
            {2377,45},
            {2944,45},
            {3971,45},
            {6000,45},
            {100000,45}
        };

        //private int part = 10;//区间份数
        //private float minRate = 0.9f;//区间下限比例
        //private float compressRate = 0.2f;//压缩比
        //private int maxResearch = 600;

        public int GetYearByBox(int pos, int quality)
        {
            int difficulty = boxDiffculty[quality];
            int research = boxResearch[quality];
            //return GetYear(difficulty, pos, research);
            return GetYear(difficulty, research);
        }

        public int GetYear(int difficuty, int research)
        {
            int growth = 0;
            research = research == 0 ? 1 : research;
            foreach (var kv in research2Year)
            {
                if (research <= kv.Key)
                {
                    growth = kv.Value;
                    break;
                }
            }

            //int yearMin = Math.Min(research * growth, 1000000);
            //int yearMax = 50 * Math.Min(research * growth, 1000000);

            int yearMin = Math.Min(difficuty == 1 ? research * 20 + 50 : research * 20 + 50, 800000);
            int yearMax = Math.Min(research >15200 ? research *10 + 532100 : research * growth + 100, 1000000);

            int rand = RAND.Range(0, 100);

            return yearMin + (int)((yearMax - yearMin) / 100f * rand);
        }

        //public int GetYear(int difficulty, int slot, int research)
        //{
        //    int slotPos = slot - 1;
        //    Dictionary<int, int> probs;

        //    switch (difficulty)
        //    {
        //        case 1:
        //            probs = dificulty1[slot];
        //            break;
        //        case 2:
        //            probs = dificulty2[slot];
        //            break;
        //        case 3:
        //            probs = dificulty3[slot];
        //            break;
        //        default:
        //            probs = null;
        //            break;
        //    }

        //    int A = 0;
        //    int D = 0;
        //    int num = NewRAND.Next(1, 10000);
        //    if (probs != null)
        //    {
        //        foreach (var kv in probs)
        //        {
        //            if (num <= kv.Value)
        //            {
        //                A = kv.Key;
        //                break;
        //            }
        //        }

        //        float minYear = A * minRate;
        //        float step = (A - minYear) * 1.0f / part;
        //        List<float> years = new List<float>();
        //        for (int i = 0; i < part; ++i)
        //        {
        //            years.Add(minYear + i * step);
        //        }
        //        years.Add(A);//包含上限
        //        int index = NewRAND.Next(0, years.Count - 1);

        //        int maxYear = M[slotPos];
        //        int B = (int)years[index];
        //        int C = (int)((research * 1.0f / maxResearch) * compressRate * maxYear);
        //        D = B + C;

        //        if (D > maxYear)
        //        {
        //            D = maxYear;
        //        }
        //    }

        //    return D;
        //}


        /// <summary>
        /// value 为 吸收等级 ， key为 年份区间
        /// </summary>
        public Dictionary<int[], int> keyValues = new Dictionary<int[], int>
        {
            {(new int[2]{ 1,300000}) ,  10 },
            {(new int[2]{ 300001,400000}) ,  10 },
            {(new int[2]{ 400001,500000}) ,  10 },
            {(new int[2]{ 500001,600000}) ,  10 },
            {(new int[2]{ 600001,700000}) ,  10 },
            {(new int[2]{ 700001,750000}) ,  10 },
            {(new int[2]{ 750001,800000}) ,  10 },
            {(new int[2]{ 800001,850000}) ,  10 },
            {(new int[2]{ 850001,900000}) ,  10 },
            {(new int[2]{ 900001, 1500000}) ,  10 }
        };

        public int GetAbsorbHeroLevel(int year)
        {
            foreach (var item in keyValues)
            {
                var key = item.Key;
                if (key[0] <= year && year <= key[1])
                {
                    return item.Value;
                }
            }
            return 0;
        }

        //测试用魂环年限对应LEVEL计算
        private Dictionary<int, float[]> year2level = new Dictionary<int, float[]>()//魂环年限对应level的区间
        {
            {0, new float[]{ 0, 0} },
			{1, new float[]{ 10, 10} },
			{2, new float[]{ 50, 13} },
			{3, new float[]{ 80, 19} },
			{4, new float[]{ 218, 26} },
			{5, new float[]{ 277, 33} },
			{6, new float[]{ 395, 41} },
			{7, new float[]{ 690, 49} },
			{8, new float[]{ 926, 58} },
			{9, new float[]{ 1221, 67} },
			{10, new float[]{ 1457, 76} },
			{11, new float[]{ 1752, 86} },
			{12, new float[]{ 1988, 96} },
			{13, new float[]{ 2283, 107} },
			{14, new float[]{ 3168, 118} },
			{15, new float[]{ 4053, 128} },
			{16, new float[]{ 4938, 140} },
			{17, new float[]{ 5823, 151} },
			{18, new float[]{ 6708, 163} },
			{19, new float[]{ 7593, 175} },
			{20, new float[]{ 8478, 187} },
			{21, new float[]{ 9363, 199} },
			{22, new float[]{ 10248, 211} },
			{23, new float[]{ 11133, 224} },
			{24, new float[]{ 12018, 237} },
			{25, new float[]{ 12903, 250} },
			{26, new float[]{ 13788, 263} },
			{27, new float[]{ 14673, 276} },
			{28, new float[]{ 15558, 290} },
			{29, new float[]{ 16443, 304} },
			{30, new float[]{ 17328, 318} },
			{31, new float[]{ 18213, 332} },
			{32, new float[]{ 19098, 346} },
			{33, new float[]{ 19983, 360} },
			{34, new float[]{ 20868, 375} },
			{35, new float[]{ 21753, 390} },
			{36, new float[]{ 23228, 405} },
			{37, new float[]{ 24703, 420} },
			{38, new float[]{ 26178, 436} },
			{39, new float[]{ 27653, 452} },
			{40, new float[]{ 29128, 468} },
			{41, new float[]{ 30603, 484} },
			{42, new float[]{ 32078, 500} },
			{43, new float[]{ 33553, 517} },
			{44, new float[]{ 35028, 534} },
			{45, new float[]{ 36503, 552} },
			{46, new float[]{ 37978, 570} },
			{47, new float[]{ 39453, 588} },
			{48, new float[]{ 40928, 607} },
			{49, new float[]{ 42403, 627} },
			{50, new float[]{ 43878, 647} },
			{51, new float[]{ 45353, 667} },
			{52, new float[]{ 46828, 689} },
			{53, new float[]{ 48303, 711} },
			{54, new float[]{ 49778, 734} },
			{55, new float[]{ 51253, 759} },
			{56, new float[]{ 52728, 784} },
			{57, new float[]{ 54203, 811} },
			{58, new float[]{ 55678, 840} },
			{59, new float[]{ 57153, 870} },
			{60, new float[]{ 58628, 902} },
			{61, new float[]{ 60103, 937} },
			{62, new float[]{ 62168, 974} },
			{63, new float[]{ 64233, 1014} },
			{64, new float[]{ 66298, 1057} },
			{65, new float[]{ 68363, 1104} },
			{66, new float[]{ 70428, 1156} },
			{67, new float[]{ 72493, 1212} },
			{68, new float[]{ 74558, 1274} },
			{69, new float[]{ 76623, 1343} },
			{70, new float[]{ 78688, 1418} },
			{71, new float[]{ 80753, 1502} },
			{72, new float[]{ 82818, 1596} },
			{73, new float[]{ 84883, 1701} },
			{74, new float[]{ 86948, 1817} },
			{75, new float[]{ 89013, 1948} },
			{76, new float[]{ 91078, 2096} },
			{77, new float[]{ 93143, 2261} },
			{78, new float[]{ 95208, 2448} },
			{79, new float[]{ 97273, 2659} },
			{80, new float[]{ 100000, 2897} },
			{81, new float[]{ 1500000, 15115} }
        };

        private Dictionary<int, float[]> Elementyear2level = new Dictionary<int, float[]>()//魂环年限对应level的区间
        {
            {0, new float[]{ 0, 0} },
            {1, new float[]{ 100000, 1 } },
            {2, new float[]{ 200000, 2 } },
            {3, new float[]{ 300000, 3 } },
            {4, new float[]{ 400000, 4 } },
            {5, new float[]{ 500000, 5 } },
            {6, new float[]{ 600000, 6 } },
            {7, new float[]{ 700000, 7 } },
            {8, new float[]{ 800000, 8 } },
            {9, new float[]{ 900000, 9 } },
            {10, new float[]{ 1000000, 10 }},
            {11, new float[]{ 1500000, 10 } }
        };

        public int GetNatureGrowthFactor(int year)//同一个区间内，level和年限平均分布
        {
            float level = 1;
            for (int i = 0; i <= 81; i++)
            {
                if (year <= year2level[i][0])
                {
                    float param = (year - year2level[i - 1][0]) / (year2level[i][0] - year2level[i - 1][0]);
                    level = year2level[i - 1][1] + param * (year2level[i][1] - year2level[i - 1][1]);

                    break;
                }
            }

            return (int)level;
        }

        public int GetElementGrowthFactor(int year)
        {
	        float level = 0;
	        for (int i = 0; i <= 11; i++)
	        {
		        if (year < Elementyear2level[i][0])
		        {
			        level = Elementyear2level[i - 1][1];

			        break;
		        }
	        }

	        return (int)level;
        }

        public int GetMaxYear(int research)
        {
            int growth = 0;
            research = research == 0 ? 1 : research;
            foreach (var kv in research2Year)
            {
                if (research <= kv.Key)
                {
                    growth = kv.Value;
                    break;
                }
            }        
            //int yearMax = Math.Min(research * growth + 100, 1000000);
            int yearMax = Math.Min(research > 15200 ? research * 10 + 532100 : research * growth + 100, 1000000);
            return yearMax;
        }
    }
}

