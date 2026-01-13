using Message.Msg;

namespace PressureTestToolMaster
{

    public partial class Session
    {
        void Request_Login(int count)
        {
            MSG_Command msg = new MSG_Command();
            msg.Commond = "add "+count;
            Net.Send(msg);
        }

        void Request_Commond( string commond)
        {
            MSG_Command msg = new MSG_Command();
            msg.Commond = commond;
            Net.Send(msg);
        }

        void Request_GetRegister()
        {
            MSG_Get_Register msg = new MSG_Get_Register();
            Net.Send(msg);
        }

    }
}
