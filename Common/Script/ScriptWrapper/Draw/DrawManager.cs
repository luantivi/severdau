using CommonUtility;
using Logger;
using ScriptInterfaces;
using ServerModels;
using System;
using System.Collections.Generic;

namespace ScriptWrapper
{
    public class DrawManager : IDrawManager
    {
        public Dictionary<int, int> GetDrawQualityResult(int drawType, int num, bool getBlessing, DrawCounterItem history, 
                                                            Dictionary<int, int> ratioList, int totalRatio, DrawQualityModel drawQuality)
        {
            Dictionary<int, int> result = new Dictionary<int, int>();
            if (num == 1)
            {
                //单次
                if (getBlessing)
                {
                    //满祝福值
                    AddDrawResult(result, drawQuality.MaxBlessingQuality, 1);
                }
                else
                {
                    //祝福值未满随机抽取
                    int quelity = GeDrawQuality(ratioList, totalRatio);
                    if (quelity > 0)
                    {
                        AddDrawResult(result, quelity, 1);
                    }
                }
            }
            else
            {
                int maxQualityCount = 0;
                int minQualityCount = 0;
                //连抽
                for (int i = 0; i < num; i++)
                {
                    
                    if (i == 0)
                    {
                        //if (continuousFirstQuality > 0 && history.Continuous == 0)
                        //{
                        //    //首次必掉品质
                        //    AddDrawResult(result, continuousFirstQuality, 1);
                        //    //增加限制值
                        //    if (continuousFirstQuality <= drawQuality.MaxQuality)
                        //    {
                        //        maxQualityCount++;
                        //    }
                        //    //增加保底值
                        //    if (continuousFirstQuality <= drawQuality.MinQuality)
                        //    {
                        //        minQualityCount++;
                        //    }
                        //    continue;
                        //}
                        //else 
                        if (getBlessing && drawQuality.MaxBlessingQuality > 0)
                        {
                            //满祝福值，先确保一个保底品质
                            AddDrawResult(result, drawQuality.MaxBlessingQuality, 1);
                            //增加限制值
                            if (drawQuality.MaxBlessingQuality <= drawQuality.MaxQuality)
                            {
                                maxQualityCount++;
                            }
                            //增加保底值
                            if (drawQuality.MaxBlessingQuality <= drawQuality.MinQuality)
                            {
                                minQualityCount++;
                            }
                            continue;
                        }
                    }


                    //随机抽取
                    int quelity = GeDrawQuality(ratioList, totalRatio);
                    if (quelity > 0)
                    {
                        //增加限制值
                        if (quelity <= drawQuality.MaxQuality)
                        {
                            maxQualityCount++;

                            if (maxQualityCount > drawQuality.MaxQualityCount)
                            {
                                //限制品质获得数量过多降低品质
                                AddDrawResult(result, drawQuality.MaxQuality + 1, 1);
                            }
                            else
                            {
                                //数量未到上限
                                AddDrawResult(result, quelity, 1);
                            }
                        }
                        else
                        {
                            //非限制品质直接添加
                            AddDrawResult(result, quelity, 1);
                        }

                        //增加保底值
                        if (quelity <= drawQuality.MinQuality)
                        {
                            minQualityCount++;
                        }
                    }
                }

                //确保保底数量
                int needNum = drawQuality.MinQualityCount - minQualityCount;
                if (needNum > 0)
                {
                    for (int i = 0; i < needNum; i++)
                    {
                        ResetNewQuality(drawQuality.MinQuality, result);
                    }
                }
            }
            return result;
        }

        private static void ResetNewQuality(int minQuality, Dictionary<int, int> result)
        {
            //保底数量不足
            for (int i = 1; i < 5; i++)
            {
                int quality = minQuality + i;
                if (result.ContainsKey(quality))
                {
                    if (result[quality] > 1)
                    {
                        result[quality] -= 1;

                        if (result.ContainsKey(minQuality))
                        {
                            result[minQuality] += 1;
                        }
                        else
                        {
                            result[minQuality] = 1;
                        }
                        break;
                    }
                }
            }
        }

