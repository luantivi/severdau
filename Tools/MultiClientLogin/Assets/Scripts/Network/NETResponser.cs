using Message.Barrack.Protocol.BarrackC;
using Message.Client.Protocol.CBarrack;
using Message.Client.Protocol.CGate;
using Message.Gate.Protocol.GateC;
using Message.IdGenerator;

public partial class GAME_RES
{
    NET net = null;
    NetProtocol mProtocol = null;
    
    public GAME_RES(NET net, NetProtocol protocol)
    {
        this.net = net;
        mProtocol = protocol;
    }

    public void BindGateProtocol()
    {
        BarrackCIdGenerator.GenerateId();
        CBarrackIdGenerator.GenerateId();
        CGateIdGenerator.GenerateId();
        GateCIdGenerator.GenerateId();

        mProtocol.AddResponser(Id<MSG_BC_USER_LOGIN>.Value, OnRecUserLogin);
        mProtocol.AddResponser(Id<MSG_GC_TO_ZONE>.Value, OnConnectToZone);
        mProtocol.AddResponser(Id<MSG_GC_ENTER_WORLD>.Value, OnEnterWorld);

        mProtocol.AddResponser(Id<MSG_GC_BLOWFISHKEY>.Value, OnGetBlowFishKey);
        mProtocol.AddResponser(Id<MSG_GC_RECONNECT_LOGIN>.Value, OnReconectLogin);

        mProtocol.AddResponser(Id<MSG_GC_NEED_CREATECHAR>.Value, ResNeedCreatechar); 
    }
}