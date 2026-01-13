using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;

namespace ServerModels
{
    //最终产生的魂骨信息
    public class SoulBoneInfo
    {
        public int PartType;
        public int AnimalType;
        public int PrefixId;

        public SoulBoneNature MainNature = new SoulBoneNature();
        public Dictionary<int, SoulBoneNature> Natures = new Dictionary<int, SoulBoneNature>();
        public List<int> SpecSkills = new List<int>();
    }

    public class SoulBoneNature
    {
        public int NatureType;
        public int Value;
        public int Quality;
    }

    public class Section : IEquatable<Section>
    {
        public int Begin;
        public int End;

        public bool InSection(int value)
        {
            if (value <= End && value >= Begin)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Equals(Section other)
        {
            if (Begin == other.Begin && End == other.End)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public class SoulBoneAnimal
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public JobType Job { get; set; }
    }

    public class SoulBoneSmeltCost
    {
        public int Id { get; set; }
        public int Color { get; set; }
        public int Cost { get; set; }
        public Section Section { get; set; }
    }

    public class SoulBonePrefix
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Section Section { get; set; }
        public int Num { get; set; }
        public int Color { get; set; }
        public string SmeltReward { get; set; }
        public int SpecialNum { get; set; }
        public List<Section> SpecSubTypeRange { get; set; }
    }

    public class SoulBoneSuitPart2
    {
        public int Id { get; set; }
        public int Color { get; set; }
        public int PartCount { get; set; }
        public List<int> NatureTypes = new List<int>();
        public int Percent { get; set; }//放大的10000倍的参数
        public int Animal { get; set; }

        public int Prefix { get; set; }
    }

    public class SoulBoneItemInfo
    {
        public int Id { get; set; }
        public Data data { get; set; }

        public int AnimalType { get; set; }
        public int PartType { get; set; }
        public int Quality { get; set; }
        public string SmeltReward { get; set; }
        public int MainNatureType { get; set; }
        public Section MainNatureSection { get; set; }

        public int AddAttrType1 { get; set; }
        public int AddAttrType2 { get; set; }
        public int AddAttrType3 { get; set; }

        public int TitleLimit { get; set; }

        public int Job { get; set; }
        public bool WearAble { get; set; }

        public Dictionary<int, float> SpecSkills = new Dictionary<int, float>();

        public List<int> SpecMainType = new List<int>();
    }

    public class SoulBoneDrop
    {
        public int ID { get; set; }

        public string Rule { get; set; }

        public SortedDictionary<int, SoulBoneDropPiece> pieces = new SortedDictionary<int, SoulBoneDropPiece>();

        public List<int> SpecList = new List<int>();

        public int TotalProbability { get; set; }

        public bool GenerateInfos()
        {
            string[] temps = Rule.Split('|');
            bool allPass = true;
            int total = 0;
            int count = 1;
            foreach (var item in temps)
            {
                SoulBoneDropPiece temp = new SoulBoneDropPiece();
                string[] info = item.Split(':');
                if (info.Length != 3)
                {
                    allPass = false;
                    break;
                }
                temp.Low = int.Parse(info[0]);
                temp.High = int.Parse(info[1]);
                temp.Probability = int.Parse(info[2]);
                total += temp.Probability;
                pieces.Add(count++, temp);
            }
            TotalProbability = total;
            return allPass;
        }

        public int GetValue()
        {
            int rand = RAND.Range(0, TotalProbability - 1);
            int low = 0;
            foreach (var item in pieces)
            {
                if (rand >= low && rand < (item.Value.Probability + low))
                {
                    return RAND.Range(item.Value.Low, item.Value.High);
                }
                low += item.Value.Probability;
            }
            return 0;
        }

    }

    public class SoulBoneDropPiece
    {
        public int Low { get; set; }
        public int High { get; set; }
        public int Probability { get; set; }
    }

    public class SoulBoneReward
    {
        public string reward = "";
        public int AnimalTotalProb = 0;
        public int PartTotalProb = 0;
        public SortedDictionary<int, int> AnimalProbability = new SortedDictionary<int, int>();
        public SortedDictionary<int, int> PartProbability = new SortedDictionary<int, int>();
        public int MainValueRule = 0;
        public int Num = 1;
        public int Prob = 10000;
        bool startWithJob = false;
        public Dictionary<int, Section> locationSpecSubTypeRange = new Dictionary<int, Section>();

        public SoulBoneReward(string info)
        {
            reward = info;
            if (reward.StartsWith("job"))
            {
                startWithJob = true;
                reward = reward.TrimStart("job:".ToCharArray());
            }
            reward = reward.TrimEnd('@');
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

                MainValueRule = int.Parse(animalPartValue[2]);
                Num = int.Parse(animalPartValue[3]);
                if (animalPartValue.Length > 4)
                {
                    Prob = int.Parse(animalPartValue[4]);
                }
                if (animalPartValue.Length > 5)
                {
                    string specSubTypeRange = animalPartValue[5];
                    string[] specSubTypeRangeProbs = specSubTypeRange.Split('_');
                    foreach (var item in specSubTypeRangeProbs)
                    {
                        string[] temp = item.Split(':');
                        if (temp.Length == 3)
                        {
                            int locationId = int.Parse(temp[0]);
                            int secBegin = int.Parse(temp[1]);
                            int secEnd = int.Parse(temp[2]);
                            locationSpecSubTypeRange.Add(locationId, new Section() { Begin = secBegin, End = secEnd});
                        }
                        else
                        {
                            return false;
                        }
                    }                  
                }
                return true;
            }
            return false;
        }


        public SoulBoneReward(RewardDropItem dropItem)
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

            MainValueRule = dropItem.Id;
            Num = dropItem.Num;
            if (dropItem.Probability > 0)
            {
                Num = NewRAND.Next(dropItem.Num, dropItem.MaxNum);
            }

            if (dropItem.Params.Count > 2)
            {
                string specSubTypeRange = dropItem.Params[2];
                string[] specSubTypeRangeProbs = specSubTypeRange.Split('_');
                foreach (var item in specSubTypeRangeProbs)
                {
                    string[] temp = item.Split('-');
                    if (temp.Length == 3)
                    {
                        int locationId = int.Parse(temp[0]);
                        int secBegin = int.Parse(temp[1]);
                        int secEnd = int.Parse(temp[2]);
                        locationSpecSubTypeRange.Add(locationId, new Section() { Begin = secBegin, End = secEnd });
                    }
                    else
                    {
                        return;
                    }
                }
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
    }
}