        public List<int[]> GetDrawHeroResult(int pcUid, DrawCountHerosModel countHeros, int noSameQuality, bool isSingle, DrawCounterItem history,
                                            Dictionary<int, int> qualityList, Dictionary<int, DrawHeroQualityModel> heroQualityRatioLsit)
        {
            List<int[]> result = new List<int[]>();
            if (isSingle)
            {
                //单次
                //if (firstHeroId > 0 && history.Single == 0)
                if (countHeros != null && countHeros.Ratios.Count > 0)
                {
                    int heroId = GetHeroIdByRatio(countHeros.TotalRatio, countHeros.Ratios);
                    //首次
                    AddDrawResult(result, heroId, 1);

                    if (qualityList.ContainsKey(2))
                    {
                        if (heroId > 0)
                        {
                            int quality = 0;
                            foreach (var item in heroQualityRatioLsit)
                            {
                                if (item.Value.HeroRatioLsit.ContainsKey(heroId))
                                {
                                    //获取当前品质
                                    quality = item.Key;
                                    break;
                                }
                            }
                            if (quality != 2)
                            {
                                qualityList.Clear();
                                qualityList[quality] = 1;
                            }
                        }
                    }
                }
                else
                {
                    AddDrawHeroResult(pcUid, noSameQuality, qualityList, heroQualityRatioLsit, result);
                }
            }
            else
            {
                if (countHeros != null && countHeros.Ratios.Count > 0)
                {
                    int heroId = GetHeroIdByRatio(countHeros.TotalRatio, countHeros.Ratios);
                    if (heroId > 0)
                    {
                        int quality = 0;
                        foreach (var item in heroQualityRatioLsit)
                        {
                            if (item.Value.HeroRatioLsit.ContainsKey(heroId))
                            {
                                //获取当前品质
                                quality = item.Key;
                                break;
                            }
                        }
                        if (quality > 0)
                        {
                            int tempQuality = quality;
                            int count = 0;
                            for (int i = 0; i < 10; i++)
                            {
                                tempQuality += i;
                                if (qualityList.TryGetValue(tempQuality, out count))
                                {
                                    if (count - 1 > 0)
                                    {
                                        qualityList[tempQuality] = count - 1;
                                    }
                                    else
                                    {
                                        qualityList.Remove(tempQuality);
                                    }
                                    AddDrawResult(result, heroId, 1);
                                    break;
                                }
                            }
                            AddDrawHeroResult(pcUid, noSameQuality, qualityList, heroQualityRatioLsit, result);

                            if (quality == 2)
                            {
                                if (qualityList.ContainsKey(quality))
                                {
                                    qualityList[quality] = qualityList[quality] + 1;
                                }
                                else
                                {
                                    qualityList[quality] = 1;
                                }
                            }
                        }
                        else
                        {
                            AddDrawHeroResult(pcUid, noSameQuality, qualityList, heroQualityRatioLsit, result);
                        }
                    }
                    else
                    {
                        //连抽
                        AddDrawHeroResult(pcUid, noSameQuality, qualityList, heroQualityRatioLsit, result);
                    }
                }
                else
                {
                    //连抽
                    AddDrawHeroResult(pcUid, noSameQuality, qualityList, heroQualityRatioLsit, result);
                }
            }
            return result;
        }

        public void GetDrawStarResult(int pcUid, int num, Dictionary<int, int> getStar, List<int> normalStar, List<int> specialStar,
                                        Dictionary<int, int> ratioList, List<int> normalResult, List<int> specialResult)
        {

            //普通星星数
            List<int> newNormalStar = new List<int>(normalStar);
            //获取剩余特殊星星数列表
            List<int> newSpecialStar = GetNewSpecialStars(getStar, specialStar);

            if (num == 1)
            {
                //单次
                GetDrawStarOneResult(pcUid, getStar, ratioList, normalResult, specialResult, newNormalStar, newSpecialStar);
            }
            else
            {
                //连抽
                for (int i = 0; i < num; i++)
                {
                    GetDrawStarOneResult(pcUid, getStar, ratioList, normalResult, specialResult, newNormalStar, newSpecialStar);
                }
            }
        }

