using System;
using System.Collections.Generic;
using System.IO;
using SocketShared;
using CryptoUtility;
using Message.IdGenerator;
using Google.Protobuf;
using UnityEngine;
using NetWork;
using CustomEventSystem;

public delegate void MessageCallback();

public partial class NetProtocol
{
    private enum ConnectType
    {
        NOT_CONNECT = 0,        // 未连接
        WAIT_CONNECTING_BARRACK,// 等待连接到Barrack
        CONNECTING_BARRACK,     // 正在连接Barrack
        CONNECTED_BARRACK,      // 已经连接到Barrack
        WAIT_CONNECTING_GATE,   // 等待连接到Gate
        CONNECTING_GATE,        // 正在连接Gate
        CONNECTED_GATE,         // 已经连接到Gate
        RECONNECTING_GATE,      // 正在重连Gate
        CONNECTING_TIME_OUT,    // 连接超时
    }

    public ServerItem serverInfo = null;
    public delegate void ServerConnected();
    public ServerConnected OnGateConnected { get; set; }

    private Queue<SocketData> mSendQueue = new Queue<SocketData>();

    /// <summary>
    /// 累计重连的时间
    /// </summary>
    float mTryConnectTime = 0f;
    /// <summary>
    /// 尝试重连时间间隔
    /// </summary>
    float mTryConnectInterval = 1.0f;

    /// <summary>
    /// 是否进行不超时的尝试连接---进入游戏时使用
    /// </summary>
    bool isTryConnectForever = false;

    Tcp tcp = null;
    public String IP { get; set; }
    public int Port { get; set; }

    /// <summary>
    /// 当前连接状态
    /// </summary>
    private ConnectType curConnectType = ConnectType.NOT_CONNECT;
    /// <summary>
    /// 连接成功后的标志位，用于主线程里执行连接后的逻辑
    /// </summary>
    private bool onConnectFlag = false;

    public BlowFish blowFishInst;
    private bool useEncrypt = false;
    public bool needRefreshBFKey = false;

    NET net;

    public void Initialize(NET net)
    {
        this.net = net;
        useEncrypt = true;
        curConnectType = ConnectType.NOT_CONNECT;
        onConnectFlag = false;

        tcp = new Tcp();
        tcp.protocol = this;

        NetMsgInStream.Initialize();
        NetMsgOutStream.Initialize();
        NetMsgPoolManager.Initialize();
    }

    public void StartConnectBarrack()
    {
        curConnectType = ConnectType.CONNECTING_BARRACK;
        ResetTryConnectTime();
        isTryConnectForever = true;
    }

    private void StartConnectGate()
    {
        curConnectType = ConnectType.CONNECTING_GATE;
        ResetTryConnectTime();
        isTryConnectForever = false;
    }

    public void ResetTryConnectTime()
	{
		mTryConnectInterval = 0f;
        mTryConnectTime = 0f;
    }

    public void Process(float deltaTime)
    {
        if (tcp != null)
        {
            tcp.UpdateTime(deltaTime);
        }

        ProcessResponse();

        if (onConnectFlag)
        {
            onConnectFlag = false;
            mTryConnectInterval = 0.0f;
            if (curConnectType == ConnectType.CONNECTING_BARRACK)
            {
                curConnectType = ConnectType.CONNECTED_BARRACK;
            }
            else if (curConnectType == ConnectType.CONNECTING_GATE)
            {
                curConnectType = ConnectType.CONNECTED_GATE;
                if (OnGateConnected != null)
                {
                    OnGateConnected();
                    OnGateConnected = null;
                }
            }
        }

        if (curConnectType == ConnectType.RECONNECTING_GATE)
        {
            curConnectType = ConnectType.WAIT_CONNECTING_GATE;
        }
        else if(curConnectType == ConnectType.WAIT_CONNECTING_BARRACK)
        {
            ShowReconnectWait();
            curConnectType = ConnectType.CONNECTING_BARRACK;
        }
        else if(curConnectType == ConnectType.WAIT_CONNECTING_GATE)
        {
            ShowReconnectWait();
            curConnectType = ConnectType.CONNECTING_GATE;
        }
        else if(curConnectType == ConnectType.CONNECTING_BARRACK)
        {
            TryConnectBarrack(deltaTime);
        }
        else if(curConnectType == ConnectType.CONNECTING_GATE)
        {
            TryConnectGate(deltaTime);
        }
    }

    public void ProcessResponse()
    {
        OnProcessMessageQueue();
    }

    private void ShowReconnectWait()
    {
        //Data data = DataListManager.Inst.GetData("GameConfig", "WaitingTime");
        //int waitTime = data.GetInt("time");
        //UI.Wait(waitTime);
    }

    public void TryConnectBarrack(float deltaTime)
    {
        if(tcp != null && !tcp.IsClosed())
        {
            return;
        }
        mTryConnectInterval += deltaTime;
        mTryConnectTime += deltaTime;

        if (!isTryConnectForever && mTryConnectTime > 30f)
        {
            TryConnectTimeOut();
        }

        if (serverInfo == null)
        {
            serverInfo = ServerManager.Instance.curServerItem;
        }

        IP = serverInfo.ip;
        Port = serverInfo.port;

        if (tcp == null)
            return;

		if (mTryConnectInterval >= 1f)
        {
            mTryConnectInterval = 0.0f;
            //tcp.ResetTCP();
            tcp = new Tcp();
            tcp.protocol = this;
            tcp.Connect(IP, Port, true);
        }
    }

