using DataProperty;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using CommonUtility;

namespace ServerModels
{
    public class Slot
    {
        public int Part { get; set; }
        public ulong EquipmentUid { get; set; }
        public ulong JewelUid { get; set; }
        public uint Injection { get; set; }
        public int EquipLevel { get; set; }

        public HashSet<int> GenerateInjections()
        {
            HashSet<int> set = new HashSet<int>();
            for(int i = 0; i < 13; i++)
            {
                if((Injection & 1 << i) > 0)
                {
                    set.Add(i + 1);
                }
            }
            return set;
        }

        public void CloneFrome(Slot srcSlot)
        {
            Part = srcSlot.Part;
            //EquipmentUid = srcSlot.EquipmentUid;
            JewelUid = srcSlot.JewelUid;
            Injection = srcSlot.Injection;
            EquipLevel = srcSlot.EquipLevel;
        }
    }

    public class EquipmentModel
    {
        public int ID { get; set; }
        public int Part { get; set; }
        public int Suit { get; set; }
        public bool IsEnchant { get; set; }

        public Dictionary<NatureType, long> BaseNatureDic = new Dictionary<NatureType, long>();

        public Data Data { get; set; }

        public int Job;
        public int Grade;
        public int Color;
        public int Star;
        public int Score;
        public Dictionary<NatureType, long> GetNatureDic()
        {
            return BaseNatureDic;
        }
    }

    public class EquipUpgradeModel
    {
        public int Id { get; set; }
        public int UpgradeLevel { get; set; }
        public int RollBackLevel { get; set; }
        public int DestroyLimit { get; set; }
        public int CostGold { get; set; }
        public int BaseRate { get; set; }
        public int SlotCount { get; set; }

        public string Cost { get; set; }

        public int CostId { get; set; }
        public int CostCount { get; set; }
        public string SuccessCost { get; set; }

        public int LingshiId { get; set; }
        public int LingshiCount { get; set; }

        public int StrengthRatio { get; set; }


        public void Generate()
        {
            string[] temp = Cost.Split(':');
            CostId = int.Parse(temp[0]);
            CostCount = int.Parse(temp[1]);

            if (!string.IsNullOrWhiteSpace(SuccessCost))
            {
                temp = SuccessCost.Split(':');
                LingshiId = int.Parse(temp[0]);
                LingshiCount = int.Parse(temp[1]);
            }

        }
    }

    public class EquipInjectionModel
    {
        public int Id { get; set; }
        public int Part { get; set; }
        public int NatureType { get; set; }

        //public int NatureValue { get; set; }
        public int LevelLimit { get; set; }

        public int Slot { get; set; }
    }

    public class ItemXuanyuModel
    {
        public int Id { get; set; }
        public int Percent { get; set; }
        public int Level { get; set; }

        public Dictionary<NatureType, long> NatureList = new Dictionary<NatureType, long>();
    }

    public class EquipmentReward
    {
        public string reward = "";
        public int AnimalTotalProb = 0;
        public int PartTotalProb = 0;
        public int GradeTotalProb = 0;
        public SortedDictionary<int, int> AnimalProbability = new SortedDictionary<int, int>();
        public SortedDictionary<int, int> PartProbability = new SortedDictionary<int, int>();
        public SortedDictionary<int, int> GradeProbability = new SortedDictionary<int, int>();
        public int Num = 1;
        public int Prob = 10000;
        bool startWithJob = false;

        public EquipmentReward(string info)
        {
            reward = info;
            if (reward.StartsWith("job"))
            {
                startWithJob = true;
                reward = reward.TrimStart("job:".ToCharArray());
            }
            reward = reward.TrimEnd("Equipment".ToCharArray());
        }

        public bool GenerateInfo()
        {
            string[] animalPartValue = reward.Split('-');
            if (animalPartValue.Length >= 4)
            {
                string animals = animalPartValue[0];
                string[] animalProbs = animals.Split('_');
                int aniProbTotal = 0;
                foreach (var item in animalProbs)
                {
                    string[] temp = item.Split(':');
                    if (temp.Length == 2)
                    {
                        int animal = int.Parse(temp[0]);
                        int prob = int.Parse(temp[1]);
                        aniProbTotal += prob;
                        AnimalProbability.Add(animal, prob);
                    }
                    else
                    {
                        return false;
                    }
                }
                AnimalTotalProb = aniProbTotal;

                string parts = animalPartValue[1];
                string[] partProbs = parts.Split('_');
                int partProbTotal = 0;
                foreach (var item in partProbs)
                {
                    string[] temp = item.Split(':');
                    if (temp.Length == 2)
                    {
                        int part = int.Parse(temp[0]);
                        int prob = int.Parse(temp[1]);
                        partProbTotal += prob;
                        PartProbability.Add(part, prob);
                    }
                    else
                    {
                        return false;
                    }
                }
                PartTotalProb = partProbTotal;

                string grades = animalPartValue[2];
                string[] gradeProbs = parts.Split('_');
                int gradeProbTotal = 0;
                foreach (var item in gradeProbs)
                {
                    string[] temp = item.Split(':');
                    if (temp.Length == 2)
                    {
                        int grade = int.Parse(temp[0]);
                        int prob = int.Parse(temp[1]);
                        gradeProbTotal += prob;
                        GradeProbability.Add(grade, prob);
                    }
                    else
                    {
                        return false;
                    }
                }
                GradeTotalProb = gradeProbTotal;

                Num = int.Parse(animalPartValue[3]);
                if (animalPartValue.Length > 4)
                {
                    Prob = int.Parse(animalPartValue[4]);
                }
                return true;
            }
            return false;
        }

