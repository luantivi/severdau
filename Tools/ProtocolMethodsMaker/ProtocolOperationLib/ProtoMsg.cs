using System.IO;
using ProtocolObjectParserLib;
using Logger;
using ProtocolObjectLib;

namespace ProtocolOperationLib
{
    /// <summary> 
    /// 使用说明：
    /// 此类用于调试AssemblyProtoMsg类
    /// 由于AssemblyProtoMsg类是用反射技术加载的dll不利于调试.
    /// 此类与AssemblyProtoMsg类实现的相同接口，适用于所有AssemblyProtoMsg类的应用场景。
    /// 使用时需要运行ProtocolMethodsMaker.exe来生成相关调试代码，保证依赖库ProtocolObjectLib.dll为最新。
    /// </summary>
    public class ProtoMsg : AProtocolMethods
    {
        ProtoMsgManager api;

        public ProtoMsg()
        {
            Log.Warn("调试方式，请阅读ProtoMsg类的使用说明");
            api = new ProtoMsgManager();
        }

        public override object RouteGet(string key)
        {
            return api.RouteGet(key);
        }

        public override object RouteInit(string key)
        {
            return api.RouteInit(key);
        }

        public override void BindParser()
        {
            api.BindParser();
        }

        public override object RouteDeserialize(string key, MemoryStream stream)
        {
            return api.RouteDeserialize(key,stream);
        }

        public override void BindMsgId()
        {
            api.BindMsgId();
        }

        public override void RouteSend(SendMethodInterface handler, string key, object msg)
        {
            api.RouteSend(handler, key,msg);
        }
    }
}
