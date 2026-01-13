using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Net;
using UnityEngine;
using SocketShared;
using System.IO;

class Tcp
{
    private Socket socket;
    public NetProtocol protocol;

    //MemoryStream sendBuffer;
    SocketData mSocketData;

    public enum TCPState
    {
        IDLE,
        WAIT,
        RUN,
        CLOSE,
    }

    private TCPState state;
    private byte[] transferred;
    private int offset;

    bool mIsSending = false;
    float mElapsedSendTime = 10.0f;
    float mSendTick = 0.1f;

    private Queue<byte[]> byteArrQuene = new Queue<byte[]>();
    private byte[] mSendBuffer;

    public bool IsSending
    {
        get
        {
            return mIsSending && mElapsedSendTime < mSendTick;
        }
    }

    public bool CanSend()
    {
        lock (protocol)
        {
            return mSocketData == null;
        }
    }
    public int Port { get; set; }

    public void ResetTCP()
    {
        state = TCPState.IDLE;
        if(socket != null)
        {
            if(socket.Connected)
            {
                //socket.Shutdown(SocketShutdown.Both);
            }
            socket.Close(0);
            socket = null;
        }
    }

    public bool Connect(string address, int port, bool isDomain)
    {
        Port = port;
        lock (protocol)
        {
            if (socket != null)
            {
                return false;
            }

            if (state != TCPState.IDLE)
            {
                return false;
            }

            try
            {
                IPEndPoint ep = null;
                IPAddress ip = null;

                if (isDomain == true)
                {
                    IPAddress[] ipList = Dns.GetHostAddresses(address);
                    if (ipList != null && ipList.Length > 0)
                    {
                        ip = ipList[0];
                    }
                }
                else
                {
                    ip = IPAddress.Parse(address);
                }
                AddressFamily newAddFamily = AddressFamily.InterNetwork;
                String newServerIp = "";
                string ipv4 = address;
                IPv6SupportMidleware.getIPType(ipv4, port.ToString(), out newServerIp, out newAddFamily);
                if (!string.IsNullOrEmpty(newServerIp)) { ipv4 = newServerIp; }

                socket = new Socket(newAddFamily, SocketType.Stream, ProtocolType.Tcp);
                Debug.Log("Socket AddressFamily :" + newAddFamily.ToString() + "ServerIp:" + ipv4 + " port " + port);
                
                state = TCPState.WAIT;

                ip = IPAddress.Parse(ipv4);
                ep = new IPEndPoint(ip, port);
                socket.BeginConnect(ep, new AsyncCallback(ConnectComplete), null);
            }
            catch (System.Exception)
            {
                //Debug.Log("TryConnect Exception : " + ex.Message);
                Disconnect();
                return false;
            }
            return true;
        }
    }

    private void ConnectComplete(IAsyncResult ar)
    {
        Debug.Log("OnConnectComplete");
        lock (protocol)
        {
            try
            {
                if (socket == null) { return; }
                socket.EndConnect(ar);
            }
            catch (Exception e)
            {
                Disconnect();
                return;
            }
            try
            {
                transferred = new byte[NET.MAX_BUFFER_SIZE * 5];
				//transferred = GetByteArr();
                IAsyncResult rec = socket.BeginReceive(transferred, 0, transferred.Length, SocketFlags.None, new AsyncCallback(RecvComplete), null);
                state = TCPState.RUN;
                protocol.OnConnect(this, true);
            }
            catch (Exception e)
            {
                Disconnect();
            }
        }
    }

    private void RecvComplete(IAsyncResult ar)
    {
        try
        {
            if (socket == null) { return; }

            int received_length = socket.EndReceive(ar);
            if (received_length == 0)
            {
                UnityEngine.Debug.Log("RecvComplete len = 0 - Call Disconnect");
            }
            else
            {
                //UnityEngine.Debug.Log("RecvComplete " + received_length + " TCP HashCode:" + GetHashCode() + " AR:" + ar.GetHashCode());
                //Debug.Log("====RecvComplete===[" + ByteToHexStr(transferred, 0, received_length) + "]");
                ParsePacket(received_length);
                return;
            }
        }
        catch (ObjectDisposedException e)
        {
            //UnityEngine.Debug.Log("RecvComplete ObjectDisposedException : " + e.Message);
        }
        catch (SocketException e)
        {
            //UnityEngine.Debug.Log("RecvComplete SocketException : " + e.Message);
        }
        catch (ArgumentNullException e)
        {
            //UnityEngine.Debug.Log("RecvComplete ArgumentNullException : " + e.Message);
        }
        catch (ArgumentException e)
        {
            //UnityEngine.Debug.Log("RecvComplete ArgumentException : " + e.Message);
        }
        catch (InvalidOperationException e)
        {
            //UnityEngine.Debug.Log("RecvComplete InvalidOperationException : " + e.Message);
        }
        catch (Exception e)
        {
            //UnityEngine.Debug.Log("RecvComplete Exception : " + e.Message);
        }

        Disconnect();
    }

    public bool Disconnect()
    {
        if(protocol == null)
        {
            return true;
        }
        lock (protocol)
        {
            if (state == TCPState.IDLE || state == TCPState.CLOSE || socket == null)
            {
                return true;
            }

            try
            {
                protocol.OnDisconnect();
                if (socket.Connected)
                {
                    socket.Shutdown(SocketShutdown.Both);
                }
                socket.Close();
                socket = null;
                offset = 0;
                protocol = null;
            }
            catch (Exception e)
            {

            }
            state = TCPState.CLOSE;
        }

        return true;
    }

