using CommonUtility;
using DataProperty;
using Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class PetEggModel
    {
        public int Id { get; private set; }
        //public int Quality { get; private set; }
        private string petTypeRule { get; set; }
        private string aptitudeRule { get; set; }
        public int HatchTime { get; private set; }

        private string[] breakLevelSection;

        private int totalRatio { get; set; }
        private Dictionary<int, int[]> aptitudePool;

        public PetEggModel(Data data)
        {
            Id = data.ID;
            //Quality = data.GetInt("Quality");
            petTypeRule = data.GetString("PetTypeRule");
            aptitudeRule = data.GetString("AptitudeRule");
            HatchTime = data.GetInt("HatchTime");
            breakLevelSection = StringSplit.GetArray(":", data.GetString("InitBreakLevel"));
            aptitudePool = new Dictionary<int, int[]>();
            InitAptitudePool();
        }

        public int GeneratePetId()
        {
            string[] petIds = StringSplit.GetArray("|", petTypeRule);
            if (petIds.Length > 1)//1101|1102 几种固定魂兽随机
            {
               int index = NewRAND.Next(0, petIds.Length-1);
                return int.Parse(petIds[index]);
            }
            else if(petIds.Length == 1)
            {
                string temp = petIds[0];
                string[] petIds2 = StringSplit.GetArray(":", temp);
                if (petIds2.Length > 1) //1101:1103 范围内魂兽随机
                {
                    int minPetId = int.Parse(petIds2[0]);
                    int maxPetId = int.Parse(petIds2[1]);
                    int petId = NewRAND.Next(minPetId, maxPetId);
                    return petId;
                }
                //1102 固定魂兽
                return int.Parse(petIds2[0]);
            }
            return 0;
        } 

        public void InitAptitudePool()
        {
            //0-0:100|1-20:1000|21-30:2000|100-100:1 资质范围：概率区间
            string[] aptitudeStrArr = StringSplit.GetArray("|", aptitudeRule);       
            string[] unitAptitude;//0-0:100
            string[] beforeAptitude;//0-0

            if (aptitudeStrArr.Length > 1)
            {
                foreach (string item in aptitudeStrArr)
                {
                    unitAptitude = StringSplit.GetArray(":", item);
                    if (unitAptitude.Length != 2)
                    {
                        Log.Warn($"init pet egg xml aptitude param error");
                    }
                    beforeAptitude = StringSplit.GetArray("-", unitAptitude[0]);
                    int[] aptitudeArr = new int[2];
                    if (beforeAptitude.Length != 2)
                    {
                        Log.Warn($"init pet egg xml aptitude param2 error");
                    }
                    aptitudeArr[0] = int.Parse(beforeAptitude[0]);
                    aptitudeArr[1] = int.Parse(beforeAptitude[1]);

                    int ratio = int.Parse(unitAptitude[1]);
                    totalRatio += ratio;

                    aptitudePool.Add(totalRatio, aptitudeArr);
                }
            }
            else if(aptitudeStrArr.Length == 1)//80 固定资质
            {
                int aptitude = int.Parse(aptitudeStrArr[0]);
                int[] aptitudeArr = new int[2];
                aptitudeArr[0] = aptitude;
                aptitudeArr[1] = aptitude;
                aptitudePool.Add(10000, aptitudeArr);
            }
        }

        public int GenerateAptitude()
        {
            if (aptitudePool.Count == 1)
            {
                int[] fixedAptitude = aptitudePool.Values.First();
                return fixedAptitude[0];
            }
            else
            {
                int randomNum = NewRAND.Next(1, totalRatio);
                int[] aptitudeRange = new int[2];
                int cur = 0;
                foreach (var kv in aptitudePool)//------------------
                {
                    if (randomNum > cur && randomNum <= kv.Key)
                    {
                        aptitudeRange = kv.Value;
                        break;
                    }
                    cur = kv.Key;
                }
                if (aptitudeRange.Length > 0)
                {
                    int aptitude = NewRAND.Next(aptitudeRange[0], aptitudeRange[1]);
                    return aptitude;
                }
                return 0;
            }
        }

        public int GenerateInitBreakLevel()
        {
            if (breakLevelSection.Length == 1)
            {
                return int.Parse(breakLevelSection[0]);
            }
            else if (breakLevelSection.Length > 1)
            {
                int breakLevel = NewRAND.Next(int.Parse(breakLevelSection[0]), int.Parse(breakLevelSection[1]));
                return breakLevel;
            }
            return 1;
        }
    }
}
