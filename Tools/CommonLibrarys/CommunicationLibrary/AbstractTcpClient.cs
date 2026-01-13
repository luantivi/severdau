using Logger;
using System.IO;
using System.Threading;

namespace TcpLib
{
    public abstract class AbstractTcpClient
    {
        private string ip;
        private ushort port;

        private Tcp tcp = new Tcp();
        public Tcp Tcp => tcp;

        public bool IsConnected = true;

        public AbstractTcpClient()
        {
        }

        public AbstractTcpClient(string ip, ushort port)
        {
            this.ip = ip;
            this.port = port;
        }

        public void Init()
        {
            InitTcp();
        }

        private void InitTcp()
        {
            Tcp.OnConnect = OnConnet;
            Tcp.OnDisconnect = OnDiconnect;
            Tcp.OnRecv = OnRecv;
        }

        public void Update()
        {
            ProcessProtocol();
        }

        public abstract void Recv(MemoryStream stream);

        private  void OnRecv(MemoryStream stream)
        {
            Recv(stream);
        }

        public abstract void ProcessProtocol();

        private bool OnDiconnect()
        {
            if (IsConnected)
            {
                DisconnectComplete();
                Log.Write("try to reconnect to server again!");//Warn
                Connect();
            }
            else
            {
                DisconnectComplete();
            }
            return true;
        }

        public virtual void DisconnectComplete()
        {
            IsConnected = false;
            //Log.WriteLine("disconnected ");
        }

        private bool OnConnet(bool ret)
        {
            if (ret)
            {
                ConnectedComplete(ret);
            }
            else
            {
                Log.Warn("try to connect to server!");
                Thread.Sleep(2000);
                Connect();
            }
            return ret;
        }

        private void Connect()
        {
            Connect(ip, port);
        }

        public void Connect(string ip, ushort port)
        {
            this.ip = ip;
            this.port = port;
            if (tcp == null)
            {
                tcp = new Tcp();
                InitTcp();
            }
            tcp.Connect(ip, port);
        }

        public virtual void ConnectedComplete(bool ret)
        {
            IsConnected = ret;
            //Console.WriteLine("socket connected to {0} (loacl : {1})", Tcp.WorkSocket.RemoteEndPoint.ToString(), Tcp.WorkSocket.LocalEndPoint.ToString());
        }

        public void DisConnect(bool bExit)
        {
            IsConnected = !bExit;
            Tcp.Disconnect();
        }
    }
}
