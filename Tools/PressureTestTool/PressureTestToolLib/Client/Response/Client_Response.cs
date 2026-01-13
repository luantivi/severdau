using Logger;
using Message.Barrack.Protocol.BarrackC;
using Message.Gate.Protocol.GateC;
using Message.IdGenerator;
using System.IO;

namespace PressureTestToolLib
{
    public partial class Client
    {
        private void BindResponse()
        {
            Net.AddResponser(Id<MSG_GC_HEARTBEAT>.Value, OnResponse_HeartBeat);
            Net.AddResponser(Id<MSG_GC_TIME_SYNC>.Value, OnResponse_TimeSync);

            //login
            Net.AddResponser(Id<MSG_BC_LOGIN_SERVERS>.Value, OnResponse_MSG_BC_LOGIN_SERVERS);
            Net.AddResponser(Id<MSG_BC_USER_LOGIN>.Value, OnResponse_MSG_BC_USER_LOGIN);
            Net.AddResponser(Id<MSG_GC_CHARACTER_LIST>.Value, OnResponse_MSG_GC_CHARACTER_LIST);
            Net.AddResponser(Id<MSG_GC_ENTER_WORLD>.Value, OnResponse_MSG_GC_ENTER_WORLD);
            Net.AddResponser(Id<MSG_GC_ENTER_ZONE>.Value, OnResponse_MSG_GC_ENTER_ZONE);
            Net.AddResponser(Id<MSG_GC_CREATE_CHARACTER>.Value, OnResponse_MSG_GC_CREATE_CHARACTER);
            Net.AddResponser(Id<MSG_GC_LOGIN_RESULT>.Value, OnResponse_MSG_GC_LOGIN_RESULT);
            Net.AddResponser(Id<MSG_GC_NEED_CREATECHAR>.Value, OnResponse_MSG_GC_NEED_CREATECHAR);

            //加密
            Net.AddResponser(Id<MSG_GC_BLOWFISHKEY>.Value, OnResponse_MSG_GC_BLOWFISHKEY);

            //scene
            //Net.AddResponser(Id<MSG_GC_BROADCAST_LIST>.Value, OnResponse_BroadCastList);
            Net.AddResponser(Id<MSG_GC_CHARACTER_ENTER_LIST>.Value, OnResponse_CharacterEnterList);

            //副本
            Net.AddResponser(Id<MSG_ZGC_CREATE_DUGEON>.Value, OnResponse_CreateDungeon);
            Net.AddResponser(Id<MSG_ZGC_GET_ARENA_CHALLENGERS>.Value, OnResponse_GetArenaChallengers);
            Net.AddResponser(Id<MSG_ZGC_ARENA_CHALLENGER_HERO_INFO>.Value, OnResponse_GetArenaHeroInfo);
            Net.AddResponser(Id<MSG_ZGC_DUNGEON_REWARD>.Value, OnResponse_DungeonReward);

            //角色养成
            Net.AddResponser(Id<MSG_ZGC_HERO_LEVEL_UP>.Value, OnResponse_HeroLevelUp);
            Net.AddResponser(Id<MSG_ZGC_HERO_AWAKEN>.Value, OnResponse_HeroAwaken);
            Net.AddResponser(Id<MSG_ZGC_ABSORB_SOULRING>.Value, OnResponse_AbsorbSoulRing);
            Net.AddResponser(Id<MSG_ZGC_ABSORB_FINISH>.Value, OnResponse_AbsorbFinish);
            Net.AddResponser(Id<MSG_ZGC_EQUIP_EQUIPMENT_RESULT>.Value, OnResponse_EquipEquipment);

            //模拟充值
            Net.AddResponser(Id<MSG_ZGC_RECHARGE_GIFT>.Value, OnResponse_RechatgeGift);

            //任务
            Net.AddResponser(Id<MSG_ZGC_TASK_CHANGE>.Value, OnResponse_TaskChange);
            Net.AddResponser(Id<MSG_ZGC_USE_TASKFLY_ANSWER>.Value, OnResponse_TaskFlyAnswer);
            Net.AddResponser(Id<MSG_ZGC_CHANGE_NAME>.Value, OnResponse_ChangeName);
            Net.AddResponser(Id<MSG_ZGC_UPDATE_HERO_POS_RESULT>.Value, OnResponse_UpdateHeroPos);
            Net.AddResponser(Id<MSG_ZGC_INTERACTION>.Value, OnResponse_CollectInteraction);
            Net.AddResponser(Id<MSG_ZGC_DELEGATION_LIST>.Value, OnResponse_DelegationList);
            Net.AddResponser(Id<MSG_ZGC_DELEGATE_HEROS>.Value, OnResponse_DelegationHeros);
            Net.AddResponser(Id<MSG_ZGC_DELEGATION_REWARDS>.Value, OnResponse_DelegationRewards);
            Net.AddResponser(Id<MSG_ZGC_PUSHFIGURE_FINISHTASK>.Value, OnResponse_PushFigureFinishTask);

            //抽卡
            Net.AddResponser(Id<MSG_ZGC_DRAW_HERO>.Value, OnResponse_DrawHero);

            //好友
            Net.AddResponser(Id<MSG_ZGC_FRIEND_SEARCH>.Value, OnResponse_SearchFriend);
            Net.AddResponser(Id<MSG_ZGC_FRIEND_ADD>.Value, OnResponse_AddFriend);

            //背包
            Net.AddResponser(Id<MSG_ZGC_BAG_UPDATE>.Value, OnResponse_BagUpdate);
            Net.AddResponser(Id<MSG_ZGC_ITEM_USE>.Value, OnResponse_ItemUse);
            Net.AddResponser(Id<MSG_ZGC_ITEM_RESOLVE>.Value, OnResponse_ItemResolve);

            //移动
            Net.AddResponser(Id<MSG_GC_BROADCAST_LIST>.Value, OnResponse_CharacterStop);

            //聊天
            Net.AddResponser(Id<MSG_ZGC_CHAT_BROADCAST>.Value, OnResponse_Chat);

            //切图
            //Net.AddResponser(Id<>.Value, );
        }

        private void OnResponse_TimeSync(MemoryStream stream)
        {
            MSG_GC_TIME_SYNC msg = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_TIME_SYNC>(stream);
            //Log.WarnLine("{0} time sync {0}", Name, msg.timeStamp);
        }

        private int notMoveCount = 0;
        private void OnResponse_HeartBeat(MemoryStream stream)
        {
            notMoveCount++;
            if (notMoveCount >= 2)
            {
                Log.WarnLine("{0} recv hear beat", Player.AccountName);
                Request_HeartBeat();
                notMoveCount = 0;
            }
            //Log.WarnLine("{0} recv hear beat", Player.AccountName);
            //Request_HeartBeat();
        }
    }
}
