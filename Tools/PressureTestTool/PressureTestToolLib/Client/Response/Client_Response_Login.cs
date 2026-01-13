using Message.Gate.Protocol.GateC;
using Message.Barrack.Protocol.BarrackC;
using EnumerateUtility;
using Logger;
using System.IO;
using CryptoUtility;
using ModelLibrary;
using System.Collections.Generic;
using System;

namespace PressureTestToolLib
{
    public partial class Client
    {
        private DateTime createTime;
        private DateTime loginTime;
        private void OnResponse_MSG_BC_LOGIN_SERVERS(MemoryStream stream)
        {
            if (Player.IsLogin)
            {
                return;
            }

            MSG_BC_LOGIN_SERVERS msg = MessagePacker.ProtobufHelper.Deserialize<MSG_BC_LOGIN_SERVERS>(stream);
            loginedServers.AddRange(msg.LoginServers);

            int mainId = ChoseOneLoginedServer();

            Request_MSG_CB_USER_LOGIN(mainId);
        }

        public void OnResponse_MSG_BC_USER_LOGIN(MemoryStream stream)
        {
            MSG_BC_USER_LOGIN msg = MessagePacker.ProtobufHelper.Deserialize<MSG_BC_USER_LOGIN>(stream);

            if (msg.Result == (int)ErrorCode.Success)
            {
                Player.Token = msg.Token;

                //1断开Barrack
                Exit();
                SetConnect(msg.GateIp, msg.GatePort, msg.Token);

                waittingConnGameServer = true;

                //2 连接Gate    
                Connect2Server();
            }
        }

        public void OnResponse_MSG_GC_LOGIN_RESULT(MemoryStream stream)
        {
            MSG_GC_LOGIN_RESULT msg = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_LOGIN_RESULT>(stream);
            if (msg.Result == (int)ErrorCode.Success)
            {
                Player.IsLogin = true;
                characterList.Add(msg.Info);                        
            }
        }

        public void OnResponse_MSG_GC_NEED_CREATECHAR(MemoryStream stream)
        {
            MSG_GC_NEED_CREATECHAR msg = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_NEED_CREATECHAR>(stream);
            CreaterCharactor();
        }

        public void OnResponse_MSG_GC_CHARACTER_LIST(MemoryStream stream)
        {
            MSG_GC_CHARACTER_LIST msg = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CHARACTER_LIST>(stream);

            if (msg.Result == (int)ErrorCode.Success)
            {
                Player.IsLogin = true;
                characterList.AddRange(msg.List);
                if (characterList.Count > 0)
                {
                    int uid = ChoseOneCharacter();
                    Request_MSG_CG_TO_ZONE(uid);
                }
                else
                {
                    CreaterCharactor();
                }
            }
        }

        private void CreaterCharactor()
        {
            Request_CreateCharacter();
        }

        public void OnResponse_MSG_GC_CREATE_CHARACTER(MemoryStream stream)
        {
            MSG_GC_CREATE_CHARACTER msg = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CREATE_CHARACTER>(stream);
            if (msg.Result == (int)ErrorCode.Success)
            {
                 //Player.CharInfo = msg.Character;
                 //Request_MSG_CG_TO_ZONE(msg.Character.Uid);
            }
            else
            {
                Log.WriteLine("create charactor fail : errocode {0}", msg.Result);
            }
        }

        public void OnResponse_MSG_GC_ENTER_WORLD(MemoryStream stream)
        {
            MSG_GC_ENTER_WORLD msg = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_ENTER_WORLD>(stream);
            Player.CharInfo = msg.MyselfInfo;
            Player.CurrentCharacterUid = msg.MyselfInfo.Uid;
            Player.Token = msg.Token;
            Player.InFindingTarget = false;
        }

        public void OnResponse_MSG_GC_ENTER_ZONE(MemoryStream stream)
        {
            MSG_GC_ENTER_ZONE msg = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_ENTER_ZONE>(stream);
            Player.MapTransforming = true;
            Player.CharInfo.InstanceId = msg.InstanceId;
            Player.CurrentCharacterId = msg.InstanceId;
            Player.CharInfo.PosX = msg.PosX;
            Player.CharInfo.PosY = msg.PosY;
            Player.IsChangeChannel = false;
            if (Player.Channel != 0 && Player.Channel != msg.Channel)
            { 
                //判断是否切线，是则不load场景 不清除NPC和采集物 TODO
                Player.IsChangeChannel = true;
            }        

            Player.MapId = msg.MapId;
            Player.Channel = msg.Channel;
            Player.MinChannel = msg.MinChannel;
            Player.MaxChannel = msg.MaxChannel;
            Player.InstanceId = msg.InstanceId;

            Request_MSG_CG_MAP_LOADING_DONE(msg.MapId, Player.Channel);
            //isLoading = true;

            if (inTask)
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
            }
        }

        public void OnResponse_MSG_GC_BLOWFISHKEY(MemoryStream stream)
        {
            MSG_GC_BLOWFISHKEY msg = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_BLOWFISHKEY>(stream);
            //Parser.Parse(MSG_GC_BLOWFISHKEY);
            string rsaKey = RSAHelper.DecryptString(msg.BlowfishKey, GetPublicKey());

            Net.packetHandler.BlowFishInst = new BlowFish(rsaKey);

            //if (Net.packetHandler.gettingBlowFishKey)
            //{
            //NET.GetProtocol().gettingBlowFishKey = false;
            //MSG_CG_RECONNECT_LOGIN login = new MSG_CG_RECONNECT_LOGIN();
            //login.token = PLAYER.Token;
            //login.uid = PLAYER.CurrentCharacterUid;
            //login.accountName = PLAYER.AccountName;
            //m_protocol.Send(login);
            //}

            //获取角色列表
            //Request_MSG_CG_CHARACTER_LIST();

            //登陆
            Request_MSG_CG_LOGIN();
        }


        static string GetPublicKey()
        {
            return "AwEAAcAWrXsUCksi1ezxNvx5Vvr+NPoJl03/oOo3tPaUan3e6Bnal+9D9tJDQr4nd0p1Kw2XtqfSAbGbWoMlJoUf29vRlOunViQq1OMsn1KXUEG3YOwsrnd5+D3ncMyNHYfTrgeVR8RbwughVqFu0y4QCNUtv18rXYueH0pFHkvafO5F";
        }
    }
}
