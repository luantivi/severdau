using Message.Client.Protocol.CGate;
using System;

namespace PressureTestToolLib
{
    public partial class Client
    {
        private DateTime dungeonTime;
        public void CreateDungeon(int dungeonId)
        {
            if (Player.CharInfo == null)
            {
                return;
            }
            MSG_CG_CREATE_DUNGEON msg = new MSG_CG_CREATE_DUNGEON()
            {
                DungeonId = dungeonId,
            };

            Net.Send(msg);
            dungeonTime = DateTime.Now;
        }

        public void GetArenaChallengers()
        {
            MSG_CG_GET_ARENA_CHALLENGERS msg = new MSG_CG_GET_ARENA_CHALLENGERS() { };

            Net.Send(msg);
        }

        public void RequestDungeonResult()
        {
            MSG_CG_DUNGEON_RESULT msg = new MSG_CG_DUNGEON_RESULT();
            msg.Result = 3;//成功
            Net.Send(msg);
        }

        public void RequestLeaveDungeon()
        {
            onQuit = true;
            MSG_CG_LEAVE_DUNGEON msg = new MSG_CG_LEAVE_DUNGEON();
            Net.Send(msg);
        }

        public void RequestPushFigureFinishTask(int pushId)
        {
            MSG_CG_PUSHFIGURE_FINISHTASK msg = new MSG_CG_PUSHFIGURE_FINISHTASK();
            msg.Id = pushId;
            Net.Send(msg);
        }
    }
}
