using System.IO;

namespace PressureTestToolLib
{
    public partial class Client
    {
        private void OnResponse_BroadCastList(MemoryStream stream)
        {
           // MSG_GC_BROADCAST_LIST msg = ProtoBuf.Serializer.Deserialize<MSG_GC_BROADCAST_LIST>(stream);

            //Log.WarnLine("client {0} get broad cast list package", Name);
        }


        private void OnResponse_CharacterEnterList(MemoryStream stream)
        {
            //MSG_GC_CHARACTER_ENTER_LIST msg = ProtoBuf.Serializer.Deserialize<MSG_GC_CHARACTER_ENTER_LIST>(stream);

            //Log.WarnLine("client {0} get character enter list package", Name);
        }

            
    }
}
