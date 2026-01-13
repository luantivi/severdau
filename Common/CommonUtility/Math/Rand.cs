using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    public static class RAND
    {
        private static int count = 0;
        private static Random rand = new Random(GetRandomSeedbyGuid());

        static public int Range(int min, int max)
        {
            if (count >= 10000)
            {
                rand = new Random(GetRandomSeedbyGuid());
                count = 0;
            }
            count++;
            return rand.Next(min, max + 1);
        }

        /// <summary>
        /// 使用Guid生成种子
        /// </summary>
        /// <returns></returns>
        static int GetRandomSeedbyGuid()
        {
            return new Guid().GetHashCode();
        }

        static public bool Happened(float value)
        {
            rand = new Random(GetRandomSeed());
            int result = rand.Next(0, 10000);
            value *= 100;
            if (result < value)
            {
                return true;
            }
            return false;
        }
        public static int GetRandomSeed()
        {
            byte[] bytes = new byte[4];
            System.Security.Cryptography.RNGCryptoServiceProvider rng = new System.Security.Cryptography.RNGCryptoServiceProvider();
            rng.GetBytes(bytes);
            return BitConverter.ToInt32(bytes, 0);
        }
        static public float RangeFloat(float min, float max)
        {
            //count++;
            return (float)(rand.NextDouble() * (max - min)) + min;
        }

        public static int RandValue(Dictionary<int, int> randomDic, int weightSum)
        {
            int weight = RAND.Range(0, weightSum);
            foreach (var item in randomDic)
            {
                if (weight <= item.Value) return item.Key;

                weight -= item.Value;
            }

            return 0;
        }

        static public double NextDouble()
        {
            return rand.NextDouble();
        }

        // 返回随机索引
        static public int RollBall(List<int> rateList)
        {
            int index = 0;
            int totalRange = 0;
            List<int> rangeList = new List<int>();
            for (int i = 0; i < rateList.Count; i++)
            {
                totalRange += rateList[i];
                rangeList.Add(totalRange);
            }
            int rate = Range(1, totalRange);
            for (int i = 0; i < rangeList.Count; i++)
            {
                if (i == 0 && rate <= rangeList[i])
                {
                    index = 0;
                    break;
                }
                else if (i > 0 && i < rangeList.Count - 1)
                {
                    if (rate > rangeList[i - 1] && rate <= rangeList[i])
                    {
                        index = i;
                        break;
                    }
                }
                else
                {
                    // 最后一个
                    index = i;
                }
            }
            return index;
        }
    }

    public static class NewRAND
    {
        public static int Next(int min, int max)
        {
            byte[] bytes = new byte[4];
            System.Security.Cryptography.RNGCryptoServiceProvider rng = new System.Security.Cryptography.RNGCryptoServiceProvider();
            rng.GetBytes(bytes);
            int randomNum = BitConverter.ToUInt16(bytes, 0);
            Random random = new Random(randomNum);
            return random.Next(min, max + 1);
        }
    }
}
