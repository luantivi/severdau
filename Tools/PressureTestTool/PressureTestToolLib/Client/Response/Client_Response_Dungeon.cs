using Message.Gate.Protocol.GateC;
using System.IO;
using Logger;
using ModelLibrary;
using EnumerateUtility;
using System;

namespace PressureTestToolLib
{
    public partial class Client
    {
        private int nextDungeonId = 0;
        private bool onQuit = false;
        private bool waitFinish = false;

        private void OnResponse_CreateDungeon(MemoryStream stream)
        {
            MSG_ZGC_CREATE_DUGEON msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CREATE_DUGEON>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client {GetAccountName()} create dungeon fail, error code {msg.Result}");
                return;
            }
            Log.Info($"client {GetAccountName()} create dungeon success, duration {(DateTime.Now - dungeonTime).Milliseconds}");         
        }

        private void OnResponse_DungeonReward(MemoryStream stream)
        {
            MSG_ZGC_DUNGEON_REWARD msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_REWARD>(stream);
            if (msg.Result != 3)
            {
                Log.Warn($"client {GetAccountName()} dungeon reward fail, error code {msg.Result}");
                return;
            }
            //记录打过的副本类型次数
            RecordDungeonTypeCount(msg.DungeonId);

            SecretAreaItem sDungeon;          
            if (Constant.inst.SecretAreaList.TryGetValue(msg.DungeonId, out sDungeon))
            {
                int num = curTask.GetParamIntValue(TaskParamType.NUM);
                if (sDungeon.Level < num)
                {
                    curSecretId = sDungeon.NextDungeon;
                    RecordNextDungeonId(curSecretId);
                    //CreateDungeon(curSecretId);
                    //return;
                }
            }
            else if(curPushFigure.DungeonId == msg.DungeonId)
            {
                int id = curTask.GetParamIntValue(TaskParamType.ID);
                curPushFigure = Constant.inst.PushFigureList[curPushFigure.NextId];
                if (curPushFigure.Id <= id)
                {                  
                    if (curPushFigure.DungeonId == 0)
                    {
                        waitFinish = true;
                        RequestLeaveDungeon();
                        RequestPushFigureFinishTask(curPushFigure.Id);
                        return;
                    }
                    RecordNextDungeonId(curPushFigure.DungeonId);
                    //CreateDungeon(curPushFigure.DungeonId);
                    //return;
                }
                else
                {
                    nextDungeonId = 0;
                }    
            }
            else
            {
                nextDungeonId = 0;
            }

            RequestLeaveDungeon();                   
        }

        private void RecordNextDungeonId(int dungeonId)
        {
            nextDungeonId = dungeonId;
        }

        private void OnResponse_PushFigureFinishTask(MemoryStream stream)
        {
            MSG_ZGC_PUSHFIGURE_FINISHTASK msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PUSHFIGURE_FINISHTASK>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client {GetAccountName()} PushFigureFinishTask fail, error code {msg.Result}");
                return;
            }
            waitFinish = false;
            int id = curTask.GetParamIntValue(TaskParamType.ID);         
            if (curPushFigure.Id < id)
            {
                curPushFigure = Constant.inst.PushFigureList[curPushFigure.NextId];
                //RecordNextDungeonId(curPushFigure.DungeonId);
                CreateDungeon(curPushFigure.DungeonId);
            }
            else
            {
                curPushFigure = Constant.inst.PushFigureList[curPushFigure.NextId];
                if (inTask)
                {
                    Request_TaskComplete();
                }
            }
        }

        private void RecordDungeonTypeCount(int dungeonId)
        {
            //Constant.inst.MapList[dungeonType];
        }
    }
}
