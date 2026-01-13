using DataProperty;
using Logger;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UtilityLibrary;

namespace PressureTestToolLib
{
    public class ClientManager : Singleton<ClientManager>
    {
        int ServerPort = 8880;
        string ServerIp = "127.0.0.1";
        ConcurrentDictionary<int, Client> clients;

        public int Id { get; set; }
        public string Perfix = "FR<{0}>";
        public int ServerId = 1001;

        public void Init(int id)
        {
            Id = id;
            Perfix = string.Format(Perfix, id);
            clients = new ConcurrentDictionary<int, Client>();

            InitIp();         
            Log.WriteLine("Init ClientMng success!");
        }

        private void InitIp()
        {
            Data data = DataListManager.inst.GetData("BarrackList", 1);
            if (data != null)
            {
                this.ServerIp = data.GetString("ip");
                this.ServerPort = data.GetInt("port");
                this.ServerId = data.GetInt("serverId");
            }
        }

        int CurrClientId = 0;
        internal void ChoseClient(int uid)
        {
            if (uid >0)
            {
                CurrClientId = uid;
                Log.WriteLine("Chose the player {0}",CurrClientId);
            }
            else
            {
                CurrClientId = 0;
                Log.WriteLine("Chose all players");
            }
        }

        public void AddClient(int count=1)
        {
            if (clients == null)
            {
                return;
            }

            int startId = clients.Count;
            for (int i = 1; i <= count; i++)
            {
                OpenClient(startId + i);
            }
        }

        public void OpenClient(int clientId)
        {
            string name = string.Format("{0}{1}", Perfix, clientId);
            Client client;
            if (clients.TryGetValue(clientId, out client))
            {
                Log.WarnLine("Client {0} already connected", client.GetAccountName());
                return;
            }

            client = new Client(clientId, name);
            client.Init(ServerIp, ServerPort, ServerId);
            client.Connect2Server();

            AddClient(client);
        }

        private void AddClient(Client client)
        {
            clients.TryAdd(client.Id, client);
        }

        public void GetCount()
        {
            Log.Info("now client count = {0}", clients.Count);
        }

        public bool RemoveClient(int id)
        {
            Client client;
            return clients.TryRemove(id, out client);
        }

        public void ClearClient()
        {
            foreach (var client in clients)
            {
                client.Value.Exit();
            }
            clients.Clear();
        }

        public void Update()
        {
            if (CurrClientId == 0)
            {                
                foreach (var client in clients)
                {
                    try
                    {
                        client.Value.Update();
                        client.Value.DoRequest();                    
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("{0}", e);
                    }
                }           
            }
            else
            {
                Client currClient;
                if (clients.TryGetValue(CurrClientId, out currClient))
                {
                    currClient.Update();
                }
                else
                {
                    Log.WarnLine("update cannot find client {0}", CurrClientId);
                }
            }         
        }

        public void AddRequest(LogicType type, List<string> paramList)
        {
            if (CurrClientId == 0)
            {
                foreach (var client in clients)
                {
                    try
                    {
                        client.Value.AddHandler(type, paramList);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("{0}", e);
                    }
                }
            }
            else
            {
                Client currClient;
                if (clients.TryGetValue(CurrClientId, out currClient))
                {
                    currClient.AddHandler(type, paramList);
                }
                else
                {
                    Log.WarnLine("AddResqueueter cannot find client {0}", CurrClientId);
                }
            }
        }

        public void SetLoopMillionSec(int sec = 20)
        {
            foreach (var item in clients)
            {
                item.Value.SetLoopExecIntervalSec(sec);
            }
        }

        public void GetLoginCount()
        {
            int count = 0;
            foreach (var kv in clients)
            {
                if (kv.Value.Player.IsLogin)
                {
                    count++;
                }
            }
            Log.Info("now client login count = {0}", count);
        }
    }
}
