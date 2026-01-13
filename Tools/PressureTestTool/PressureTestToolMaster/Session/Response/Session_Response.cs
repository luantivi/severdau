using Message.IdGenerator;
using Message.Msg;
using System.IO;

namespace PressureTestToolMaster
{
    public partial class Session
    {
        public void BindResponse()
        {
            Net.AddResponser(Id<MSG_Register>.Value, OnResponse_Register);
        }

        private void OnResponse_Register(MemoryStream stream)
        {
            MSG_Register msg = MessagePacker.ProtobufHelper.Deserialize<MSG_Register>(stream);
            Key ="Session_"+msg.RobotGroupId;
         //   Console.WriteLine("register {0}",Key);

            _mng.AddSession(this);
        }

        private void OnResponse_HeartBeat(MemoryStream stream)
        {
            ////Log.WarnLine("{0} recv hear beat", Name);                                                                              
            //Request_Heartbeat();
        }
    }
}
