
using System;
using System.Collections.Generic;
using System.IO;
using SocketShared;
using Google.Protobuf;
using NetWork;

public partial class NetProtocol
{
    public delegate bool Responser(CodedInputStream stream);

    Dictionary<uint, Responser> mResponsers = new Dictionary<uint, Responser>();

    UInt32 mCallbackMsgId = 0;
    NET.Callback_Request mCallback = null;
    Queue<SocketData> messageQueue = new Queue<SocketData>();

    public void AddResponser(uint id, Responser responser)
    {
        mResponsers.Add(id, responser);
    }

    internal void OnMessage(SocketData msg)
    {
		lock (messageQueue)
		{
			messageQueue.Enqueue(msg);	
		}
    }


    void OnProcessMessageQueue()
    {
		lock (messageQueue)
        {
#if !UNITY_EDITOR
            try
            {
#endif
                while (messageQueue.Count > 0)
                {
                    SocketData element = messageQueue.Dequeue();

                    uint msg_id = element.header.msg;
                    if (mCallbackMsgId != 0 && mCallback != null)
                    {
                        if (mCallbackMsgId == msg_id)
                        {
                            var msgInStream = NetMsgInStream.Get();
                            msgInStream.codedStream.Reset(element.data, 0, element.header.length);
                            mCallback(msgInStream.codedStream);

                            mCallbackMsgId = 0;
                            mCallback = null;
                        }
                    }

                    Responser responser = null;
                    if (mResponsers.TryGetValue(msg_id, out responser))
                    {
                    //MemoryStream stream = new MemoryStream(element.data);
                        var msgInStream = NetMsgInStream.Get();
                    lock(msgInStream)
                    {
                        msgInStream.codedStream.Reset(element.data, 0, element.header.length);
                        responser(msgInStream.codedStream);
                        NetMsgInStream.Recycle(msgInStream);
                    }
                }

                    SocketData.Recycle(element);
                }
#if !UNITY_EDITOR
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError("[Network] To String: " + e.ToString());
            }
#endif
        }
    }

    public bool OnParseServerMsg(uint id, CodedInputStream stream)
    {
        bool find = false;
        Responser responser = null;
        if (mResponsers.TryGetValue(id, out responser))
        {
            find = true;
            responser(stream);
        }
        return find;
    }

}