        public int GetHeroIdByRatio(int totalRatio, Dictionary<int, int> ratioLsit)
        {
            int heroId = 0;
            if (totalRatio > 0)
            {
                int rand = RAND.Range(1, totalRatio);
                foreach (var heroRatio in ratioLsit)
                {
                    if (rand > heroRatio.Value)
                    {
                        heroId = heroRatio.Key;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            return heroId;
        }

        private void AddDrawHeroResult(int pcUid, int noSameQuality, Dictionary<int, int> qualityList, Dictionary<int, DrawHeroQualityModel> heroQualityRatioLsit, List<int[]> result)
        {
            foreach (var quality in qualityList)
            {
                if (quality.Value > 0)
                {
                    DrawHeroQualityModel heroQuality = GetDrawHeroQuality(heroQualityRatioLsit, quality.Key);
                    if (heroQuality == null)
                    {
                        //没有找到相关品质hero
                        Log.Warn("player {0} AddDrawHeroResult get hero quality not fnd quality {1}", pcUid, quality.Key);
                        continue;
                    }
                    bool checkSameHero = false;
                    if (noSameQuality > 0 && noSameQuality >= quality.Key)
                    {
                        checkSameHero = true;
                    }
                    for (int i = 0; i < quality.Value; i++)
                    {
                        int heroId = GetHeroIdByRatio(heroQuality.TotalRatio, heroQuality.HeroRatioLsit);
                        if (heroId > 0)
                        {
                            if (checkSameHero)
                            {
                                CheckAddNoSameHero(pcUid, result, heroId, heroQuality);
                            }
                            else
                            {
                                AddDrawResult(result, heroId, 1);
                            }
                        }
                        else
                        {
                            //没找到
                            Log.Warn("player {0} AddDrawHeroResult get hero id not fnd quality {1}", pcUid, quality.Key);
                        }
                    }
                }
            }
        }

        private void CheckAddNoSameHero(int pcUid, List<int[]> result, int heroId, DrawHeroQualityModel heroQuality)
        {
            bool isSame = false;
            //检查是否有重复hero
            foreach (var hero in result)
            {
                if (hero[0] == heroId)
                {
                    isSame = true;
                    break;
                }
            }
            if (isSame)
            {
                //相同的hero,继续获取新的
                int newHeroId = GetHeroIdByRatio(heroQuality.TotalRatio, heroQuality.HeroRatioLsit);
                if (newHeroId > 0)
                {
                    CheckAddNoSameHero(pcUid, result, newHeroId, heroQuality);
                }
                else
                {
                    //没找到
                    Log.Warn("player {0} CheckAddNoSameHero get hero id not fnd quality {1}", pcUid, heroQuality.Quality);
                }
            }
            else
            {
                AddDrawResult(result, heroId, 1);
            }
        }

        private DrawHeroQualityModel GetDrawHeroQuality(Dictionary<int, DrawHeroQualityModel> heroQualityRatioLsit, int quality)
        {
            DrawHeroQualityModel heroQuality;
            heroQualityRatioLsit.TryGetValue(quality, out heroQuality);
            return heroQuality;
        }

        private void GetDrawStarOneResult(int pcUid, Dictionary<int, int> getStar, Dictionary<int, int> ratioList, List<int> normalResult,
            List<int> specialResult, List<int> newNormalStar, List<int> newSpecialStar)
        {
            //可以获得特殊星星
            if (newSpecialStar.Count > 0)
            {
                //已经得到星星数
                if (CanGetSpecialStar(ratioList, getStar.Count, specialResult.Count))
                {
                    //获得特殊星星
                    if (!GetSpecialStar(pcUid, specialResult, newSpecialStar))
                    {
                        //获取失败，获取普通星星
                        GetNormalStar(pcUid, normalResult, newNormalStar);
                    }
                }
                else
                {
                    //只能获得普通星星
                    GetNormalStar(pcUid, normalResult, newNormalStar);
                }
            }
            else
            {
                //只能获得普通星星
                GetNormalStar(pcUid, normalResult, newNormalStar);
            }
        }

        private bool GetSpecialStar(int pcUid, List<int> getStar, List<int> specialStar)
        {
            int index = RAND.Range(0, specialStar.Count - 1);
            if (specialStar.Count > index)
            {
                int newStar = specialStar[index];
                if (!getStar.Contains(newStar))
                {
                    getStar.Add(newStar);
                    specialStar.Remove(newStar);
                    return true;
                }
                else
                {
                    //因为重复，所以获得普通星星
                    Log.Warn("player {0} GetDrawStarResult has add special start {1}", pcUid, newStar);
                    return false;
                }
            }
            else
            {
                //因为数组越界，说以获得普通星星
                Log.Warn("player {0} GetDrawStarResult not fnd special Star count is {1}", pcUid, specialStar.Count);
                return false;
            }
        }

        private void GetNormalStar(int pcUid, List<int> result, List<int> normalStar)
        {
            int index = RAND.Range(0, normalStar.Count - 1);
            if (normalStar.Count > index)
            {
                int newStar = normalStar[index];
                if (!result.Contains(newStar))
                {
                    result.Add(newStar);
                    normalStar.Remove(newStar);
                }
                else
                {
                    //因为重复，所以获得普通星星
                    Log.Warn("player {0} GetNormalStar has add start {1}", pcUid, newStar);
                }
            }
            else
            {
                //因为数组越界，说以获得普通星星
                Log.Warn("player {0} GetNormalStar not fnd normalStar count is {1}", pcUid, normalStar.Count);
                result.Add(1);
            }
        }

        private List<int> GetNewSpecialStars(Dictionary<int, int> getStar, List<int> specialStar)
        {
            List<int> newSpecialStar = new List<int>();
            foreach (var star in specialStar)
            {
                if (!getStar.ContainsKey(star))
                {
                    newSpecialStar.Add(star);
                }
            }
            //List<int> removeList = new List<int>();
            //foreach (var star in getStar)
            //{
            //    if (!specialStar.Contains(star))
            //    {
            //        removeList.Add(star);
            //    }
            //}
            //foreach (var star in removeList)
            //{
            //    getStar.Remove(star);
            //}
            return newSpecialStar;
        }

        private bool CanGetSpecialStar(Dictionary<int, int> ratioList, int getCount, int newGetCount)
        {
            int checkCount = getCount + newGetCount;
            if (newGetCount >= 3)
            {
                return false;
            }
            //还可以继续获得
            int totalRatio = 0;//特殊星星概率
            foreach (var kv in ratioList)
            {
                if (checkCount >= kv.Key)
                {
                    totalRatio = kv.Value;
                }
                else
                {
                    break;
                }
            }
            //特殊星星
            if (totalRatio > 0)
            {
                int rand = RAND.Range(1, 10000);
                if (rand <= totalRatio)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

    

        private int GeDrawQuality(Dictionary<int, int> ratioList, int totalRatio)
        {
            int quelity = 0;
            if (totalRatio > 0)
            {
                int rand = RAND.Range(1, totalRatio);
                foreach (var item in ratioList)
                {
                    if (rand > item.Value)
                    {
                        quelity = item.Key;
                    }
                    else
                    {
                        break;
                    }
                }
            }

            return quelity;
        }

        private void AddDrawResult(List<int[]> result, int id, int num)
        {
            result.Add(new int[] { id, num });
        }

        private void AddDrawResult(Dictionary<int, int> result, int quelity, int num)
        {
            if (result.ContainsKey(quelity))
            {
                result[quelity] += num;
            }
            else
            {
                result[quelity] = num;
            }
        }
    }
}
