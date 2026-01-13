using CryptoUtility;
using Message.IdGenerator;
using System;
using System.IO;

namespace NetPacketLib
{
    public class ProtocolPacket1
    {
        private BlowFish blowFishInst = null;
        public bool gettingBlowFishKey = false;

        public BlowFish BlowFishInst
        {
            get
            {
                return blowFishInst;
            }

            set
            {
                blowFishInst = value;
            }
        }

        public bool Package<T>(T msg, Func<MemoryStream, bool> func) where T : Google.Protobuf.IMessage
        {
            MemoryStream body = new MemoryStream();
            MessagePacker.ProtobufHelper.Serialize(body, msg);

            UInt16 len = (ushort)body.Length;
            //if (blowFishInst != null && protobufLen > 0)
            //{
            //    body = blowFishInst.Encrypt_CBC(body);
            //}
            MemoryStream packet = new MemoryStream(PacketHeader.Size);

            packet.Write(BitConverter.GetBytes(len), 0, 2);
            packet.Write(BitConverter.GetBytes(Id<T>.Value), 0, 4);
            packet.Write(body.GetBuffer(), 0, len);

            return func(packet);
        }

        public Packet Unpack(Byte[] buffer, int size,ref int offset)
        {
            UInt16 protobufLen = BitConverter.ToUInt16(buffer, offset);
            offset += sizeof(UInt16);

            UInt32 msg_id = BitConverter.ToUInt32(buffer, offset);
            offset += sizeof(UInt32);

            Packet packet = new Packet(msg_id);
            byte[] content = new byte[size];
            Array.Copy(buffer, offset, content, 0, size);
            packet.Msg = new MemoryStream(content, 0, size, true, true);
            return packet;
        }

    }
}
