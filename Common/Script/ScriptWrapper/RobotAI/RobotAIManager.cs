using CommonUtility;
using EnumerateUtility;
using ScriptInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScriptWrapper
{
    public class RobotAIManager : IRobotAIManager
    {
        private List<float> growParam = new List<float>() { 1, 1.01f, 1.03f, 1.06f, 1.1f, 1.15f, 1.21f, 1.28f, 1.36f, 1.45f, 1.55f, 1.66f, 1.78f, 1.91f, 2.05f };//等级系数

        private class CentrePointsList
        {
            public float PosX { get; set; }

            public float PosY { get; set; }

            public int Count { get; set; }
        }

        public int GetActionDamage(int bhId, int level)
        {
            int Damage = 0;

            return Damage;
        }
        public Vec2 GetHpPosition(Vec2 targetPos, List<PositionParam> paramList)
        {
            List<Vec2> centrePositionList = new List<Vec2>();
            Vec2 centrePosition = new Vec2(0, 0);

            float x1 = targetPos.x;
            float y1 = targetPos.y;

            float x2 = 0;
            float y2 = 0;
            //int job = 0;//4-主角,3-T,2-射手,1-战士
            //float hpP = 0;

            float x = 0;
            float y = 0;

            float centreX = 0;
            float centreY = 0;

            int lastCount = 0;
            int count = 0;

            double rangeSq = 0;

            if (paramList.Count() == 0)//若没有其他受伤目标，则直接返回主要目标的坐标
            {
                return targetPos;
            }

            //for (int i = 0; i < paramList.Count; i++)
            //{
            //    PositionParam item = paramList[i];
            //    x = item.Pos.x;
            //    y = item.Pos.y;
            //    job = 0;
            //    hpP = 1;

            //    rangeSq = Math.Pow(x - x1, 2) + Math.Pow(y - y1, 2);

            //    if (rangeSq > 16)//回复技能半径为2，直径为4，4^2=16
            //    {
            //        item.Valid = false;//剔除距离过远的目标
            //    }
            //    else
            //    {
            //        switch (item.Job)//筛选第二优先的目标
            //        {
            //            case JobType.Tank:
            //                if (job < 3)
            //                {
            //                    x2 = item.Pos.x;
            //                    y2 = item.Pos.y;
            //                    job = 3;
            //                    hpP = item.HpPercent;
            //                }
            //                else if (job == 3 && item.HpPercent < hpP)
            //                {
            //                    x2 = item.Pos.x;
            //                    y2 = item.Pos.y;
            //                    job = 3;
            //                    hpP = item.HpPercent;
            //                }
            //                break;
            //            case JobType.Archer:
            //                if (job < 2)
            //                {
            //                    x2 = item.Pos.x;
            //                    y2 = item.Pos.y;
            //                    job = 2;
            //                    hpP = item.HpPercent;
            //                }
            //                else if (job == 2 && item.HpPercent < hpP)
            //                {
            //                    x2 = item.Pos.x;
            //                    y2 = item.Pos.y;
            //                    job = 2;
            //                    hpP = item.HpPercent;
            //                }
            //                break;
            //            case JobType.Warrior:
            //                if (job < 1)
            //                {
            //                    x2 = item.Pos.x;
            //                    y2 = item.Pos.y;
            //                    job = 1;
            //                    hpP = item.HpPercent;
            //                }
            //                else if (job == 1 && item.HpPercent < hpP)
            //                {
            //                    x2 = item.Pos.x;
            //                    y2 = item.Pos.y;
            //                    job = 1;
            //                    hpP = item.HpPercent;
            //                }
            //                break;
            //            case JobType.Assassin:
            //            case JobType.Priest:
            //            case JobType.Trigger:
            //            case JobType.None:
            //            case JobType.All:
            //            default:
            //                break;
            //        }
            //    }
            //}

            List<CentrePointsList> centrePoints = new List<CentrePointsList>();
            Vec2 point = targetPos;
            foreach (var item in paramList)//记录每个中点能包含目标的个数
            {
                if (!item.Valid)
                {
                    continue;
                }

                lastCount = count;
                count = 0;

                x = item.Pos.x;
                y = item.Pos.y;

                centreX = (x + x1) / 2;
                centreY = (y + y1) / 2;
                //rangeSq = Math.Pow(x2 - centreX, 2) + Math.Pow(y2 - centreY, 2);

                //if (rangeSq > 4)//若不包含第二优先的目标，则剔除
                //{
                //    continue;
                //}

                foreach (var positiong in paramList)
                {
                    if (!positiong.Valid)
                    {
                        continue;
                    }
                    x2 = positiong.Pos.x;
                    y2 = positiong.Pos.y;

                    rangeSq = Math.Pow(x2 - centreX, 2) + Math.Pow(y2 - centreY, 2);

                    if (rangeSq <= 4)
                    {
                        count += 1;
                    }
                }

                if (count < lastCount)//paramList按距离target的距离由近到远排序，当count小于lastCount时，认为后续点套住的单位数量都没之前多，跳出循环
                {
                    return point;
                }

                point = item.Pos;
            }


            return point;
        }

        //public Vec2 GetEnemyAttackPosition(Vec2 targetPos, List<PositionParam> paramList)
        //{
        //    List<Vec2> centrePositionList = new List<Vec2>();
        //    Vec2 centrePosition = new Vec2(0, 0);

        //    float x1 = 0;
        //    float y1 = 0;

        //    float x2 = 0;
        //    float y2 = 0;

        //    float x = 0;
        //    float y = 0;

        //    float pcx = -7.66f;
        //    float pcy = -24.74f;

        //    float centreX = 0;
        //    float centreY = 0;

        //    int count = 0;

        //    double rangeSq = 0;
        //    double rangePcSq = 0;

        //    List<CentrePointsList> centrePoints = new List<CentrePointsList>();
        //    CentrePointsList point = new CentrePointsList();

        //    for (int i = 0; i < paramList.Count; i++)
        //    {
        //        PositionParam item = paramList[i];
        //        x1 = item.Pos.x;
        //        y1 = item.Pos.y;
        //        //job = 0;
        //        for (int j = 0; j < paramList.Count - i; j++)
        //        {
        //            PositionParam item2 = paramList[i + j];
        //            x2 = item2.Pos.x;
        //            y2 = item2.Pos.y;

        //            centreX = (x1 + x2) / 2;
        //            centreY = (y1 + y2) / 2;

        //            count = 0;

        //            foreach (var item3 in paramList)
        //            {
        //                x = item3.Pos.x;
        //                y = item3.Pos.y;

        //                rangeSq = Math.Pow(x - centreX, 2) + Math.Pow(y - centreY, 2);
        //                rangePcSq = Math.Pow(pcx - centreX, 2) + Math.Pow(pcy - centreY, 2);

        //                if (rangeSq <= 20 && rangePcSq > 21)//主角不在技能作用范围内
        //                {
        //                    count += 1;

        //                    point.PosX = centreX;
        //                    point.PosY = centreY;
        //                    point.Count = count;

        //                    centrePoints.Add(point);
        //                }
        //            }
        //        }
        //    }

        //    Vec2 turePos = new Vec2(-6.58f, -17.79f);

        //    count = 0;

        //    if (centrePoints.Count() > 0)
        //    {
        //        foreach (var item in centrePoints)//包含目标最多的点为施法的坐标
        //        {
        //            if (item.Count > count)
        //            {
        //                turePos.x = item.PosX;
        //                turePos.y = item.PosY;
        //                count = item.Count;
        //            }
        //        }
        //    }

        //    return turePos;
        //}

        public Vec2 GetHeroAttackPosition(Vec2 targetPos, List<PositionParam> paramList)
        {
            List<Vec2> centrePositionList = new List<Vec2>();
            Vec2 centrePosition = new Vec2(0, 0);

            float x1 = targetPos.x;
            float y1 = targetPos.y;

            float x2 = 0;
            float y2 = 0;

            float x = 0;
            float y = 0;

            //float pcx = -4.3f;
            //float pcy = -3.7f;

            float centreX = 0;
            float centreY = 0;

            int lastCount = 0;
            int count = 0;

            double rangeSq = 0;
            //double rangePcSq = 0;

            List<CentrePointsList> centrePoints = new List<CentrePointsList>();
            Vec2 point = targetPos;

            //for (int i = 0; i < paramList.Count; i++)
            //{
            ////PositionParam item = paramList[i];
            //x1 = item.Pos.x;
            //y1 = item.Pos.y;
            //job = 0;
            for (int i = 0; i < paramList.Count; i++)
            {
                PositionParam item2 = paramList[i];
                x2 = item2.Pos.x;
                y2 = item2.Pos.y;

                centreX = (x1 + x2) / 2;
                centreY = (y1 + y2) / 2;

                lastCount = count;
                count = 0;

                foreach (var item3 in paramList)
                {
                    x = item3.Pos.x;
                    y = item3.Pos.y;

                    rangeSq = Math.Pow(x - centreX, 2) + Math.Pow(y - centreY, 2);

                    if (rangeSq <= 20)
                    {
                        count += 1;
                    }
                }

                if (count < lastCount)//paramList按距离target的距离由近到远排序，当count小于lastCount时，认为后续点套住的单位数量都没之前多，跳出循环
                {
                    return point;
                }

                point = item2.Pos;

            }
            //}
            return targetPos;
        }

        public List<float> RLevelParam = new List<float>() { 3, 4.09f, 5.18f, 6.27f, 7.36f, 8.45f, 9.55f, 10.64f, 11.73f, 12.82f, 13.91f, 15 };//R卡等级系数
        public List<float> SRLevelParam = new List<float>() { 5, 6.25f, 7.5f, 8.75f, 10f, 11.25f, 12.5f, 13.75f, 15f };//SR卡等级系数
        public List<float> SSRLevelParam = new List<float>() { 6, 8.6f, 10.2f, 11.8f, 13.4f, 15f };//SSR卡等级系数
        public float GetCommonQualityLevel(int qualityLevel, string quality)
        {
            float result = qualityLevel;
            switch (quality)
            {
                case CommonConst.CARD_QUALITY_RARE:
                    //result = qualityLevel + 3;
                    result = RLevelParam[qualityLevel - 1];
                    break;
                case CommonConst.CARD_QUALITY_EPIC:
                    //result = qualityLevel + 6;
                    result = SRLevelParam[qualityLevel - 1];
                    break;
                case CommonConst.CARD_QUALITY_LEGENDARY:
                    //result = qualityLevel + 9;
                    result = SSRLevelParam[qualityLevel - 1];
                    break;
                case CommonConst.CARD_QUALITY_COMMON:
                default:
                    result = qualityLevel;
                    break;
            }
            return result;
        }

        public List<int> RLevelParam1 = new List<int>() { 1, 1, 1, 2, 3, 4, 5, 6, 6, 7, 8, 9, 10, 11, 12 };//R卡等级系数
        public List<int> SRLevelParam1 = new List<int>() { 1, 1, 1, 1, 1, 2, 2, 3, 4, 5, 6, 6, 7, 8, 9 };//R卡等级系数
        public List<int> SSRLevelParam1 = new List<int>() { 1, 1, 1, 1, 1, 1, 1, 1, 2, 3, 3, 4, 5, 5, 6 };//R卡等级系数

        public int GetQualityLevel(int commonLevel, string quality)
        {
            int result = commonLevel;
            switch (quality)
            {
                case CommonConst.CARD_QUALITY_RARE:
                    //result = Math.Max(1, commonLevel - 3);
                    result = RLevelParam1[commonLevel - 1];
                    break;
                case CommonConst.CARD_QUALITY_EPIC:
                    //result = Math.Max(1, commonLevel - 6);
                    result = SRLevelParam1[commonLevel - 1];
                    break;
                case CommonConst.CARD_QUALITY_LEGENDARY:
                    //result = Math.Max(1, commonLevel - 9);
                    result = SSRLevelParam1[commonLevel - 1];
                    break;
                case CommonConst.CARD_QUALITY_COMMON:
                default:
                    result = Math.Max(1, commonLevel);
                    break;
            }
            return result;
        }

        public int GetAddLevel()
        {
            int rand = NewRAND.Next(0, 10);
            if (rand < 8)
            {
                return 1;
            }
            else
            {
                return 0;
            }
            ////如果包含平均等级可以
            //level += NewRAND.Next(0, 1);
        }
    }
}
