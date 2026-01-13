using CommonUtility;
using DataProperty;
using System.Collections.Generic;

namespace ServerModels
{
    public class MixSkillModel
    {
        public int Id { get; private set; }

        public List<int> Buffs { get; private set; }

        // 融合技开始出现的时间S
        public float S { get; private set; }

        // 出现武魂融合技概率速度K（%/每秒）
        public float K { get; private set; }

        // 两次武魂融合级弹版出现的最小时间间隔F,也就是CD时间
        public float F { get; private set; }
        
        // 正常战斗武魂融合技次数上限L
        public int L { get; private set; }


        // 点亮倒计时时间
        public float EnableLeftTime { get; private set; }


        public MixSkillModel(Data data)
        {
            Id = data.ID;
            Buffs = new List<int>();

            string[] buffArr = StringSplit.GetArray("|", data.GetString("Buffs"));
            for (int i = 0; i < buffArr.Length; i++)
            {
                Buffs.Add(int.Parse(buffArr[i]));
            }
            S = data.GetFloat("S");
            K = data.GetFloat("K");
            F = data.GetFloat("F");
            L = data.GetInt("L");
            EnableLeftTime = data.GetFloat("EnableLeftTime");
        }

        public List<int> GenerateBuffs(int maxCount = 4)
        {
            List<int> buffList = new List<int>();
            if (Buffs.Count <= maxCount)
            {
                foreach (var item in Buffs)
                {
                    buffList.Add(item);
                }
                return buffList;
            }

            int randomTimes = 0;
            int maxRandomTimes = maxCount * 5;

            while (buffList.Count < maxCount)
            {
                int index = RAND.Range(0, Buffs.Count - 1);
                int buffId = Buffs[index];

                // 随机次数未达到上限可以去重
                if (randomTimes < maxRandomTimes)
                {
                    if (!buffList.Contains(buffId))
                    {
                        buffList.Add(buffId);
                    }
                }
                // 到达上限 直接插入
                else
                {
                    buffList.Add(buffId);
                }

                randomTimes++;
            }
            return buffList;
        }
    }
}