        public EquipmentReward(RewardDropItem dropItem)
        {
            if (dropItem.Params.Count > 0)
            {
                string animals = dropItem.Params[0];
                string[] animalProbs = animals.Split('_');
                int aniProbTotal = 0;
                foreach (var item in animalProbs)
                {
                    string[] temp = item.Split('-');
                    if (temp.Length == 2)
                    {
                        int animal = int.Parse(temp[0]);
                        int prob = int.Parse(temp[1]);
                        aniProbTotal += prob;
                        AnimalProbability.Add(animal, prob);
                    }
                    else
                    {
                        return;
                    }
                }
                AnimalTotalProb = aniProbTotal;
            }
            if (dropItem.Params.Count > 1)
            {
                string parts = dropItem.Params[1];
                string[] partProbs = parts.Split('_');
                int partProbTotal = 0;
                foreach (var item in partProbs)
                {
                    string[] temp = item.Split('-');
                    if (temp.Length == 2)
                    {
                        int part = int.Parse(temp[0]);
                        int prob = int.Parse(temp[1]);
                        partProbTotal += prob;
                        PartProbability.Add(part, prob);
                    }
                    else
                    {
                        return;
                    }
                }
                PartTotalProb = partProbTotal;
            }
            if (dropItem.Params.Count > 2)
            {
                string grades = dropItem.Params[2];
                string[] gradeProbs = grades.Split('_');
                int gradeProbTotal = 0;
                foreach (var item in gradeProbs)
                {
                    string[] temp = item.Split('-');
                    if (temp.Length == 2)
                    {
                        int grade = int.Parse(temp[0]);
                        int prob = int.Parse(temp[1]);
                        gradeProbTotal += prob;
                        GradeProbability.Add(grade, prob);
                    }
                    else
                    {
                        return;
                    }
                }
                GradeTotalProb = gradeProbTotal;
            }

            Num = dropItem.Num;
            if (dropItem.Probability > 0)
            {
                Num = NewRAND.Next(dropItem.Num, dropItem.MaxNum);
            }
        }

        public int GetAnimal(int job = 0)
        {
            if (job > 0 && startWithJob)
            {
                return job;
            }
            int rand = RAND.Range(0, AnimalTotalProb - 1);
            int low = 0;
            foreach (var item in AnimalProbability)
            {
                if (rand >= low && rand < (item.Value + low))
                {
                    return item.Key;
                }
                low += item.Value;
            }
            return 0;
        }

        public int GetPart()
        {
            int rand = RAND.Range(0, PartTotalProb - 1);
            int low = 0;
            foreach (var item in PartProbability)
            {
                if (rand >= low && rand < (item.Value + low))
                {
                    return item.Key;
                }
                low += item.Value;
            }
            return 0;
        }

        public int GetGrade()
        {
            int rand = RAND.Range(0, GradeTotalProb - 1);
            int low = 0;
            foreach (var item in GradeProbability)
            {
                if (rand >= low && rand < (item.Value + low))
                {
                    return item.Key;
                }
                low += item.Value;
            }
            return 0;
        }
    }

    public class EquipAdvanceModel : ItemForgeModel
    {

        public bool OneKeyAdvance { get; }
        public int OneKeyAdvanceCostNum { get; }
        public  int CostEquipId { get; }

        public EquipAdvanceModel(Data data)
        {
            Id = data.ID;
            Type = data.GetInt("Type");
            Product = data.GetInt("Product");
            Num = data.GetInt("Num");
            CostMeterial = StringSplit.GetKVPairs(data.GetString("Material"));
            OneKeyAdvance = data.GetBoolean("OneKeyAdvance");
            OneKeyAdvanceCostNum = data.GetInt("OneKeyAdvanceCostNum");
            CostEquipId = data.GetInt("CostEquipId");
            Data = data;
        }
    }

    public class XuanyuAdvanceModel
    {
        public int Id => Data.ID;
        public ItemBasicInfo CostItem { get; }
        public int Weight { get; }

        public Data Data { get; }

        public Dictionary<int, int> XuanyuWeight { get; }

        public XuanyuAdvanceModel(Data data)
        {
            Data = data;
            CostItem = ItemBasicInfo.Parse(data.GetString("CostItem"));
            XuanyuWeight = data.GetString("ProduceWeight").GetKVPairs();
            Weight = XuanyuWeight.Values.Sum();
        }

        public int RandomOne()
        {
            int ratio = RAND.Range(0, Weight - 1);
            foreach (var kv in XuanyuWeight)
            {
                if (ratio <= kv.Value) return kv.Key;
                ratio -= kv.Value;
            }

            return 0;
        }
    }

    public class EquipmentSuitModel
    {
        public int Id => Data.ID;
        public int SpecialEffect2 { get; }
        public int SpecialEffect4 { get; }
        public Data Data { get; }

        public EquipmentSuitModel(Data data)
        {
            Data = data;
            SpecialEffect2 = data.GetInt("SpecialEffect2");
            SpecialEffect4 = data.GetInt("SpecialEffect4");
        }
    }

    public class EquipmentSuitEnchantItemModel
    {
        public int Id => Data.ID;
        public int JobType { get; }
        public List<int> PartList{ get; }
        public int Weight { get; }
        public Dictionary<int, int> SuitWeight { get; }
        public Data Data { get; }

        public EquipmentSuitEnchantItemModel(Data data)
        {
            Data = data;
            JobType = data.GetInt("JobType");
            PartList = data.GetString("Part").ToList('|');

            SuitWeight = new Dictionary<int, int>();
            var weight = data.GetString("SuitWeight").GetKVPairs();
            foreach (var kv in weight)
            {
                Weight += kv.Value;
                SuitWeight[kv.Key] = kv.Value;
            }

        }

    }
}
