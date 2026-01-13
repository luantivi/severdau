using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System.Collections.Generic;

namespace ServerModels
{
    public class DungeonModel
    {
        public int Id { get; private set; }
        public int MinLevel { get; private set; }
        public int Type { get; private set; }
        public int SonType { get; private set; }
        public DungeonDifficulty Difficulty { get; private set; }
        public int MaxLevel { get; private set; }
        public bool CampLimit { get; private set; }//是否有阵营限制
        public bool TeamLimit { get; private set; }//是否允许组队
        public int TeamMemberLimitMin { get; private set; }//组队人数下限
        public int TeamMemberLimitMax { get; private set; }//组队人数上限
        public int ChapterLimit { get; private set; }//组队任务章节限制
        
        public int ReadyTime { get;  private set; }
        public int CloseTime { get; private set; }
        public int StopTime { get; private set; }
        public int AlarmTime { get; private set; } //警告时间
        public int Power { get; private set; } //消耗时空力
        public int HeroExp { get; private set; } //消耗时空力

        #region 站位
        public Vec2 CenterPoint { get; private set; }//计算站位时的中心点
        public Vec2 FirstPoint { get; private set; }//第一个主角的点，其他按顺时针90度，逆时针90,180度为顺序配点

        public SortedDictionary<int, Vec2> PlayerPos = new SortedDictionary<int, Vec2>();

        public Vec2 HeroPoint1 { get; private set; }//第一个主角的伙伴配点，其他玩家按玩家位置对应
        public Vec2 HeroPoint2 { get; private set; }
        public Vec2 HeroPoint3 { get; private set; }

        public SortedDictionary<int, SortedDictionary<int, Vec2>> HeroPos = new SortedDictionary<int, SortedDictionary<int, Vec2>>();

        public int MixSkillPolicy { get; private set; }

        public int Contribution { get; private set; }
        #endregion

        public List<int> Triggers
        { get; private set; }

        /// <summary>
        /// 剧情副本使用，离开当前副本到目标副本所在位置
        /// </summary>
        public Vec2 DesPos { get; private set; }

        public List<Vec2> BeginPosList;

        public Data Data { get; private set; }


        public DungeonModel(Data data)
        {
            this.Data = data;
            BindData();
        }


