using NetPacketLib;

namespace PressureTestToolMaster
{
    public partial class Session
    {
        ComnunicationServer _net;
        public ComnunicationServer Net
        {
            get { return _net; }
        }

        private void CloseConnect()
        {
            Net.DisConnect(true);
        }
    }
}
