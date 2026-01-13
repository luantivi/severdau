using System;
using System.Collections.Generic;
using UnityEngine;

public class ServerItem
{
    public int id;
    public int serverId;
    public string ip = "";
    public int port;
    public string name;
    public string openTime;

    public ServerItem()
    {

    }

    public ServerItem(int serverId, string ip, int port)
    {
        this.serverId = serverId;
        this.ip = ip;
        this.port = port;
    }

    public ServerItem(int serverId, string ip, int port, string name, string openTime)
    {
        this.serverId = serverId;
        this.ip = ip;
        this.port = port;
        this.name = name;
        this.openTime = openTime;
    }
}

public class ServerManager
{
    private static ServerManager mInstance = null;
    public static ServerManager Instance
    {
        get
        {
            if (mInstance == null)
            {
                mInstance = new ServerManager();
                mInstance.Init();
            }
            return mInstance;
        }
    }

    public Dictionary<int, ServerItem> serverItems = new Dictionary<int, ServerItem>();
    public ServerItem curServerItem = null;
    public ServerItem curGateServerItem = null;


    public void Init()
    {
        serverItems.Clear();

        curServerItem = new ServerItem(1001, "192.168.10.102", 8880, "default", "");
    }

    public void SaveCurServerData()
    {
        if(curServerItem == null)
        {
            return;
        }
        //CFG.lastLoginedServerID = curServerItem.serverId.ToString();
        //CFG.lastLoginedServerIP = curServerItem.ip;
        //CFG.lastLoginedServerPort = curServerItem.port.ToString();
    }

    public int GetCurServerId()
    {
        return curServerItem.serverId;
    }
}
