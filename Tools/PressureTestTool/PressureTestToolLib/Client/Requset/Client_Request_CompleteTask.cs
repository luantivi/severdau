using EnumerateUtility;
using Logger;
using Message.Client.Protocol.CGate;
using Message.Gate.Protocol.GateC;
using ModelLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    public partial class Client
    {
        private int finishedIndex = 0;
        private DateTime lastPathFinding = DateTime.Now;
        private bool flag = false;
        private bool inTask = false;
        TaskItem curTask = null;
        private bool needFly = false;
        //private int curTaskId { get; set; }
        //private int curNpcId { get; set; }
        private bool inDungeon = false;
        private bool replace = false;
        private bool collect = false;
        private int sendCount = 0;
        private int curSecretId = 80001;//初始秘境副本id
        private PushFigureItem curPushFigure = Constant.inst.PushFigureList[1];//初始推图     
        private bool isLoading = false;  

        public void CompleteTask(int taskId, int zoneNpcId)
        {
            MSG_CG_TASK_COMPLETE msg = new MSG_CG_TASK_COMPLETE()
            {
                TaskId = taskId,
                ZoneNpcId = zoneNpcId
            };
            Net.Send(msg);
        }

        public void DoTaskContinously1()
        {
            if (Player.CharInfo == null)
            {
                return;
            }
            inTask = true;

            curTask = Constant.inst.TaskList[finishedIndex];
            if (curTask == null)
            {
                return;
            }
            //curTaskId = curTask.TaskId;
            //curNpcId = curTask.CompleteNpcId;
            if ((DateTime.Now - lastPathFinding).TotalSeconds < 10 && DateTime.Now != lastPathFinding)
            {
                return;
            }
            //支线未处理
            if (curTask.CompleteNpcId == 0)
            {
                return;
            }
            if (!flag)
            {
                MSG_CG_AUTOPATHFINDING msg = new MSG_CG_AUTOPATHFINDING()
                {
                    TargetId = curTask.CompleteNpcId,
                    TargetType = 5//taskNpc
                };
                Net.Send(msg);
                lastPathFinding = DateTime.Now;
                flag = true;
            }
            else
            {
                FinishTask();
            }
        }

        public void DoTaskContinously()
        {
            if (Player.CharInfo == null)
            {
                return;
            }
            inTask = true;
            RequestTaskPathFind();
        }

        private void RequestTaskPathFind()
        {
            curTask = Constant.inst.TaskList[finishedIndex + 1];
            if (curTask == null)
            {
                return;
            }
            //
            if (curTask.CompleteNpcId == 0)
            {
                return;
            }
            RequestAutoPathFind();
        }

        private void RequestAutoPathFind()
        {
            MSG_CG_AUTOPATHFINDING msg = new MSG_CG_AUTOPATHFINDING()
            {
                TargetId = curTask.DoTaskNpcId > 0 ? curTask.DoTaskNpcId : curTask.CompleteNpcId,
                TargetType = curTask.TargetType
            };
            Net.Send(msg);
        }

        private void Request_TaskFlyDone()
        {
            needFly = true;
            MSG_CG_TASKFLY_FLY_DONE msg = new MSG_CG_TASKFLY_FLY_DONE();
            Net.Send(msg);
        }

        private void Request_TaskFlyPathFinding()
        {
            MSG_CG_TASKFLY_STARTPATHFINDING msg = new MSG_CG_TASKFLY_STARTPATHFINDING();
            Net.Send(msg);
            needFly = false;
        }

        private void Request_PathFinding()
        {
            if (needFly)
            {
                Request_TaskFlyPathFinding();
            }
            else
            {
                RequestAutoPathFind();
            }
        }

        private void FinishTask()
        {
            TaskType type = (TaskType)curTask.ProgType;
            switch (type)
            {
                case TaskType.HeroAwaken:
                    HeroAwaken(191);
                    return;
                case TaskType.UseConsumable:
                    int subType = curTask.GetParamIntValue(TaskParamType.SUB_TYPE);
                    switch (subType)
                    {
                        case 15:
                            Request_UseItem(101);
                            break;
                        default:
                            break;
                    }
                    return;
                case TaskType.CompleteOneDungeon:
                    //if (!CheckQuitDungeon())
                    //{
                    //    return;
                    //}
                    //if (inDungeon)
                    //{
                    //    Request_TaskComplete();
                    //    inDungeon = false;
                    //    return;
                    //}
                    int dungeonId = curTask.GetParamIntValue(TaskParamType.DUNGEON);
                    CreateDungeon(dungeonId);
                    //inDungeon = true;
                    return;
                case TaskType.ChangeName:
                    Request_ChangeName();
                    return;
                case TaskType.HeroEquipCount:
                    int num = curTask.GetParamIntValue(TaskParamType.NUM);
                    Request_UpdateHeroPos(num);
                    return;
                case TaskType.CompleteDungeonTypes:
                    List<int> dungeonTypes = curTask.GetParamIntList(TaskParamType.DUNGEON_TYPES);
                    int dungeonType = dungeonTypes.FirstOrDefault();
                    List<int> dungeonList = Constant.inst.MapList[dungeonType];
                    CreateDungeon(dungeonList.FirstOrDefault());
                    return;
                case TaskType.Collect:
                    if (sendCount == 0)
                    {
                        int goodsId = curTask.GetParamIntValue(TaskParamType.GOODS);
                        MSG_CG_AUTOPATHFINDING msg = new MSG_CG_AUTOPATHFINDING()
                        {
                            TargetId = goodsId,
                            TargetType = 3//goods
                        };
                        sendCount++;
                        Net.Send(msg);
                        return;
                    }
                    if (collect)
                    {
                        collect = false;
                        sendCount = 0;
                        Request_TaskComplete();
                    }
                    return;
                case TaskType.SoulRingAbsorb:
                    Request_SoulRingAbsorb(191, 1, 111025);
                    return;
                case TaskType.EquipSoulRingForYear:
                    //num value
                    int number = curTask.GetParamIntValue(TaskParamType.NUM);
                    //int year = curTask.GetParamIntValue(TaskParamType.VALUE);
                    switch (number)
                    {
                        case 1:
                            Request_SoulRingAbsorb(192, 1, 111056);
                            break;
                        case 5:
                            Log.Info($"client uid {Player.CharInfo.Uid} name {GetAccountName()} mainTask progress {curTask.TaskId} response");
                            return;
                            //Request_SoulRingAbsorb(191, 2, 111006);
                            break;
                        case 7:
                            Request_SoulRingAbsorb(192, 2, 111001);//
                            break;
                        default:
                            break;
                    }
                    //Request_TaskComplete();
                    return;
                case TaskType.EquipEquipment:
                    Request_Equipment(25);
                    return;
                case TaskType.SecretAreaStage:
                    CreateDungeon(curSecretId);
                    return;
                case TaskType.PushFigureComplete:
                    if (curPushFigure.DungeonId == 0)
                    {
                        RequestPushFigureFinishTask(curPushFigure.Id);
                    }
                    else
                    {
                        CreateDungeon(curPushFigure.DungeonId);
                    }
                    return;
                case TaskType.DelegationFinish:
                    RequestDelegationList();
                    return;
                case TaskType.DrawHeroCardContinuous:
                    RequestDrawHeroCard(false);
                    return;
                case TaskType.ItemResolve:
                    RequestItemResolve();
                    return;
                case TaskType.CompleteDungeons:
                    int dType = curTask.GetParamIntValue(TaskParamType.TYPE);
                    List<int> dList = Constant.inst.MapList[dType];
                    CreateDungeon(dList.FirstOrDefault());
                    return;
                case TaskType.Handin:
                    curTask.GetParamIntValue(TaskParamType.CONSUMABLE);
                    return;
                case TaskType.ActivityLevel:
                    return;
                default:
                    break;
            }
            Request_TaskComplete();
        }

        private DateTime taskCompleteTime;
        private void Request_TaskComplete()
        {
            MSG_CG_TASK_COMPLETE msg = new MSG_CG_TASK_COMPLETE()
            {
                TaskId = curTask.TaskId,
                ZoneNpcId = curTask.CompleteNpcId
            };
            Net.Send(msg);
            taskCompleteTime = DateTime.Now;
            Logger.Log.Write($"client uid {Player.CharInfo.Uid} name {GetAccountName()} complete task {curTask.TaskId}");
            if (curTask.Id > finishedIndex)
            {
                finishedIndex++;
            }
        }

        private bool CheckIsDungeon(int mapId)
        {
            List<int> dungeons;
            if (Constant.inst.MapList.TryGetValue(1, out dungeons) && dungeons.Contains(mapId))
            {
                return false;
            }
            return true;
        }

        # region 改名
        public void Request_ChangeName()
        {
            MSG_CG_CHANGE_NAME msg = new MSG_CG_CHANGE_NAME();
            msg.Name = Player.AccountName + "DL";
            Net.Send(msg);
        }
        #endregion

        #region 布阵
        public void Request_UpdateHeroPos(int num)
        {
            MSG_CG_UPDATE_HERO_POS msg = new MSG_CG_UPDATE_HERO_POS();
            int heroId = 0;
            int pos = 0;
            switch (num)
            {
                case 2:
                    heroId = 192;
                    pos = 0;
                    break;
                case 3:
                    heroId = 60;
                    pos = 1;
                    break;
                default:
                    break;
            }            
            MSG_CG_HERO_POS heroPos = new MSG_CG_HERO_POS()
            {
                HeroId = heroId,
                PosId = pos
            };
            msg.HeroPos.Add(heroPos);
            Net.Send(msg);
        }
        #endregion

        #region 任务采集
        private void Reuest_TaskCollect(int goodsId)
        {
            MSG_CG_TASK_COLLECT msg = new MSG_CG_TASK_COLLECT();
            msg.ZoneGoodsId = goodsId;
            Net.Send(msg);
        }
        #endregion

        #region 委派
        private void RequestDelegationList()
        {
            MSG_CG_DELEGATION_LIST msg = new MSG_CG_DELEGATION_LIST();
            Net.Send(msg);
        }

        private void RequestDelegateHero(DELEGATION_ITEM item, int i)
        {
            MSG_CG_DELEGATE_HEROS msg = new MSG_CG_DELEGATE_HEROS()
            {
                Id = item.Id,
                NameId = item.NameId,
            };
            int heroId = 24 + i;//特殊处理，前提得有这些英雄           
            msg.HeroIds.Add(heroId);
            Net.Send(msg);
        }

        private void RequestDelegationRewards(int id, int name)
        {
            MSG_CG_DELEGATION_REWARDS msg = new MSG_CG_DELEGATION_REWARDS();
            msg.Id = id;
            msg.NameId = name;
            Net.Send(msg);
        }
        #endregion

        #region 抽卡
        private DateTime drawTime;
        public void RequestDrawHeroCard(bool isSingle)
        {
            if (Player.CharInfo == null)
            {
                return;
            }
            MSG_CG_DRAW_HERO msg = new MSG_CG_DRAW_HERO()
            {
                DrawType = 1,
                IsFree = false,
                IsItem = false,
                IsSingle = isSingle
            };
            Net.Send(msg);
            drawTime = DateTime.Now;
            Log.Info($"client uid {Player.CharInfo.Uid} name {GetAccountName()} request draw hero");
        }
        #endregion

        #region 分解
        private int resolveCount = 0;
        private void RequestItemResolve()
        {           
            int itemId = 0;
            switch (resolveCount)
            {
                case 0:
                    itemId = 111017;
                    break;
                case 1:
                    itemId = 111064;
                    break;
                default:
                    break;
            }
            Dictionary<ulong, Item> dic;
            itemList.TryGetValue(itemId, out dic);
            Item item = dic.Values.FirstOrDefault();
            if (item != null)
            {
                MSG_CG_ITEM_RESOLVE msg = new MSG_CG_ITEM_RESOLVE()
                {
                    MainType = 31,
                    UidHigh = item.UidHigh,
                    UidLow = item.UidLow,
                    Num = 1
                };
                Net.Send(msg);
            }
        }
        #endregion
    }
}