    internal bool IsConnected()
    {
        return state == TCPState.RUN;
    }

    internal bool IsClosed()
    {
        if (state == TCPState.CLOSE || state == TCPState.IDLE)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void ParsePacket(int received_length)
    {
        lock (transferred)
        {
            received_length += offset;
            offset = 0;

            int packets = 0;
            while (received_length > sizeof(UInt16))
            {
                int pos = 0;
                ushort packetLength = BitConverter.ToUInt16(transferred, offset);
                pos += sizeof(ushort);

                // NOTE: 除去标题后数据包的长度
                int received_packet_length = received_length - SocketHeader.Size;
                if (packetLength > received_packet_length)
                {
                    break;
                }

                uint msgType = BitConverter.ToUInt32(transferred, offset + pos);
                pos += sizeof(int);
                byte[] data = new byte[packetLength];
                Buffer.BlockCopy(transferred, offset + pos, data, 0, packetLength);

                //Debug.Log("====PackageLen:" + packetLength + "===[" + ByteToHexStr(data, 0, data.Length) + "]");

                SocketData socketData = SocketData.Get(msgType, data, packetLength, 0);
                protocol.OnMessage(socketData);

                offset += (pos + packetLength);
                received_length -= (SocketHeader.Size + packetLength);

                packets++;
            }

            if (packets > 0)
            {
                //UnityEngine.Debug.Log("[Network] === packets : " + packets);
            }

			byte[] temp = new byte[32768];
			//byte[] temp = GetByteArr(received_length);
            if (received_length > 0)
            {
                System.Array.Copy(transferred, offset, temp, 0, received_length);
            }
            //ResetByteArr(transferred);
            offset = received_length;
            transferred = temp;
        }
        
        IAsyncResult ar = socket.BeginReceive(transferred,
            offset,
            transferred.Length - offset,
            SocketFlags.None,
            new AsyncCallback(RecvComplete),
            null);
        ar.AsyncWaitHandle.WaitOne();
    }

    private string ByteToHexStr(byte[] bytes, int start, int length)
    {
        string returnStr = "";
        if (bytes != null)
        {
            for (int i = start; i < start + length; i++)
            {
                returnStr += bytes[i].ToString("X2") + " ";
            }
        }
        return returnStr;
    }

    public void UpdateTime(float deltaTime)
    {
        mElapsedSendTime += deltaTime;
    }

    public bool Write(SocketData socketData)
    {
        if (mSocketData != null)
        {
            return false;
        }

        if (state != TCPState.RUN)
        {
            return false;
        }

        lock (this)
        {
            mElapsedSendTime = 0.0f;
            mIsSending = true;
            mSocketData = socketData;
        }

        try
        {
            ushort length = socketData.header.length;
            ushort protobufLen = socketData.header.protobufLen;
            uint msg = socketData.header.msg;

            int totalLength = SocketHeader.ClientSize + length;
            byte[] buffer = new Byte[totalLength];
			/*byte[] buffer = GetByteArr(totalLength);
            if (mSendBuffer != null)
            {
                ResetByteArr(mSendBuffer);
                mSendBuffer = null;
            }
            mSendBuffer = buffer; */

            byte[] lengthInBytes = BitConverter.GetBytes(length);
            byte[] protoLennBytes = BitConverter.GetBytes(protobufLen);
            byte[] msgInBytes = BitConverter.GetBytes(msg);

            Buffer.BlockCopy(lengthInBytes, 0, buffer, 0, 2);
            Buffer.BlockCopy(protoLennBytes, 0, buffer, 2, 2);
            Buffer.BlockCopy(msgInBytes, 0, buffer, 4, 4);
            Buffer.BlockCopy(socketData.data, 0, buffer, SocketHeader.ClientSize, length);

            socket.BeginSend(buffer, 0, totalLength, SocketFlags.None, new AsyncCallback(SendComplete), null);

        }
        catch (Exception e)
        {
            mSocketData = null;
            return false;
        }

        return true;
    }

    private void SendComplete(IAsyncResult ar)
    {
        try
        {
            SocketError errorCode;

            socket.EndSend(ar, out errorCode);

			/*
			if (mSendBuffer != null)
            {
                ResetByteArr(mSendBuffer);
                mSendBuffer = null;
            } */

        }
        catch (Exception e)
        { }
        lock (this)
        {
            mIsSending = false;
            mSocketData = null;
        }

        protocol.OnSendComplete();
    }

    private byte[] GetByteArr(int length = 10240)
    {
        lock (this)
        {
            byte[] buffer;
            if (byteArrQuene.Count > 0)
            {
                buffer = byteArrQuene.Dequeue();
            }
            else
            {
                buffer = new byte[length];
            }

            if (buffer.Length < length)
            {
                int newSize = buffer.Length;
                do
                {
                    newSize *= 2;
                } while (length > newSize);
                Array.Resize(ref buffer, newSize);
            }
            return buffer;
        }
    }

    private void ResetByteArr(byte[] arr)
    {
        lock (this)
        {
            Array.Clear(arr, 0, arr.Length);
            byteArrQuene.Enqueue(arr);
        }
    }
}