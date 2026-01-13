using CommonUtility;
using ScriptInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScriptWrapper
{
    public class SoulBoneManager : ISoulBoneManager
    {

        private static Dictionary<int, int> mainValueAndQuality = new Dictionary<int, int>();
        private static Dictionary<int, int> qualityLowLimit = new Dictionary<int, int>();
        static SoulBoneManager()
        {
            int mainValue = 1;
            int quality = 1;
            qualityLowLimit.Add(quality, mainValue);
            for (; mainValue < 5; mainValue++)
            {
                mainValueAndQuality.Add(mainValue, quality);
            }
            quality++;
            qualityLowLimit.Add(quality, mainValue);
            for (; mainValue < 13; mainValue++)
            {
                mainValueAndQuality.Add(mainValue, quality);
            }
            quality++;
            qualityLowLimit.Add(quality, mainValue);
            for (; mainValue < 21; mainValue++)
            {
                mainValueAndQuality.Add(mainValue, quality);
            }
            quality++;
            qualityLowLimit.Add(quality, mainValue);
            for (; mainValue < 29; mainValue++)
            {
                mainValueAndQuality.Add(mainValue, quality);
            }
            quality++;
            qualityLowLimit.Add(quality, mainValue);
            for (; mainValue < 37; mainValue++)
            {
                mainValueAndQuality.Add(mainValue, quality);
            }
            quality++;
            qualityLowLimit.Add(quality, mainValue);
            for (; mainValue < 45; mainValue++)
            {
                mainValueAndQuality.Add(mainValue, quality);
            }
            quality++;
            qualityLowLimit.Add(quality, mainValue);
            for (; mainValue < 53; mainValue++)
            {
                mainValueAndQuality.Add(mainValue, quality);
            }
            quality++;
            qualityLowLimit.Add(quality, mainValue);
            for (; mainValue <=60; mainValue++)
            {
                mainValueAndQuality.Add(mainValue, quality);
            }
        }

        public string GetAddAttr(string input)
        {
            string ans = "";

            string[] addattrtypes = input.Split('|');
            Dictionary<int, int> attr_MainAttr_value = new Dictionary<int, int>();

            int mainattrvalue = int.Parse(addattrtypes[0]);
            int addattrtype1 = int.Parse(addattrtypes[1]);
            int addattrtype2 = int.Parse(addattrtypes[2]);
            int addattrtype3 = int.Parse(addattrtypes[3]);
            attr_MainAttr_value.Add(1, 2);
            attr_MainAttr_value.Add(4, 2);
            attr_MainAttr_value.Add(7, 2);
            attr_MainAttr_value.Add(10, 2);
            attr_MainAttr_value.Add(13, 196000);
            attr_MainAttr_value.Add(16, 3500);
            attr_MainAttr_value.Add(19, 2100);
            attr_MainAttr_value.Add(22, 1192);
            attr_MainAttr_value.Add(25, 1192);
            attr_MainAttr_value.Add(28, 6160);
            attr_MainAttr_value.Add(31, 4365);
            attr_MainAttr_value.Add(34, 1400);
            attr_MainAttr_value.Add(37, 700);
            int a = 0;
            int b = 0;
            int c = 0;
            double x = mainattrvalue;
            if (x <= 22)
            {
                addattrtype1 = 0;
                addattrtype2 = 0;
                addattrtype3 = 0;
            }
            if (23 <= x && x <= 38)
            {
                addattrtype2 = 0;
                addattrtype3 = 0;
            }
            if (39 <= x && x <= 53)
            {
                addattrtype3 = 0;
            }
            if (attr_MainAttr_value.ContainsKey(addattrtype1))
            {
                a = attr_MainAttr_value[addattrtype1];
                int i =(int) ((a / 2) * (x / 60));
                ans += addattrtype1 + ":" + i;
            }
            else
            {
                a = 0;
                ans += a + ":" + 0;
            }

            if (attr_MainAttr_value.ContainsKey(addattrtype2))
            {
                b = attr_MainAttr_value[addattrtype2];
                int i =(int) ((b / 2) * (x / 60));
                ans += "|" + addattrtype2 + ":" + i;
            }
            else
            {
                b = 0;
                ans += "|" + b + ":" + 0;
            }
            if (attr_MainAttr_value.ContainsKey(addattrtype3))
            {
                c = attr_MainAttr_value[addattrtype3];
                int i = 0;
                if (x >= 54)
                {
                    i =(int) ((x - 54) * 3 + c);
                }
                else
                {
                    i = 0;
                }
                ans += "|" + addattrtype3 + ":" + i;
            }
            else
            {
                c = 0;
                ans += "|" + c + ":" + 0;
            }
            return ans;

        }

        public string GetAnimalAndBodyProbability(string input)
        {
            string ans = "";

            string[] animalPositions = input.Split('|');

            string[] animalPostion1 = animalPositions[0].Split(':');
            int animal1 = int.Parse(animalPostion1[0]);
            int pos1 = int.Parse(animalPostion1[1]);

            string[] animalPostion2 = animalPositions[1].Split(':');
            int animal2 = int.Parse(animalPostion1[0]);
            int pos2 = int.Parse(animalPostion1[1]);

            string[] animalPostion3 = animalPositions[2].Split(':');
            int animal3 = int.Parse(animalPostion1[0]);
            int pos3 = int.Parse(animalPostion1[1]);

            string[] animalPostion4 = animalPositions[3].Split(':');
            int animal4 = int.Parse(animalPostion1[0]);
            int pos4 = int.Parse(animalPostion1[1]);

            ans += animal1 + ":" + 2500;
            ans += "|" + animal2 + ":" + 2500;
            ans += "|" + animal3 + ":" + 2500;
            ans += "|" + animal4 + ":" + 2500;
            ans += "|" + pos1 + ":" + 2500;
            ans += "|" + pos2 + ":" + 2500;
            ans += "|" + pos3 + ":" + 2500;
            ans += "|" + pos4 + ":" + 2500;
            return ans;
        }

        public Dictionary<int, int> GetAnimalProbability(List<int> animals)
        {
            Dictionary<int, int> dic = new Dictionary<int, int>();
            foreach(var animal in animals)
            {
                if (!dic.ContainsKey(animal))
                {
                    dic[animal] = 0;
                }
                dic[animal] += 1;
            }

            return dic;
        }

        public string GetMainNatureValue(int[] input)
        {
            string ans = "";

            int attrvalue1 = input[0];

            int attrvalue2 = input[1];

            int attrvalue3 = input[2];

            int attrvalue4 = input[3];

            int attrvalue5 = input[4];

            int attrvalue6 = input[5];

            int attrvalue7 = input[6];

            int attrvalue8 = input[7];

            int attrvalue9 = input[8];

            int attrvalue10 = input[9];

            float x = (attrvalue1 + attrvalue2 + attrvalue3 + attrvalue4) / 4.0f;
            float y = (attrvalue5 + attrvalue6 + attrvalue7 + attrvalue8 + attrvalue9 + attrvalue10) / 6.0f;
            int a = 1;
            double up = 1;
            double down = 1;
            if (y < 0.8 * x)
            {
                up = x;
                down = y;
            }
            if (0.8 * x <= y && y < 0.9 * x)
            {
                up = 1.05 * x;
                down = y;
            }
            if (0.9 * x <= y && y < 1.1 * x)
            {
                up = 1.1 * x;
                down = y;
            }
            if (1.1 * x <= y && y < 1.2 * x)
            {
                up = 1.2 * x;
                down = y;
            }
            if (1.2 * x <= y && y < 1.4 * x)
            {
                up = 1.3 * x;
                down = y;
            }
            if (1.4 * x <= y)
            {
                up = y;
                down = 1.2 * x;
            }
            if (up >= 60)
            {
                up = 60;
            }
            if (down >= 60)
            {
                down = 60;
            }
            if (down <= 1)
            {
                down = 1;
            }
            if (up <= 1)
            {
                up = 1;
            }
            int realup = (int) up;
            int realdown =(int) Math.Ceiling(down);
            if (realup < realdown)
            {
                realdown = (int) up;
            }
            if (realup - realdown == 0)
            {
                a = 10000;
            }
            else
            {
                a = 10000 /(realup - realdown + 1);
            }
            for (int i = realdown; i <= realup; i++)
            {
                if (i == realdown)
                {
                    ans += i + ":" + a;
                }
                else
                {
                    ans += "|" + i + ":" + a;
                }
            }
            if (ans.Equals("") || ans.Equals("0:0") || ans.Split(':')[0].Equals("0"))
            {
                ans = "1:1";
            }
            //ans = "1:1";
            return ans;
        }


        //每一阶品质魂骨的权重
        private int[] soulboneweight = new int[] { 1, 10, 34, 80, 156, 270, 429, 640, 911, 1250, 2160, 3430, 4807, 6892, 9508, 12714, 16570, 21136, 26472, 32637, 43574, 56715, 70411, 88270, 108918 };

        public int GetMainNatureValue2(int[] input)
        {
            int quality = 1;//魂骨品质
            int chance = 0;//进阶概率
            //int value = 0;//熔炼后四维属性值

            int qualityweight = 1;//进阶魂骨品质对应的权重
            //int prequalityweight = 1;//当前魂骨品质对应的权重

            int count = input.Count();//放进熔炼的魂骨的数量
            int countquality = 1;//熔炼魂骨材料的权重之和
            //int qualityweightbottom = 1;//魂骨品质进阶的最低权重，若低于该值则进阶的成功率为0

            //int[] inputper4 = new int[] { 1, 1, 1, 1 };

            //进阶品质以 前4个魂骨的最高品质+1为基准
            for (int i = 0; i < 4; i++)
            {
                if (input[i] > quality)
                {
                    quality = input[i];
                }
            }

            for (int i = 0; i < count; i++)
            {
                int qa;
                qa = input[i];
                countquality += soulboneweight[qa - 1];
            }

            //如果进阶品质小于2，则不存在进阶概率为0的情况
            if (quality >= 2)//取出进阶品质魂骨的权重
            {
                if (quality >= soulboneweight.Length)
                {
                    qualityweight = soulboneweight[quality - 1];
                }
                else
                {
                    qualityweight = soulboneweight[quality];
                }
                //qualityweightbottom = soulboneweight[quality - 1] + soulboneweight[quality - 2];//算出进阶最低权重
            }

            chance = countquality / qualityweight * 100;

            int chancerand = RAND.Range(0, 100);

            if (chancerand <= chance)
            {
                //value在当前quality品质的属性区间内随机取值 （在 SoulBoneAffix.xml 表内）
                return quality+1;
            }
            else {
                //value在 quality 的属性区间内随机取值
                return quality;
            }
        }

        public int GetMainNatureValue3(int[] input,int maxPrefixId)
        {
            List<int> list = new List<int>(input);
            int max = list.Max();
            int min = list.Min();
            int x, y, z;//各自出现的品质
            if (min < max)
            {
                x = max - 1;
                y = max;
                z = max + 1;
            }
            else
            {
                x = max;
                y = max + 1;
                z = max + 2;
            }

            if (z > maxPrefixId)
            {
                z = max;
            }

            if (y > maxPrefixId)
            {
                y = max;
            }

            //
            double v = 0;
            foreach(var temp in input)
            {
                if (temp - x > -2)
                {
                    v += Math.Pow(6, temp - x);
                }
            }
            int qz = (int)(v - 1);
            int qy = Math.Min(4 * qz,55-qz);
            int qx = Math.Max(55 - qz-qy,0);
            int total = qz + qy + qx;
            int ans = RAND.Range(1, total);
            if (ans <= qz)
            {
                return z;
            }
            else if (ans <= qy + qz)
            {
                return y;
            }
            else
            {
                return x;
            }
        }
    }
}

