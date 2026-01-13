using System.IO;
using EnumerateUtility;
using System.Collections.Generic;
using UnityEngine;
using Message.Gate.Protocol.GateC;
using Message.Barrack.Protocol.BarrackC;
using Google.Protobuf.Collections;
using Google.Protobuf;

public partial class GAME_RES
{
    private int loginToken = 0;
    bool OnRecUserLogin(CodedInputStream stream)
    {
        var msg = MSG_BC_USER_LOGIN.Parser.ParseFrom(stream);
        if (msg.Result == (int)ErrorCode.Success)
        {
            //Debug.Log("result:" + msg.result); Debug.Log("gateIp:" + msg.gateIp);
            //Debug.Log("gatePort:" + msg.gatePort); Debug.Log("token:" + msg.token);
            ServerManager.Instance.curGateServerItem = new ServerItem(ServerManager.Instance.curServerItem.serverId, msg.GateIp, msg.GatePort);
            ServerManager.Instance.SaveCurServerData();
            mProtocol.ConnectToGate(() =>
            {
                loginToken = msg.Token;
                if (net.GetProtocol().blowFishInst == null)
                { //«Î«Û√‹‘ø
                    net.gameReq.RequestBlowFishKey();
                }
                else
                {
                    net.gameReq.ReqLogin(loginToken);
                }
            });
        }
        else
        {
            Debug.LogError("OnRecUserLogin ErrorCode:" + msg.Result);
        }
        return true;
    }

    public bool OnConnectToZone(CodedInputStream stream)
    {
        var msg = MSG_GC_TO_ZONE.Parser.ParseFrom(stream);
        if (msg.Result == (int)ErrorCode.AlreadyLogin)
        {
            //EventManager.Dispatch(EventConst.DISCONNECT_TIPS, true);
        }

        return true;
    }
}