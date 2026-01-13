using System;
using System.IO;
using Google.Protobuf;
using Logger;

namespace MessagePacker
{
    public class ProtobufHelper
    {
        public static T Deserialize<T>(MemoryStream stream) where T : Google.Protobuf.IMessage
        {
            T msg = Activator.CreateInstance<T>();
            msg.MergeFrom(stream.GetBuffer(),(int)stream.Position,(int)stream.Length);
//#if DEBUG
//            if (!(msg.Descriptor.Name == "MSG_GC_BROADCAST_LIST"))
//            {
//                //Log.Debug("{0}>>{1}", msg.Descriptor.Name, msg.ToString());
//            }
//#endif
            return msg;
        }

        public static T Deserialize<T>(byte[] stream) where T : Google.Protobuf.IMessage
        {
            T msg = Activator.CreateInstance<T>();
            msg.MergeFrom(stream, (int)0, (int)stream.Length);
//#if DEBUG
//            if (!(msg.Descriptor.Name == "MSG_GC_BROADCAST_LIST"))
//            {
//                Log.Debug("{0}>>{1}", msg.Descriptor.Name, msg.ToString());
//            }
//#endif
            return msg;
        }

        public static void Serialize<T>(MemoryStream stream, T msg) where T : Google.Protobuf.IMessage
        {
            msg.WriteTo(stream);
        }

        public static string Serialize2String<T>(T protoMsg) where T : Google.Protobuf.IMessage
        {
            MemoryStream stream = new MemoryStream();
            MessagePacker.ProtobufHelper.Serialize<T>(stream, protoMsg);
            byte[] arr = stream.ToArray();
            return Convert.ToBase64String(arr);
        }

        public static T DeserializeFromString<T>(string str) where T : Google.Protobuf.IMessage
        {
            MemoryStream ms = new MemoryStream(Convert.FromBase64String(str));
            byte[] b = ms.ToArray();
            return MessagePacker.ProtobufHelper.Deserialize<T>(b);
        }
    }
}
