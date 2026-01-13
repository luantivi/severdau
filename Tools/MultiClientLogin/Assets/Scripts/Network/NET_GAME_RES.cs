using CryptoUtility;
using CustomEventSystem;
using EnumerateUtility;
using Google.Protobuf;
using Message.Client.Protocol.CBarrack;
using Message.Client.Protocol.CGate;
using Message.Gate.Protocol.GateC;
using NetWork;
using UnityEngine;

public partial class GAME_RES
{
    bool OnEnterWorld(CodedInputStream stream)
    {
        MSG_GC_ENTER_WORLD msg = MSG_GC_ENTER_WORLD.Parser.ParseFrom(stream);
        net.player.offlineToken = msg.Token;
        net.player.uid = msg.MyselfInfo.Uid;
        net.player.isLogin = true;
        net.player.loginSuccessTime = Time.time;
        Debug.Log("OnEnterWorld uid:" + net.player.uid);
        net.eventManager.Dispatch(EventConst.UPDATE_UI);
        return true;
    }

    public bool OnGetBlowFishKey(CodedInputStream stream)
    {
        MSG_GC_BLOWFISHKEY msg = MSG_GC_BLOWFISHKEY.Parser.ParseFrom(stream);
        string rsaKey = RSAHelper.DecryptString(msg.BlowfishKey, GetPublicKey());
        net.BlowFish = rsaKey;

        mProtocol.blowFishInst = new BlowFish(rsaKey);

        if (net.player.uid > 0)
        {
            //断线重连
            net.gameReq.ReqReconnectLogin();
        }
        else
        {
            //连接到GATE以后获得Key以后获取角色列表
            net.gameReq.ReqLogin(loginToken);
        }

        return true;
    }

    public string GetPublicKey()
    {
        UnityEngine.TextAsset txt = Resources.Load("RSAPublicKey", typeof(UnityEngine.TextAsset)) as UnityEngine.TextAsset;
        return txt.text;
    }

    public bool OnReconectLogin(CodedInputStream stream)
    {
        MSG_GC_RECONNECT_LOGIN msg = MSG_GC_RECONNECT_LOGIN.Parser.ParseFrom(stream);
        if (msg.Result == (int)ErrorCode.Success)
        {
            //重连成功
            Debug.Log("[NET]Reconnnect Success");
        }
        else if (msg.Result == (int)ErrorCode.NotClosed)
        {

            net.gameReq.ReqReconnectLogin();
        }
        else
        {
            //EventManager.Dispatch(EventConst.DISCONNECT_TIPS);
        }
        return true;
    }

    public bool ResNeedCreatechar(CodedInputStream stream)
    {
        MSG_GC_RECONNECT_LOGIN msg = MSG_GC_RECONNECT_LOGIN.Parser.ParseFrom(stream);
        net.gameReq.ReqCreateCharacter("|0|0");
        return true;
    }
}