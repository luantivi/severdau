using System;

namespace SocketShared
{
	public class SocketHeader : ICloneable
	{
		public UInt16 length;
		public UInt32 msg;
        public UInt16 protobufLen;

        static readonly public int Size = 6; // SocketHeader成员变更时，手动更改长度
        static readonly public int ZMSize = 10; // zone->manager发送的协议报头 多加一个uid
        static readonly public int ZGateSize = 10;
        static readonly public int ZBMSize = 10;
        static readonly public int ClientSize = 8; // len + msgId + protobufLen
        static readonly public int ServerHeaderSize = 10; // len + msgId + uid

		public SocketHeader()
		{
			length = 0;
			msg = 0;
            protobufLen = 0;
		}
		public SocketHeader(byte[] packetHeader)
		{
			length = BitConverter.ToUInt16(packetHeader, 0);
			msg = BitConverter.ToUInt32(packetHeader, sizeof(UInt16));
		}
		public SocketHeader(UInt16 length, UInt32 msg)
		{
			this.length = length;
			this.msg = msg;
		}

        public SocketHeader(UInt16 length, UInt16 protobuf_len, UInt32 msg)
        {
            this.length = length;
            this.msg = msg;
            this.protobufLen = protobuf_len;
        }

		public object Clone()
		{
			var clone = new SocketHeader();
			clone.length = length;
			clone.msg = msg;
            clone.protobufLen = protobufLen;
			return clone;
		}
	}
	public class SocketData : ICloneable
	{
		public SocketHeader header = new SocketHeader();
		public byte[] data;

		public SocketData(SocketHeader header)
		{
			this.header = (SocketHeader) header.Clone();
			this.data = new byte[this.header.length];
		}
		public SocketData(SocketHeader header, byte[] packet_data)
		{
			this.header = (SocketHeader) header.Clone();
			this.data = new byte[this.header.length];
            Buffer.BlockCopy(packet_data, 0, this.data, 0, this.header.length);
		}

		public object Clone()
		{
			return new SocketData(header, data);
		}
	}
}

namespace CAPTCHA
{ 
    static public class CAPTCHA
    {
        static public int EncodeCaptcha(string count,int server)
        {
            int temp = count.GetHashCode();
            return temp+server;
        }

        static public bool CheckCAPTCHA(string count,int server,int Captcha)
        {
            if (EncodeCaptcha(count, server) == Captcha)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}