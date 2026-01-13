using System;
using System.Threading;

namespace PressureTestToolMaster
{
    public class Command
    {
        public void Run()
        {
            bool run = true;
            while (run)
            {
                try
                {
                    string cmd = Console.ReadLine().ToLower().Trim();
                    string[] paramList = cmd.Split(' ');
                    int length = paramList.Length;
                    switch (paramList[0])
                    {
                        case "add":
                            if (length == 1)
                            {
                                SessionMng.inst.AddClient(1);
                            }
                            else if (length == 2)
                            {
                                int count = 1;
                                int.TryParse(paramList[1], out count);
                                SessionMng.inst.AddClient(count);
                            }
                            break;
                        case "quit":
                            run = true;
                            break;
                        case "login":
                        case "match1":
                        case "match2":
                        case "move":
                        case "2map":
                        case "2channel":
                        case "getcount":
                        case "laoke":
                        case "laba":
                        case "gonggao":
                            SessionMng.inst.AddRequest(paramList[0]);
                            break;
                        default:
                            break;
                    }
                    Thread.Sleep(100);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                }
            }
        }
    }
}
