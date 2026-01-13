using CommonUtility;
using DataProperty;
using EnumerateUtility;
using EpPathFinding;
using JumpPointSearch;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace ServerModels
{
    public class MapModel
    {
        public int MapId
        { get; private set; }

        public MapType MapType
        { get; private set; }

        public PvpType PvpType
        { get; private set; }

        public int UniformNum
        { get; private set; }

        public int MaxNum
        { get; private set; }

        public int CrossLevelLimit
        { get; private set; }

        public List<int> CrossMainTaskIdLimits = new List<int>();

        public float BeginPosX
        { get; private set; }

        public float BeginPosY
        { get; private set; }

        public float BeginAngle
        { get; private set; }

        public bool HighPrecision
        { get; private set; }

        public Vec2 BeginPos
        { get; private set; }

        public AOIType AoiType
        { get; private set; }

        public bool IsAutoBattle{ get; private set; }      

        private GeoMapModel geoModel;
        // 地图地理信息
        public int MinX { get { return geoModel.MinX_Big; } }
        public int MaxX { get { return geoModel.MaxX_Big; } }
        public int MinY { get { return geoModel.MinY_Big; } }
        public int MaxY { get { return geoModel.MaxY_Big; } }

        public BaseGrid Grid { get { return geoModel.OldGridSmall; } }
        public BaseGrid GridBig { get { return geoModel.OldGridBig; } }
        public JumpPointParam JpParam { get { return geoModel.OldJpsFinderSmall; } }
        public JumpPointParam JpParamBig { get { return geoModel.OldJpsFinderBig; } }

        public JpsPathFinder JpsPathFinder { get { return geoModel.NewJpsFinderSmall; } }
        public JpsPathFinder JpsPathFinderBig { get { return geoModel.NewJpsFinderBig; } }

        public Data Data{ get; private set; }

        public MapModel(Data data, GeoMapModel geoModel)
        {
            Data = data;
            MapId = data.ID;
            MapType = (MapType)(data.GetInt("MapType"));
            PvpType = (PvpType)(data.GetInt("PvpType"));
            UniformNum = data.GetInt("UniformNum");
            MaxNum = data.GetInt("MaxNum");

            BeginPosX = data.GetFloat("BeginPosX");
            BeginPosY = data.GetFloat("BeginPosY");
            BeginPos = new Vec2(BeginPosX, BeginPosY);
            BeginAngle = data.GetFloat("BeginAngle");
            HighPrecision = data.GetBoolean("HighPrecision");
            AoiType = (AOIType)(data.GetInt("AOIType"));
            IsAutoBattle = data.GetBoolean("IsAutoBattle");
            CrossLevelLimit = data.GetInt("CrossLevelLimit");
            string taskIds = data.GetString("CrossMainTaskIdLimit");
            string[] taskList = StringSplit.GetArray("|", taskIds);
            foreach (var task in taskList)
            {
                int taskId = int.Parse(task);
                CrossMainTaskIdLimits.Add(taskId);
            }
            this.geoModel = geoModel;
        }

        public bool IsDungeon()
        {
            return MapType != MapType.Map;
        }

        public bool IsTeamDungeon()
        {
            return MapType == MapType.TeamDungeon || MapType == MapType.HuntingTeamDevil || MapType == MapType.IntegralBoss || MapType == MapType.HuntingActivityTeam;
        }

        public bool CanSkipBattle() => MapType == MapType.Arena || 
                                       MapType == MapType.CrossBattle || 
                                       MapType == MapType.SecretArea || 
                                       MapType == MapType.CampDefense ||
                                       MapType == MapType.CrossBoss ||
                                       MapType == MapType.CrossBossSite ||
                                       MapType == MapType.IslandChallenge ||
                                       MapType == MapType.PushFigure ||
                                       MapType == MapType.CrossChallenge ||
                                       MapType == MapType.SpaceTimeTower;

        public bool IsArena()
        {
            return MapType != MapType.Arena;
        }

        public void DebugSetPvP(PvpType type)
        {
            PvpType = type;///////debug用,不要随意用
        }

        public long TestJps(int startX, int startY, int endX, int endY, int maxCount, string type)
        {
            Stopwatch watcher = new Stopwatch();

            switch(type)
            {
                case "old jps":
                    watcher.Start();
                    for (int i = 0; i < maxCount; i++)
                    {
                        GridPos start = new GridPos(startX, startY);
                        GridPos end = new GridPos(endX, endY);
                        JpParam.Reset(start, end);
                        JumpPointFinder.FindPath(JpParam);
                    }
                    watcher.Stop();
                    //Console.WriteLine($"old jps time {(after - before).TotalMilliseconds}");
                    break;

                case "old jps big":
                    watcher.Start();
                    for (int i = 0; i < maxCount; i++)
                    {
                        GridPos start = new GridPos(startX, startY);
                        GridPos end = new GridPos(endX, endY);
                        JpParamBig.Reset(start, end);
                        JumpPointFinder.FindPath(JpParamBig);
                    }
                    watcher.Stop();
                    //Console.WriteLine($"old jps big time {(after - before).TotalMilliseconds}");
                    break;

                case "new jps":
                    watcher.Start();
                    for (int i = 0; i < maxCount; i++)
                    {
                        KeyValuePair<int, int> start2 = new KeyValuePair<int, int>(startX, startY);
                        KeyValuePair<int, int> end2 = new KeyValuePair<int, int>(endX, endY);
                        JpsPathFinder.FindPath(start2, end2,false);
                    }
                    watcher.Stop();
                    break;

                case "new jps big":
                    watcher.Start();
                    for (int i = 0; i < maxCount; i++)
                    {
                        KeyValuePair<int, int> start2 = new KeyValuePair<int, int>(startX, startY);
                        KeyValuePair<int, int> end2 = new KeyValuePair<int, int>(endX, endY);
                        JpsPathFinderBig.FindPath(start2, end2, false);
                    }
                    watcher.Stop();
                    //Console.WriteLine($"new jps time {(after - before).TotalMilliseconds}");
                    break;
                case "jps raycast":
                    watcher.Start();
                    for (int i = 0; i < maxCount; i++)
                    {
                        KeyValuePair<int, int> start2 = new KeyValuePair<int, int>(startX, startY);
                        KeyValuePair<int, int> end2 = new KeyValuePair<int, int>(endX, endY);
                        JpsPathFinder.FindPath(start2, end2,true);
                    }
                    watcher.Stop();
                    break;
                case "jps big raycast":
                    watcher.Start();
                    for (int i = 0; i < maxCount; i++)
                    {
                        KeyValuePair<int, int> start2 = new KeyValuePair<int, int>(startX, startY);
                        KeyValuePair<int, int> end2 = new KeyValuePair<int, int>(endX, endY);
                        JpsPathFinderBig.FindPath(start2, end2, true);
                    }
                    watcher.Stop();
                    break;
                default:
                    break;
            }
            return watcher.ElapsedMilliseconds;
        }

        public void RandomTestJps(int count, out long oldJpsTime, out long newJpsTime)
        {
            oldJpsTime = newJpsTime = 0;
            //if(testWalkableList == null || testWalkableList.Count < 100)
            //{
            //    return;
            //}
            //for(int i=0; i<count; i++)
            //{
            //    int index = RAND.Range(0, (testWalkableList.Count - 1) / 2);
            //    KeyValuePair<int, int> start = testWalkableList[index];
            //    index = RAND.Range((testWalkableList.Count - 1) / 2, testWalkableList.Count - 1);
            //    KeyValuePair<int, int> end = testWalkableList[index];

            //    oldJpsTime += TestJps(start.Key, start.Value, end.Key, end.Value, 1, "old jps big");
            //    newJpsTime += TestJps(start.Key, start.Value, end.Key, end.Value, 1, "new jps big");
            //}
        }

        public bool CheckStrictPosInMap(Vec2 vec)
        {
            //
            bool ans = true;
            ans &= geoModel.GetWalkbleAt((int)vec.X, (int)vec.Y);
            ans &= geoModel.GetWalkbleAt((int)(vec.X+0.5), (int)vec.Y);
            ans &= geoModel.GetWalkbleAt((int)vec.X, (int)(vec.Y+0.5));
            ans &= geoModel.GetWalkbleAt((int)(vec.X + 0.5), (int)(vec.Y + 0.5));
            return ans;
        }
        public bool CheckNoneStrictPosInMap(Vec2 vec)
        {
            bool ans = false;
            ans |= geoModel.GetWalkbleAt((int)vec.X, (int)vec.Y);
            ans |= geoModel.GetWalkbleAt((int)(vec.X + 0.5), (int)vec.Y);
            ans |= geoModel.GetWalkbleAt((int)vec.X, (int)(vec.Y + 0.5));
            ans |= geoModel.GetWalkbleAt((int)(vec.X + 0.5), (int)(vec.Y + 0.5));
            return ans;
        }
    }
}
