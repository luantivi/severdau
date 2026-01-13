using Message.Client.Protocol.CBarrack;
using Message.Client.Protocol.CGate;
using UnityEngine;
using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using CommonUtility;
using CustomEventSystem;

public partial class GAME_REQ
{
    private NetProtocol mProtocol;
    private NET net;
    public GAME_REQ(NetProtocol protocol, NET net)
    {
        mProtocol = protocol;
        this.net = net;
    }

    public void ReqLogin(string account)
    {
        var msg = new MSG_CB_USER_LOGIN();
        msg.AccountName = account;
        msg.MainId = ServerManager.Instance.GetCurServerId();
        msg.DeviceId = SystemInfo.deviceUniqueIdentifier;
        msg.Version = NET.GetServerVersion();
        msg.Password = "";
        msg.Token = "";
        msg.ChannelName = "";
        msg.SdkId = "";
        msg.UnderAge = false;
        msg.SdkUuid = "";
        Debug.Log("AccountName=" + msg.AccountName + ", MainId=" + msg.MainId + ", DeviceId=" + msg.DeviceId +
                  ", Version=" + msg.Version + ",Token=" + msg.Token + ", ChannelName=" + msg.ChannelName +
                  ",SdkId=" + msg.SdkId + ", UnderAge=" + msg.UnderAge + ", CurSdkUuid =" + msg.SdkUuid);
        mProtocol.Send(msg);

        net.player.startLoginTime = UnityEngine.Time.time;
        net.eventManager.Dispatch(EventConst.UPDATE_UI);
    }


    public void ReqLogin(int token)
    {
        var msg = new MSG_CG_LOGIN();
        msg.AccountId = net.player.account;
        msg.Token = token;
        msg.ChannelName = "";
        Debug.Log("AccountId=" + msg.AccountId + ", Token=" + msg.Token + ", ChannelName=" + msg.ChannelName);
        mProtocol.Send(msg);
    }

    public void ReqCreateCharacter(object param)
    {
        string tmpStr = (string)param;
        string[] tmpArray = tmpStr.Split('|');
        int job = int.Parse(tmpArray[1]);
        int sex = int.Parse(tmpArray[2]);
        ReqCreateCharacter(tmpArray[0], job, sex, 1);
    }

    public void ReqCreateCharacter(string characterName, int job, int sex, int fashionId)
    {
        var msg = new MSG_CG_CREATE_CHARACTER();
        msg.Name = characterName;
        msg.Sex = sex;
        msg.Job = job;
        msg.SystemFashionId = fashionId;
        mProtocol.Send(msg);
    }

    public void ReqConnectToZone(int uid)
    {
        int characterUid = uid;
        if (characterUid == -1)
        {
            return;
        }
        var msg = new MSG_CG_TO_ZONE();
        msg.Uid = characterUid;
        mProtocol.Send(msg);
    }
}

