using Logger;
using Message.IdGenerator;
using Message.Msg;
using ModelLibrary;
using NetPacketLib;
using System.IO;
using UtilityLibrary;

namespace PressureTestToolLib
{
    public class MasterManager : Singleton<MasterManager>
    {
        private HostInfo host;
        private ComnunicationClient net;

        public ComnunicationClient Net { get { return net; } }
        public int Id { get; private set; }

        public void Init(int id)
        {
            Id = id;
            host = new HostInfo();
            net = new ComnunicationClient();
            Net.Init();
            Connect2Master();
        }

        public void Update()
        {
            if (Net != null)
            {
                Net.Update();
            }
        }

        public void Exit()
        {
            CloseConnect();
        }

        private void BindResponse()
        {
            Net.AddResponser(Id<MSG_Command>.Value, OnResponse_Commond);
            Net.AddResponser(Id<MSG_Get_Register>.Value, OnResponse_GetRegister);
        }

        private void OnResponse_Commond(MemoryStream stream)
        {
            MSG_Command msg = MessagePacker.ProtobufHelper.Deserialize<MSG_Command>(stream);
            ConsoleInputHandler.inst.Read(msg.Commond);
        }

        private void OnResponse_GetRegister(Stream stream)
        {
            Log.WriteLine("OnResponse_GetRegister");
            Request_Master();
        }

        private void Request_Master()
        {
            MSG_Register msg = new MSG_Register();
            msg.RobotGroupId = Id;
            Net.Send(msg);
        }

        private void Connect2Master()
        {
            BindProtocol();
            host = host.GetMasterHostInfo();
            Net.ConnectionCallback = ConnectComplete;
            Net.DisConnectionCallback = DisConnectComplete;
            Net.Connect(host.CurrntIp, (ushort)host.Port);
        }

        private void BindProtocol()
        {
            MsgIdGenerator.GenerateId();
            BindResponse();
        }

        private void ConnectComplete(bool connect)
        {
            if (connect)
            {
                Log.WriteLine("connected to master");
            }
            return;
        }

        private void DisConnectComplete()
        {
            //Log.WriteLine("{0} disconnected!", Name);
            Exit();

            return;
        }

        private void CloseConnect()
        {
            Net.DisConnect(true);
        }

    }
}
