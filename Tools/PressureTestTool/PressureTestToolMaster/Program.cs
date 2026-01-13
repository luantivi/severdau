using DataProperty;
using ModelLibrary;
using System;
using System.IO;
using System.Threading;
using TimeLibrary;
using UtilityLibrary;

namespace PressureTestToolMaster
{
    class Program
    {
        static void Main(string[] args)
        {
            PathExt.InitPath();
            TimeManager.inst.Init();
            InitXml();
            Constant.inst.LoadXml();
            HostInfo _host;
            _host = new HostInfo();
            _host = _host.GetMasterHostInfo();
            SessionMng.inst.Bind((ushort)_host.Port, 2);
            SessionMng.inst.Listen((ushort)_host.Port);

            new Thread(new Command().Run).Start();
            Console.WriteLine("Ready to work ...");

            while (true)
            {
                SessionMng.inst.Process();
                TimeManager.inst.RefreshTime();
                Thread.Sleep(50);
            }
        }

        static void InitXml()
        {
            DataListManager.InitManager();
            string[] files = Directory.GetFiles(PathExt.FullPathFromServerData("XML"), "*.xml", SearchOption.AllDirectories);
            foreach (string file in files)
            {
                DataListManager.inst.Parse(file);
            }

            Console.WriteLine("Load Xml success!");
        }
    }
}
