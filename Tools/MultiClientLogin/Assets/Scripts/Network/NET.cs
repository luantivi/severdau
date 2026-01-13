using CustomEventSystem;
using Google.Protobuf;
using NetWork;
using System.IO;

public partial class NET
{
    protected NetProtocol mProtocol = null;
    public NetProtocol Protocol { get { return mProtocol; } }

    private static string version = "1.9.0.0";

    /// <summary>
    /// 最大buffer处理Size
    /// </summary>
    public static int MAX_BUFFER_SIZE = 4096;

    public GAME_REQ gameReq = null;
    public GAME_RES gameRes = null;

    public EventManager eventManager;
    public Player player;

    public string BlowFish = null;

    public void Init(EventManager eventManager, Player player)
    {
        this.eventManager = eventManager;
        this.player = player;
        mProtocol = new NetProtocol();
        mProtocol.Initialize(this);
        gameRes = new GAME_RES(this, mProtocol);
        gameRes.BindGateProtocol();
        gameReq = new GAME_REQ(mProtocol, this);
        Register();
    }

    public static void SetServerVersion(string v)
    {
        version = v;
    }

    public static string GetServerVersion()
    {
        return version;
    }

    public void Terminate()
    {
        if (mProtocol != null)
        {
            UnRegister();
            mProtocol.Disconnect();
            mProtocol = null;
        }
    }

    public void Reconnect()
    {
        if (mProtocol != null)
        {
            mProtocol.Disconnect();
        }
    }

    public bool IsConnectedToGate
    {
        get
        {
            if (mProtocol != null)
                return mProtocol.IsConnected();
            return false;
        }
    }

    public void Process(float deltaTime)
    {
        if (mProtocol != null)
        {
            mProtocol.Process(deltaTime);
        }
    }

    public delegate void Callback_Request(CodedInputStream stream);
    
    public NetProtocol GetProtocol()
    {
        return mProtocol;
    }

    public void StartConnectBarrack()
    {
        mProtocol.StartConnectBarrack();
    }

    bool ParseServerMsg(uint id, NetMsgInStream stream)
    {
        bool result = mProtocol.OnParseServerMsg(id, stream.codedStream);
        NetMsgInStream.Recycle(stream);
        return result;
    }
}
