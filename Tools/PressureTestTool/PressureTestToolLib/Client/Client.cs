using Logger;
using ModelLibrary;
using NetPacketLib;
using System;
using System.Collections.Generic;
using System.Net;
using TimeLibrary;

namespace PressureTestToolLib
{
    public enum State
    {
        IDLE = 0,
        MOVE = 1,
        WAIT_TO_MOVE = 2,
        CAST_SKILL = 3
    }

    public partial class Client
    {
        private static int connect2GameClientCount = 0;

        private HostInfo host;
        private ComnunicationClient net;
        private bool waittingConnGameServer;
        private DateTime heartBearLastTime = TimeManager.inst.Now;
        private PLAYER player;

        public State State = State.IDLE;

        private DateTime lastMove = DateTime.Now;

        public ComnunicationClient Net => net;
        public PLAYER Player => player;

        public Client(int id, string name)
        {
            this.Id = id;
            player = new PLAYER();
            net = new ComnunicationClient();

            SetAccountName(name);
            BindResponse();
        }

        public void Init(string ip, int port, int serverId)
        {
            host = new HostInfo(ip, port, serverId);

            net.Init();
            logicManager.Init();
        }

        public void SetConnect(string ip, int port, int token)
        {
            Log.WriteLine("set connect info ip {0} port {1} key {2}", ip, port, token);
            host.CurrntIp = ip;
            host.Port = port;
            host.CurrntKey = token.ToString();
        }

        public void Update()
        {
            //KeepAlive();
            CheckHeartBeat();
            net?.Update();
            DoUpdate();
        }

        private void KeepAlive()
        {
            if (net == null)
            {
                net = new ComnunicationClient();
                net.Init();
            }
        }

        private void DoUpdate()
        {
            MoveUpdate();
            AbsorbUpdate();
            DelegationUpdate();
            //TaskUpdate();                
        }

        private void MoveUpdate()
        {
            switch (State)
            {
                case State.MOVE:
                    if ((DateTime.Now - lastMove).TotalMilliseconds >= 250)//(player.CharInfo != null && player.MapId != 0
                    {
                        lastMove = DateTime.Now;
                        Request_Move();
                        State = State.WAIT_TO_MOVE;
                    }
                    break;
                case State.WAIT_TO_MOVE:
                    State = State.MOVE;
                    break;
                case State.CAST_SKILL:
                    break;
                default:
                    break;
            }

            //if (Type == RobotType.Run)
            //{
            //    if (MovingZone == false)
            //    {
            //        GetDest(curMapId);
            //        // 新创建的角色 开始跑图 
            //        //PKS_CZ_CHARACTER_AUTOPATHFINDING run = new PKS_CZ_CHARACTER_AUTOPATHFINDING();
            //        //run.targetName = Dest.NpcName;
            //        //run.targetType = 1;
            //        //net.SendRun(run);
            //        net.MoveZone(Dest.mapId);
            //    }
            //}
            //else if (Type == RobotType.Map)
            //{
            //    if (MovingZone == false)
            //    {
            //        if (curMapId == 1)
            //        {
            //            net.MoveZone(2);
            //        }
            //        else
            //        {
            //            net.MoveZone(1);
            //        }
            //    }
            //}
            //else if (Type == RobotType.Protocol && HasEnterWorld)
            //{
            //    // 发协议
            //    for (int i = 0; i < 10000; i++)
            //    {
            //        PKS_CZ_UNFREEZE_FAMILY_CONTRIBUTION request = new PKS_CZ_UNFREEZE_FAMILY_CONTRIBUTION();
            //        net.m_protocol.Send(request);
            //    }
            //}
        }

        private void AbsorbUpdate()
        {
            if (absorbList.Count == 0)
            {
                return;
            }
            if((DateTime.Now - absorbTime).TotalSeconds > 5)//百年魂环吸收时间
            {
                foreach (var heroId in absorbList)
                {
                    Request_AbsorbFinish(heroId);
                }
                absorbList.Clear();
            }
        }

        private void DelegationUpdate()
        {
            foreach (var kv in delegationList)
            {
                if (kv.Value.DelegateTime == DateTime.MinValue)
                {
                    continue;
                }
                string[] delegationStr = kv.Key.Split('_');
                int id = int.Parse(delegationStr[0]);
                int name = int.Parse(delegationStr[1]);
                int duration;
                Constant.inst.DelegationList.TryGetValue(id, out duration);
                if ((DateTime.Now - kv.Value.DelegateTime).TotalSeconds >= duration)
                {
                    kv.Value.Finished = true;
                    RequestDelegationRewards(id, name);
                }
            }
        }     

        private void TaskUpdate()
        {
            if (inTask && isLoading)
            {
                List<int> dungeonList;
                if (Constant.inst.MapList.TryGetValue(16, out dungeonList) && dungeonList.Contains(Player.MapId))//普通单人副本，由前端自己演算战斗
                {
                    RequestDungeonResult();
                    return;
                }

                if (!CheckIsDungeon(Player.MapId))
                {
                    if (nextDungeonId > 0)
                    {
                        if (!waitFinish)
                        {
                            CreateDungeon(nextDungeonId);
                        }
                    }
                    else if (onQuit)
                    {
                        onQuit = false;
                        Request_TaskComplete();
                    }
                    else// if (!CheckIsDungeon(Player.MapId))
                    {
                        Request_PathFinding();
                    }
                }
                isLoading = false;
            }
        }

        public void SetState(State state)
        {
            this.State = state;
        }

        public void Exit()
        {
            //ClearRequest();
            if (Player.IsLogin)
            {
                Player.IsLogin = false;
            }
            CloseConnect();
        }

        public void Connect2Server()
        {
            Net.ConnectionCallback = ConnectComplete;
            Net.DisConnectionCallback = DisConnectComplete;
            Net.Connect(host.CurrntIp, (ushort)host.Port);
        }

        private void ConnectComplete(bool connect)
        {
            if (connect)
            {
                if (waittingConnGameServer)
                {
                    ++connect2GameClientCount;
                    Log.WriteLine($"connected gateway (ip {host.CurrntIp} port {host.Port}, client count {connect2GameClientCount})");

                    Request_Login2GameServer();
                }
                else
                {
                    Log.WriteLine($"connected barrack (ip {host.CurrntIp} port {host.Port})");
                }
            }
            return;
        }

        private void DisConnectComplete()
        {
            //Log.WriteLine("{0} disconnected!", Name);
            Log.WriteLine("disconnected (ip {0} port {1})", host.CurrntIp, host.Port);
            Exit();
            return;
        }

        private void CloseConnect()
        {
            net?.DisConnect(true);
        }

        public bool IsConnected()
        {
            return Net.IsConnected;
        }

        private void CheckHeartBeat()
        {
            if (!player.IsLogin || net == null)
            {             
                return;
            }

            if ((TimeManager.inst.Now - heartBearLastTime).TotalSeconds > 30)
            {
                Request_HeartBeat();
                heartBearLastTime = TimeManager.inst.Now;
            }
        }
    }
}
