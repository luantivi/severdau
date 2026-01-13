using Logger;

namespace PressureTestToolLib
{
    class Handle_Login : AbstractHandler
    {
        public override void Run()
        {
            Login();
        }

        private void Login()
        {
            if (owner.Player.IsLogin)
            {
                Log.WarnLine("{0} id:{1} already online", owner.Player.AccountName, owner.Player.CurrentCharacterId);
                return;
            }
            else
            {
                owner.Request_MSG_CB_LOGIN_SERVERS();
            }
        }
    }
}