        private void BindData()
        {
            Data data = this.Data;
            this.Id = data.ID;
            Type = data.GetInt("Type"); 
            SonType = data.GetInt("SonType");
            Difficulty = (DungeonDifficulty)data.GetInt("Difficulty");
            MinLevel = data.GetInt("MinLevel");
            MaxLevel = data.GetInt("MaxLevel");
            TeamLimit = data.GetBoolean("TeamLimit");
            CampLimit = data.GetBoolean("CampLimit");
            TeamMemberLimitMin = data.GetInt("TeamMemberLimitMin");
            TeamMemberLimitMax = data.GetInt("TeamMemberLimitMax");
            ReadyTime = data.GetInt("ReadyTime");
            CloseTime = data.GetInt("CloseTime");
            StopTime = data.GetInt("StopTime");
            AlarmTime = data.GetInt("AlarmTime");
            Power = data.GetInt("Power");
            HeroExp = data.GetInt("HeroExp");
            ChapterLimit = data.GetInt("ChapterLimit");

            Triggers = new List<int>();
            string[] triggerArr = data.GetString("Triggers").Split('|');
            foreach (var item in triggerArr)
            {
                if (string.IsNullOrEmpty(item))
                {
                    continue;
                }
                Triggers.Add(int.Parse(item));
            }

            BeginPosList = new List<Vec2>();
            string[] posArr = data.GetString("BeginPos").Split('|');
            foreach(var item in posArr)
            {
                if (string.IsNullOrEmpty(item))
                {
                    continue;
                }
                BeginPosList.Add(new Vec2(item));
            }

            //角色出生点
            CenterPoint = new Vec2(data.GetString("CenterPoint"));
            FirstPoint = new Vec2(data.GetString("FirstPoint"));
            PlayerPos[1] = FirstPoint;
            PlayerPos[3] = CenterPoint + (FirstPoint-CenterPoint).GetCounterclockwiseOrthogonalVec2s();
            PlayerPos[2] = CenterPoint * 2 - PlayerPos[3];
            PlayerPos[4] = CenterPoint * 2 - PlayerPos[1];

            //SortedDictionary<int, Vec2> dic1 = new SortedDictionary<int, Vec2>();
            //dic1[1] = PlayerPos[1];
            //HeroPoint1 = new Vec2(data.GetString("HeroPoint1"));
            //dic1[2] = HeroPoint1;
            //HeroPoint2 = new Vec2(data.GetString("HeroPoint2"));
            //dic1[3] = HeroPoint2;
            //HeroPoint3 = new Vec2(data.GetString("HeroPoint3"));
            //dic1[4] = HeroPoint3;
            //HeroPos[1] = dic1;
            //for(int i = 2; i < 5; i++)
            //{
            //    SortedDictionary<int, Vec2> dic = new SortedDictionary<int, Vec2>();
            //    HeroPos[i] = dic;
            //}
            //HeroPos[2][1] = PlayerPos[2];
            //HeroPos[3][1] = PlayerPos[3];
            //HeroPos[4][1] = PlayerPos[4];
            ////不要试图合并，两个是不同的东西
            //for (int i = 2; i < 5; i++)
            //{
            //    HeroPos[3][i] = CenterPoint + (HeroPos[1][i] - CenterPoint).GetCounterclockwiseOrthogonalVec2s();
            //    HeroPos[2][i] = CenterPoint * 2 - HeroPos[3][i];
            //    HeroPos[4][i] = CenterPoint * 2 - HeroPos[1][i];
            //}

            MixSkillPolicy = data.GetInt("MixSkillPolicy");

            string desPos = data.GetString("DesPoint");
            if (!string.IsNullOrEmpty(desPos))
            {
                DesPos = new Vec2(desPos);
            }

            Contribution = data.GetInt("Contribution");
        }



        public Vec2 GetPosition4Count(int nowCount, Vec2 vec)
        {
            switch (nowCount)
            {
                case 1:
                    return PlayerPos[1] + vec;
                case 2:
                    return PlayerPos[2] + vec.GetClockwiseOrthogonalVec2s();
                case 3:
                    return PlayerPos[4] - vec;
                case 4:
                    return PlayerPos[3] + vec.GetCounterclockwiseOrthogonalVec2s();
                default:
                    return PlayerPos[1] + vec;
            }
        }


        //public Vec2 GetPosition4Count(int nowCount,Vec2 vec)
        //{
        //    if (nowCount == 1)
        //    {
        //        return PlayerPos[1] + vec;
        //    }
        //    else if (nowCount == 2)
        //    {
        //        return PlayerPos[2] + vec.GetClockwiseOrthogonalVec2s();
        //    }
        //    else if (nowCount == 3)
        //    {
        //        return PlayerPos[3] + vec.GetCounterclockwiseOrthogonalVec2s();
        //    }
        //    else
        //    {
        //        return PlayerPos[4] - vec;
        //    }
        //}

        public bool CheckLevelLimit(int level)
        {
            return level >= MinLevel;
        }

        public bool CheckMemberCountLimit(int count)
        {
            return TeamMemberLimitMin <= count && count <= TeamMemberLimitMax;
        }

        public bool NeedCheck()
        {
            return Type != (int)MapType.NoCheckSingleDungeon;
        }

        public bool IsHuntingHelpDungeon()
        {
            switch ((MapType)Type)
            {
                case MapType.HuntingDeficute:
                case MapType.HuntingTeamDevil:
                case MapType.HuntingActivityTeam:
                    return true;
                default:
                    return false;
            }
        }
    }
}
