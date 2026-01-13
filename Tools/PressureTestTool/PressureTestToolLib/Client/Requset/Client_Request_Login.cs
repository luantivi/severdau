using Logger;
using Message.Client.Protocol.CGate;
using Message.Client.Protocol.CBarrack;
using Message.Gate.Protocol.GateC;
using System;

namespace PressureTestToolLib
{
    public partial class Client
    {
        public void Request_MSG_CB_LOGIN_SERVERS()
        {
            MSG_CB_LOGIN_SERVERS msg = new MSG_CB_LOGIN_SERVERS();
            msg.AccountName = Player.AccountName;
            msg.ChannelName = "";
            Net.Send(msg);
        }
        
        public void Request_MSG_CB_USER_LOGIN(int MainId)
        {
            Player.GameServerID = MainId;

            MSG_CB_USER_LOGIN msg = new MSG_CB_USER_LOGIN();
            msg.AccountName = Player.AccountName;
            msg.Password = Player.PassWord;

            msg.DeviceId = "19e22d35f4a60df695d1a4d847992a85da077f35";
            msg.Version = CFG.Version;

            msg.MainId = Player.GameServerID;
            msg.ChannelName = "";

            msg.SdkId = "";
            msg.Token = "";

            Net.Send(msg);
        }

        public void Request_Login2GameServer()
        {
            if (!IsConnected())
            {
                Log.WriteLine("connect to gate failed ,please try to login again");
                return;
            }

            if (CFG.isBlowFishEncrypt)
            {
                Request_MSG_CG_GET_BLOWFISHKEY();
            }
            else
            {
                //Request_MSG_CG_CHARACTER_LIST();
                Request_MSG_CG_LOGIN();
            }
        }

        public void Request_MSG_CG_GET_BLOWFISHKEY()
        {
            MSG_CG_GET_BLOWFISHKEY msg = new MSG_CG_GET_BLOWFISHKEY();
            Net.Send(msg);
        }

        public void Request_MSG_CG_LOGIN()
        {
            MSG_CG_LOGIN msg = new MSG_CG_LOGIN();
            msg.AccountId = Player.AccountName;
            msg.ChannelName = "";
            msg.Token = Player.Token;
            Net.Send(msg);
        }

        public void Request_MSG_CG_CHARACTER_LIST()
        {
            MSG_CG_CHARACTER_LIST msg = new MSG_CG_CHARACTER_LIST();
            msg.AccountId = Player.AccountName;
            msg.ChannelName = "";
            msg.Token = Player.Token;
            Net.Send(msg);
        }

        public void Request_MSG_CG_TO_ZONE(int character_uid)
        {
            MSG_CG_TO_ZONE msg = new MSG_CG_TO_ZONE();
            msg.Uid = character_uid;
            Net.Send(msg);
            loginTime = DateTime.Now;
        }
      
        public void Request_CreateCharacter()
        {
            MSG_CG_CREATE_CHARACTER msg = new MSG_CG_CREATE_CHARACTER();

            //string Name = string.Format("Robot<{0}>{1}",ClientManager.inst.Id, Id);
            string Name = "少年唐三";
            int Sex = 1;
            int MainId = 16001;
         
            msg.Name = Name;
            //msg.MainId = MainId;
            msg.Sex = Sex;
            //msg.Head =1;
            msg.SystemFashionId =1;
            msg.Job = 1;

            Net.Send(msg);
            Log.Info("Create an new Robot {0}", Name + Id);
            createTime = DateTime.Now;
        }

        public void Request_MSG_CG_MAP_LOADING_DONE(int mapId, int channel)
        {
            MSG_CG_MAP_LOADING_DONE msg = new MSG_CG_MAP_LOADING_DONE();
            msg.MapId = mapId;
            msg.Channel = channel;
            Net.Send(msg);
            Player.IsLogin = true;

            Net.Send(msg);

            if (inTask)
            {
                Log.Info("::{0}::{1}:: enter map id {2} channel {3}", Player.AccountName, Player.CharInfo.Name, Player.CharInfo.MapId, Player.CharInfo.Channel);
            }
            else
            {
                Log.Info("::{0}::{1}:: enter map id {2} channel {3} loginDurantion {4} creatLoginDuration {5}", Player.AccountName, Player.CharInfo.Name, Player.CharInfo.MapId, Player.CharInfo.Channel, (DateTime.Now - loginTime).Milliseconds, (DateTime.Now - createTime).Milliseconds);
            }
        }

        public void Request_HeartBeat()
        {
            MSG_CG_HEARTBEAT msg = new MSG_CG_HEARTBEAT();
            net.Send(msg);
        }
    }
}
