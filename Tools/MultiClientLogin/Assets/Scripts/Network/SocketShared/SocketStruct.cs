using System;
using System.Collections.Generic;

namespace SocketShared
{
	public class SocketHeader
	{
        static readonly public int Size = 6; // SocketHeader成员变更时，手动更改长度
        static readonly public int ClientSize = 8; // len + msgId + protobufLen

        public ushort length;
		public uint msg;
        public ushort protobufLen;

        public SocketHeader(uint msg, ushort length, ushort protobufLen)
        {
            this.length = length;
            this.msg = msg;
            this.protobufLen = protobufLen;
        }

        public void ClearData()
        {
            length = 0;
            msg = 0;
            protobufLen = 0;
        }
	}
	public class SocketData
	{
        private static Stack<SocketData> objectStack = new Stack<SocketData>();
        public static SocketData Get(uint id, byte[] packet_data, ushort length, ushort protobufLen)
        {
            if (objectStack.Count == 0)
            {
                SocketData socketData = new SocketData(id, packet_data, length, protobufLen);
                return socketData;
            }
            else
            {
                SocketData socketData = objectStack.Pop();
                socketData.SetHead(id, length, protobufLen);
#if UNITY_EDITOR
                if (packet_data.Length > NET.MAX_BUFFER_SIZE)
                {
                    UnityEngine.Debug.LogError("[SocketData] 数据包过长！ 长度：" + packet_data.Length + " msg_id:" + id);
                }
#endif
                socketData.SetBody(packet_data);
                return socketData;
            }
        }

        public static void Recycle(SocketData socketData)
        {
            if(socketData == null)
            {
                return;
            }
            socketData.ClearData();
            objectStack.Push(socketData);
        }

        public SocketHeader header = null;
		public byte[] data;

		public SocketData(uint id, byte[] packet_data, ushort length, ushort protobufLen)
		{
			header = new SocketHeader(id, length, protobufLen);
			data = new byte[NET.MAX_BUFFER_SIZE];
            Buffer.BlockCopy(packet_data, 0, data, 0, header.length);
        }

        public void SetHead(uint id, ushort length, ushort protobufLen)
        {
            header.msg = id;
            header.length = length;
            header.protobufLen = protobufLen;
        }

        public void SetBody(byte[] packet_data)
        {
            Buffer.BlockCopy(packet_data, 0, data, 0, header.length);
        }

        public void ClearData()
        {
            Array.Clear(data, 0, header.length);
            header.ClearData();
        }
    }
}
