using Logger;
using Message.Client.Protocol.CGate;
using System;
using System.Collections.Generic;
using TimeLibrary;
using UtilityLibrary;

namespace PressureTestToolLib
{
    public partial class Client
    {
       /// <summary>
       /// 当前路径点
       /// </summary>
        public int pathCurIndex = 0;
        /// <summary>
        /// 行为随机数 （走，停 概率计算）
        /// </summary>
        public int nMark = 0;
        /// <summary>
        /// 上一个行为的时间
        /// </summary>
        public DateTime lastMoveTime;
        /// <summary>
        /// 行为间隔随机数（行为时间计算）
        /// </summary>
        public int moveDelta = 1;

        public string lastNotLoginName = string.Empty;

        public DateTime LastMoveRequest;

        public void Request_Move()
        {
            if (!this.IsLogin())
            {
                if (!Player.AccountName.Equals(lastNotLoginName))//
                {
                    //Log.Warn("player {0} move is not login", Player.AccountName);
                    lastNotLoginName = Player.AccountName;
                }
                if (Player.CharInfo == null)
                {
                    return;
                }
            }

            if ((TimeManager.inst.Now - lastMoveTime).TotalSeconds > moveDelta)
            {
                nMark = NewRAND.Next(0,10);
                moveDelta = NewRAND.Next(2, 5);
                lastMoveTime = TimeManager.inst.Now;
            }
            if (nMark > 5)
            {
                return;
            }
            else
            {
                if (Player.CharInfo == null)//
                {
                    return;
                }
                List<MSG_CG_CHARACTER_MOVE> path = MovePatchManager.inst.GetPath(Player.CharInfo.MapId);
                if (path == null)//
                {
                    return;
                }
                if (pathCurIndex >= path.Count)
                {
                    pathCurIndex = 0;
                }

                Net.Send(path[pathCurIndex]);
                pathCurIndex++;
                LastMoveRequest = DateTime.Now;
            }
        }
    }
}