    public void TryConnectGate(float deltaTime)
    {
        if (tcp != null && !tcp.IsClosed())
        {
            return;
        }
        mTryConnectInterval += deltaTime;
        mTryConnectTime += deltaTime;

        if(!isTryConnectForever && mTryConnectTime > 30f)
        {
            TryConnectTimeOut();
        }

        ServerItem serverInfo = ServerManager.Instance.curGateServerItem;
        IP = serverInfo.ip;
        Port = serverInfo.port;

        if (tcp == null)
            return;

        if (mTryConnectInterval >= 1f)
        {
            mTryConnectInterval = 0.0f;
            //tcp.ResetTCP();
            tcp = new Tcp();
            tcp.protocol = this;
            tcp.Connect(IP, Port, true);
        }
    }

    private void TryConnectTimeOut()
    {
        //UI.CloseWait();
        //EventManager.Dispatch(EventConst.DISCONNECT_TIPS);
        curConnectType = ConnectType.NOT_CONNECT;
    }

    public void Disconnect()
    {
        lock (this)
        {
            if (tcp != null)
            {
                tcp.Disconnect();
            }
        }
    }

    public void ConnectToGate(ServerConnected callback = null)
    {
        Disconnect();

        StartConnectGate();
        if (callback != null)
        {
            OnGateConnected = callback;
        }
    }

    public bool IsConnected()
    {
        if (tcp == null)
        {
            return false;
        }

        return tcp.IsConnected();
    }

    internal void OnConnect(Tcp tcp, bool ret)
    {
        if (ret == true)
        {
            onConnectFlag = true;
            net.player.isConnect = true;
            net.eventManager.Dispatch(EventConst.UPDATE_UI);
        }
    }

    internal void OnDisconnect()
    {
        lock (this)
        {
            blowFishInst = null;
            net.player.isConnect = false;
            net.eventManager.Dispatch(EventConst.UPDATE_UI);
            if (curConnectType == ConnectType.CONNECTED_BARRACK)
            {
                curConnectType = ConnectType.WAIT_CONNECTING_BARRACK;
                ResetTryConnectTime();
            }
            else if(curConnectType == ConnectType.CONNECTED_GATE || curConnectType == ConnectType.CONNECTING_GATE)
            {
                if(curConnectType == ConnectType.CONNECTED_GATE)
                {
                    ResetTryConnectTime();
                }
                curConnectType = ConnectType.RECONNECTING_GATE;
                OnGateConnected = () =>
                 {
                     if (useEncrypt && blowFishInst == null)
                     {
                         net.gameReq.RequestBlowFishKey();
                     }
                     else
                     {
                         net.gameReq.ReqReconnectLogin();
                     }
                 };
            }
        }
    }

    internal void OnSendComplete()
    {
        Flush();
    }

    /// <summary>
    /// 发送C#序列化的消息
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="pks"></param>
    /// <returns>是否本地服务器处理</returns>
    public bool Send<T>(T pks) where T : IMessage<T>
    {
        if (tcp == null)
        {
            return false;
        }

        NetMsgOutStream msgOutStream = null;
        try
        {
            msgOutStream = NetMsgOutStream.Get();
            CodedOutputStream codedStream = msgOutStream.codedStream;
            pks.WriteTo(codedStream);
            codedStream.Flush();
            MemoryStream stream = msgOutStream.memoryStream;
            ushort protobufLen = (ushort)stream.Length;
            if (blowFishInst != null && protobufLen > 0)
            {
                stream = blowFishInst.Encrypt_CBC(stream);
            }
            SocketData socketData = SocketData.Get(Id<T>.Value, stream.GetBuffer(), (ushort)stream.Length, protobufLen);
            {
                if (tcp.IsSending == true)
                {
                    mSendQueue.Enqueue(socketData);
                }
                else
                {
                    tcp.Write(socketData);
                    SocketData.Recycle(socketData);
                }
            }
        }
        catch (System.Exception ex)
        {
            UnityEngine.Debug.LogError("[Protocol Send] message： " + ex.Message);
        }
        finally
        {
            if(msgOutStream != null)
            {
                NetMsgOutStream.Recycle(msgOutStream); 
            }
        }
        return false;
    }

    public void Send(uint id, byte[] value)
    {
        if (tcp == null)
            return;
        try
        {
            MemoryStream stream;
            ushort protobufLen = (ushort)value.Length;
            if (blowFishInst != null && protobufLen > 0)
            {
                stream = blowFishInst.Encrypt_CBC_BTM(value);
            }
            else
            {
                stream = new MemoryStream(value, 0, value.Length, true, true);
            }
            SocketData socketData = SocketData.Get(id, stream.GetBuffer(), (ushort)stream.Length, protobufLen);
            {
                if (tcp.IsSending == true)
                {
                    mSendQueue.Enqueue(socketData);
                }
                else
                {
                    tcp.Write(socketData);
                    SocketData.Recycle(socketData);
                }
            }
        }
        catch (System.Exception ex)
        {
            //Debug.Log("[TEST] message： " + ex.Message);
        }
    }

    private void Flush()
    {
        {
            if (tcp == null || !tcp.IsConnected())
            {
                return;
            }

            if (tcp.IsSending == true)
            {
                return;
            }

            if (mSendQueue.Count == 0)
            {
                return;
            }

            SocketData socketData = mSendQueue.Dequeue();
            tcp.Write(socketData);
            SocketData.Recycle(socketData);
        }
    }
}
