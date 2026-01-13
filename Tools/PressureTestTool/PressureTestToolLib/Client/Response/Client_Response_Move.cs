using EnumerateUtility;
using Logger;
using Message.Gate.Protocol.GateC;
using ModelLibrary;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    public partial class Client
    {
        List<int> taskReqList = new List<int>();//防止相邻任务寻路终点过近重复请求
        private void OnResponse_CharacterStop(MemoryStream stream)
        {
            MSG_GC_BROADCAST_LIST msg = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_BROADCAST_LIST>(stream);
            //if (Player.CharInfo == null)
            //{
            //    return;
            //}   
            foreach (var item in msg.List)
            {
                if (item.Move != null && Player != null && Player.InstanceId == item.Move.InstanceId && !inTask)//
                {
                    Log.Info($"client name {GetAccountName()} move response duration {(DateTime.Now - LastMoveRequest).Milliseconds}");
                }
                if (item.Stop == null || !CheckArrived(item.Stop.PoxX, item.Stop.PoxY) || Player.CharInfo.InstanceId != item.Stop.InstanceId)//MSG_ZGC_CHARACTER_STOP//MSG_GC_BROADCAST_INFO
                {
                    //Log.Warn($"client uid {Player.CharInfo.Uid} name {GetAccountName()} character stop failed");
                    continue;
                }          
                if (!taskReqList.Contains(curTask.TaskId))
                {
                    taskReqList.Add(curTask.TaskId);
                    FinishTask();
                }
                else if(curTask.GetParamIntValue(TaskParamType.GOODS) > 0)
                {
                    FinishTask();
                }              
                break;
            }
        }

        private bool CheckArrived(float posX, float posY)
        {
            ZoneNpcItem npc;
            if (curTask == null)
            {
                return false;
            }
            int npcId = curTask.CompleteNpcId;
            if (curTask.DoTaskNpcId > 0)
            {
                npcId = curTask.DoTaskNpcId;
            }
            Constant.inst.NpcList.TryGetValue(npcId, out npc);
            if (npc == null)
            {
                return false;
            }
            return (npc.PosX >= posX - 11) && (npc.PosX <= posX + 11) && (npc.PosY >= posY - 11) && (npc.PosY <= posY + 11);
        }

        private void OnResponse_Chat(MemoryStream stream)
        {
            MSG_ZGC_CHAT_BROADCAST msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAT_BROADCAST>(stream);
            if (msg.Words.Count > 0 && Player.CharInfo != null)
            {
                foreach (var word in msg.Words)
                {
                    if (word.PcInfo.PcUid == Player.CharInfo.Uid)
                    {
                        Log.Info($"client uid {Player.CharInfo.Uid} name {GetAccountName()} chat response duration {(DateTime.Now - chatTime).Milliseconds}");
                    }
                }               
            }
        }
    }
}
