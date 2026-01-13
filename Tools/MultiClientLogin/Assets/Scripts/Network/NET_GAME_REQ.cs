
using UnityEngine;
using Message.Client.Protocol.CGate;
using System.Collections;
using NetWork;

public partial class GAME_REQ
{
    public void RequestBlowFishKey()
    {
        MSG_CG_GET_BLOWFISHKEY msg = new MSG_CG_GET_BLOWFISHKEY();
        mProtocol.Send(msg);
    }

    public void ReqMapLoadingDone(int mapId, int channel)
    {
        //MSG_CG_MAP_LOADING_DONE notify = new MSG_CG_MAP_LOADING_DONE();
        MSG_CG_MAP_LOADING_DONE notify = NetMsgPoolManager.REQ_MapLoadingDonePool.Get();
        notify.MapId = mapId;
        notify.Channel = channel;
        bool isLocalSend = mProtocol.Send(notify);
        if (!isLocalSend)
        {
            NetMsgPoolManager.REQ_MapLoadingDonePool.Recycle(notify);
        }
    }

    public void ReqReconnectLogin()
    {
        //GameManager.Inst.StartCoroutine(SendMsg(1f));
    }

    //private IEnumerator SendMsg(float waitTime)
    //{
    //    yield return new WaitForSeconds(waitTime);
    //    MSG_CG_RECONNECT_LOGIN login = new MSG_CG_RECONNECT_LOGIN();
    //    login.Token = PLAYER.offlineToken;
    //    login.Uid = PLAYER.uid;
    //    login.AccountName = PLAYER.accountName;
    //    login.OldBlowFish = PLAYER.OldBlowFish == null ? "" : PLAYER.OldBlowFish;
    //    mProtocol.Send(login);
    //}
}

