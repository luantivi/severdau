using EnumerateUtility;
using Logger;
using Message.Client.Protocol.CGate;
using Message.Gate.Protocol.GateC;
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
        private void OnResponse_TaskChange(MemoryStream stream)
        {
            MSG_ZGC_TASK_CHANGE msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TASK_CHANGE>(stream);
            if (msg.AddList.Count == 0 && msg.UpdateList.Count == 0 && msg.RemoveList.Count == 0)
            {
                Log.Warn($"client uid {Player.CharInfo.Uid} name {GetAccountName()} task change failed");
                return;
            }
            foreach (var item in msg.AddList)
            {
                Log.Write($"client uid {Player.CharInfo.Uid} name {GetAccountName()} add task {item.Id} taskComplete duraion {(DateTime.Now - taskCompleteTime).Milliseconds}");
            }
            foreach (var item in msg.UpdateList)
            {
                Log.Write($"client uid {Player.CharInfo.Uid} name {GetAccountName()} update task {item.Id} taskComplete duraion {(DateTime.Now - taskCompleteTime).Milliseconds}");
                //if (item.ParamType == (int)TaskType.Collect && inTask)
                //{
                //    Request_TaskComplete();
                //}
            }
            RequestTaskPathFind();
        }

        private void OnResponse_TaskFlyAnswer(MemoryStream stream)
        {
            MSG_ZGC_USE_TASKFLY_ANSWER msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_USE_TASKFLY_ANSWER>(stream);
            if (msg.ErrorCode != 1)
            {
                Log.Warn($"client uid {Player.CharInfo.Uid} name {GetAccountName()} auto pathFinding to taskFly failed: not find zoneNpc");
                return;
            }
            if (msg.HasAnim)
            {             
                Request_TaskFlyDone();
            }
        }

        #region 改名
        private void OnResponse_ChangeName(MemoryStream stream)
        {
            MSG_ZGC_CHANGE_NAME msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHANGE_NAME>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client uid {Player.CharInfo.Uid} name {GetAccountName()} change name failed");
                return;
            }
            if (inTask)
            {
                Request_TaskComplete();
            }
        }
        #endregion

        #region 布阵
        private void OnResponse_UpdateHeroPos(MemoryStream stream)
        {
            MSG_ZGC_UPDATE_HERO_POS_RESULT msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_HERO_POS_RESULT>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client uid {Player.CharInfo.Uid} name {GetAccountName()} update hero pos failed");
                return;
            }
            if (inTask)
            {
                Request_TaskComplete();
            }
        }
        #endregion
       
        #region 任务采集
        private void OnResponse_CollectInteraction(MemoryStream stream)
        {
            MSG_ZGC_INTERACTION msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INTERACTION>(stream);
            if (msg.Message != "Goods_Collect")
            {
                return;
            }
            Reuest_TaskCollect(msg.ZoneNpcId);
            collect = true;
            RequestAutoPathFind();
        }
        #endregion

        #region 委派
        private Dictionary<string, DelegationItem> delegationList = new Dictionary<string, DelegationItem>();

        private void OnResponse_DelegationList(MemoryStream stream)
        {
            MSG_ZGC_DELEGATION_LIST msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DELEGATION_LIST>(stream);
            if (curTask == null)
            {
                return;
            }          
            List<DELEGATION_ITEM> list = msg.Item.Where(x=>x.State == 0).OrderBy(x=>x.Quality).ToList();
            foreach (var item in list)
            {
                RecordDelegationList(item.Id, item.NameId);
            }
            int number = curTask.GetParamIntValue(TaskParamType.NUM);
            for (int i = number-1 ; i < number; i++)//
            {
                RequestDelegateHero(list.FirstOrDefault(), i);
            }         
        }

        private void OnResponse_DelegationHeros(MemoryStream stream)
        {
            MSG_ZGC_DELEGATE_HEROS msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DELEGATE_HEROS>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client uid {Player.CharInfo.Uid} name {GetAccountName()} delegate hero failed");
                return;
            }
            RecordDelegateTime(msg.Item.Id, msg.Item.NameId);
        }

        private void RecordDelegationList(int id, int nameId)
        {
            DelegationItem item = new DelegationItem()
            {
                Id = id,
                NameId = nameId,
                DelegateTime = DateTime.MinValue              
            };
            delegationList.Add(id+"_"+nameId, item);
        }

        private void RecordDelegateTime(int id, int nameId)
        {
            DelegationItem item;
            delegationList.TryGetValue(id + "_" + nameId, out item);
            item.DelegateTime = DateTime.Now;
        }

        private void OnResponse_DelegationRewards(MemoryStream stream)
        {
            MSG_ZGC_DELEGATION_REWARDS msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DELEGATION_REWARDS>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client uid {Player.CharInfo.Uid} name {GetAccountName()} get delegate rewards failed");
                return;
            }          
            if (inTask)
            {
                int num = curTask.GetParamIntValue(TaskParamType.NUM);
                int finishCount = delegationList.Values.Where(x => x.Finished == true).ToList().Count;
                if (finishCount >= num)
                {
                    Request_TaskComplete();
                }                            
            }
        }

        public class DelegationItem
        {
            public int Id { get; set; }
            public int NameId { get; set; }
            public DateTime DelegateTime { get; set; }
            public bool Finished { get; set; }       
        }
        #endregion

        #region 抽卡
        private int drawNum = 0;
        private void OnResponse_DrawHero(MemoryStream stream)
        {
            MSG_ZGC_DRAW_HERO msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DRAW_HERO>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client uid {Player.CharInfo.Uid} name {GetAccountName()} draw hero failed");
                return;
            }
            Log.Info($"client uid {Player.CharInfo.Uid} name {GetAccountName()} draw hero response duration {(DateTime.Now - drawTime).Milliseconds}");
            if (inTask)
            {
                drawNum++;
                int num = curTask.GetParamIntValue(TaskParamType.NUM);
                if (drawNum == num)
                {
                    Request_TaskComplete();
                }
                else
                {
                    RequestDrawHeroCard(false);
                }                               
            }
        }
        #endregion
    }
}
