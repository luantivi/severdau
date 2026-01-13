using ScriptInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScriptWrapper
{
    public class EquipmentManager : IEquipmentManager
    {


        public int GetInjectionUpperLimit(int slotId, int natureType, int level, int color)
        {
            //        生命 攻击  防御 命中  闪避 暴击  暴抗 穿刺  护甲 力量  体质 爆发  敏捷
            //1568000	28000	13066.66667	13888.49477	13888.49477	11640	11640	33600	16800	240	240	240	240
            double baseNum = 0;
            double colorFactor = 1;
            injectNatureFactors.TryGetValue(natureType, out baseNum);
            injectionColorFactors.TryGetValue(color, out colorFactor);
            double limit = baseNum * Math.Pow(colorFactor / 100.0, 1.5) * Math.Pow(level / 12.0, 1.3);
            return (int)limit;
        }

        public Dictionary<int, int> GetUpgradeNatureValue(int heroLevel,int part, int level, int color, HashSet<int> baseNatures)
        {
            //            生命 攻击  防御 命中  闪避 暴击  暴抗 穿刺  护甲
            //3626    51.8    25.9    23.68   23.68   21.534  21.534  51.8    25.9
            
            Dictionary<int, int> ans = new Dictionary<int, int>();
            foreach(var natureType in baseNatures)
            {
                double curValue = 1;
                double baseNum = 0;
                double colorFactor = 1;
                upgradeNatureFactors.TryGetValue(natureType, out baseNum);
                upgradeColorFactors.TryGetValue(color, out colorFactor);
                curValue = baseNum * Math.Pow(colorFactor, 1.5) * Math.Pow(level / 12.0, 1.3);
                ans[natureType] = (int)curValue;
            }

            return ans;
        }


        #region 静态内容
        private static int material1 = 6301, material2 = 6302, material3 = 6303, material4 = 6304;//升级材料
        private static Dictionary<int, int> materialFactors = new Dictionary<int, int>();
        private static Dictionary<int, double> injectNatureFactors = new Dictionary<int, double>();
        private static Dictionary<int, double> injectionColorFactors = new Dictionary<int, double>();
        private static Dictionary<int, double> upgradeNatureFactors = new Dictionary<int, double>();
        private static Dictionary<int, double> upgradeColorFactors = new Dictionary<int, double>();
        static EquipmentManager()
        {
            //{ material1 = 500,material2 = 1000,material3 = 3000,material4 = 4000 }
            materialFactors[material1] = 500;
            materialFactors[material2] = 1000;
            materialFactors[material3] = 2000;
            materialFactors[material4] = 4000;

            //        生命 攻击  防御 命中  闪避 暴击  暴抗 穿刺  护甲 力量  体质 爆发  敏捷
            //1568000	28000	13066.66667	13888.49477	13888.49477	11640	11640	33600	16800	240	240	240	240
            injectNatureFactors.Add(13, 1568000);
            injectNatureFactors.Add(16, 28000);
            injectNatureFactors.Add(19, 13066.66667);
            injectNatureFactors.Add(22, 13888.49477);
            injectNatureFactors.Add(25, 13888.49477);
            injectNatureFactors.Add(28, 11640);
            injectNatureFactors.Add(31, 11640);
            injectNatureFactors.Add(34, 33600);
            injectNatureFactors.Add(37, 16800);
            injectNatureFactors.Add(1, 240);
            injectNatureFactors.Add(4, 240);
            injectNatureFactors.Add(7, 240);
            injectNatureFactors.Add(10, 240);

            injectionColorFactors.Add(1, 50);
            injectionColorFactors.Add(2, 60);
            injectionColorFactors.Add(3, 70);
            injectionColorFactors.Add(4, 80);
            injectionColorFactors.Add(5, 90);
            injectionColorFactors.Add(6, 100);

            //            生命 攻击  防御 命中  闪避 暴击  暴抗 穿刺  护甲
            //3626    51.8    25.9    23.68   23.68   21.534  21.534  51.8    25.9
            upgradeNatureFactors.Add(13, 80);
            upgradeNatureFactors.Add(16, 6);
            upgradeNatureFactors.Add(19, 3);
            upgradeNatureFactors.Add(22, 3);
            upgradeNatureFactors.Add(25, 3);
            upgradeNatureFactors.Add(28, 2);
            upgradeNatureFactors.Add(31, 2);
            upgradeNatureFactors.Add(34, 6);
            upgradeNatureFactors.Add(37, 3);

            upgradeColorFactors.Add(1, 50);
            upgradeColorFactors.Add(2, 60);
            upgradeColorFactors.Add(3, 70);
            upgradeColorFactors.Add(4, 80);
            upgradeColorFactors.Add(5, 90);
            upgradeColorFactors.Add(6, 100);


        }
        #endregion

        public int GetUpgradeSuccessRate(int baseRate, Dictionary<int, int> typeIdAndNum)
        {
            //6301 6302 6303 6304
            long tempAns = 10000;
            foreach (var kv in typeIdAndNum)
            {
                int coeff = 0;
                if (materialFactors.TryGetValue(kv.Key, out coeff))
                {
                    tempAns += kv.Value * coeff;
                }
            }
            long rate = baseRate * tempAns;
            return (int)rate/10000;
        }
    }
}
