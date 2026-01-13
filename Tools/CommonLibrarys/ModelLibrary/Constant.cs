using DataProperty;
using Logger;
using System;
using System.Collections.Generic;
using UtilityLibrary;

namespace ModelLibrary
{
    public class Constant : Singleton<Constant>
    {
        public bool notDefault = false;
        public const string ServerDefaultKey = "loaclhost";
        public const string ServerDefaultIp = "127.0.0.1";
        //public const string ServerDefaultIp="192.168.10.251";
        public const int DefaultPort = 8403;

        Dictionary<int, HostInfo> gateList = new Dictionary<int, HostInfo>();

        public bool bBlowFishEncrypt = true;

        public Dictionary<int, HostInfo> GateList
        {
            get
            {
                return gateList;
            }
        }
        public HostInfo masterInfo;

        SortedDictionary<int, TaskItem> taskList = new SortedDictionary<int, TaskItem>();
        public SortedDictionary<int, TaskItem> TaskList
        {
            get
            {
                return taskList;
            }
        }

        Dictionary<int, List<int>> mapList = new Dictionary<int, List<int>>();
        public Dictionary<int, List<int>> MapList
        {
            get { return mapList; }
        }

        Dictionary<int, SecretAreaItem> secretAreaList = new Dictionary<int, SecretAreaItem>();
        public Dictionary<int, SecretAreaItem> SecretAreaList
        {
            get { return secretAreaList; }
        }

        Dictionary<int, PushFigureItem> pushFigureList = new Dictionary<int, PushFigureItem>();
        public Dictionary<int, PushFigureItem> PushFigureList
        { get { return pushFigureList; } }

        Dictionary<int, ZoneNpcItem> npcList = new Dictionary<int, ZoneNpcItem>();
        public Dictionary<int, ZoneNpcItem> NpcList
        {
            get { return npcList; }
        }

        Dictionary<int, int> delegationList = new Dictionary<int, int>();
        public Dictionary<int, int> DelegationList
        {
            get { return delegationList; }
        }

        public void LoadXml()
        {
            LoadBarrackXml();
            LoadVersionXml();
            LoadTaskXml();
            LoadMapXml();
            LoadSecretAreaXml();
            LoadPushFigureXml();
            LoadNpcXml();
            LoadDelegationXml();
        }


        public void LoadBarrackXml()
        {
            try
            {
                DataList dataList = DataListManager.inst.GetDataList("BarrackList");
                foreach (var data in dataList)
                {
                    HostInfo info = new HostInfo();
                    info.CurrntKey = data.Value.GetString("ip");
                    info.Port = (ushort)data.Value.GetInt("port");
                    info.ServerId = data.Value.GetInt("serverId");
                    GateList.Add(data.Key, info);
                }

                Data dataMaster = DataListManager.inst.GetData("Master", 1);
                masterInfo = new HostInfo();
                masterInfo.CurrntIp = dataMaster.GetString("Ip");
                masterInfo.Port = (ushort)dataMaster.GetInt("Port");

                Log.WriteLine("Load BarrackList success!");
            }
            catch (System.Exception)
            {

                throw;
            }
        }

       public  int version = 0;
       public  string versionName = "";

        public void LoadVersionXml()
        {
            try
            {
                //DataList dataList = DataListManager.inst.GetDataList("VersionConfig",2);
                Data data = DataListManager.inst.GetData("VersionConfig",2);
                //foreach (var data in dataList)
                //{
                    version = data.ID;
                     versionName = data.Name;
                //}

                Log.WriteLine("Load VersionXml success!");
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public void LoadTaskXml()
        {
            try
            {
                DataList dataList = DataListManager.inst.GetDataList("Task");
                foreach (var data in dataList)
                {
                    TaskItem task = new TaskItem(data.Value);
                    TaskList.Add(task.Id, task);
                }             

                Log.WriteLine("Load TaskXml success!");
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public void LoadMapXml()
        {
            try
            {
                DataList dataList = DataListManager.inst.GetDataList("Map");
                foreach (var data in dataList)
                {
                    int mapType = data.Value.GetInt("MapType");
                    List<int> dungeons;
                    if (MapList.TryGetValue(mapType, out dungeons))
                    {
                        dungeons.Add(data.Key);
                    }
                    else
                    {
                        dungeons = new List<int>();
                        dungeons.Add(data.Key);
                        mapList.Add(mapType, dungeons);
                    }
                }

                Log.WriteLine("Load MapXml success!");
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public void LoadSecretAreaXml()
        {
            try
            {
                DataList dataList = DataListManager.inst.GetDataList("SecretArea");
                foreach (var data in dataList)
                {
                    SecretAreaItem item = new SecretAreaItem(data.Value);
                    secretAreaList.Add(item.Id, item);
                }

                Log.WriteLine("Load SecretAreaXml success!");
            }
            catch (System.Exception)
            {
                throw;
            }
        }

        public void LoadPushFigureXml()
        {
            try
            {
                DataList dataList = DataListManager.inst.GetDataList("PushFigure");
                foreach (var data in dataList)
                {
                    PushFigureItem item = new PushFigureItem(data.Value);
                    pushFigureList.Add(item.Id, item);
                }

                Log.WriteLine("Load PushFigureXml success!");
            }
            catch (System.Exception)
            {
                throw;
            }
        }

        public void LoadNpcXml()
        {
            try
            {
                DataList dataList = DataListManager.inst.GetDataList("ZoneNPC");
                foreach (var data in dataList)
                {
                    ZoneNpcItem item = new ZoneNpcItem(data.Value);
                    npcList.Add(item.Id, item);
                }

                Log.WriteLine("Load ZoneNpcXml success!");
            }
            catch (System.Exception)
            {
                throw;
            }
        }

        public void LoadDelegationXml()
        {
            try
            {
                DataList dataList = DataListManager.inst.GetDataList("Delegation");
                foreach (var data in dataList)
                {
                    int time = data.Value.GetInt("Duration");
                    delegationList.Add(data.Key, time);
                }

                Log.WriteLine("Load DelegationXml success!");
            }
            catch (System.Exception)
            {
                throw;
            }
        }

        public Constant()
        {
        }

    }
}
