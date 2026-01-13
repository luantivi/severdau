using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour {

    private Transform ClientNode = null;
    private int curClientCount = 0;

    private GameObject clientObj = null;

    public InputField idInput;
    public InputField serverIpInput;
    public InputField serverPortInput;
    public InputField accountInput;
    public InputField maxCountInput;
    public InputField serverVersionInput;

    public Button startBtn;

    private string startAccount = "";
    private int maxCount = 0;

    string SaveKey_ServerId = "_ServerId";
    string SaveKey_ServerIp = "_ServerIp";
    string SaveKey_ServerPort = "_ServerPort";
    string SaveKey_Account = "_Account";
    string SaveKey_LoginCount = "_LoginCount";
    string SaveKey_ServerVersion = "_ServerVersion";

    void Start ()
    {
        ClientNode = transform.Find("Scroll View/Viewport/ClientNode");
        clientObj = Resources.Load("SingleLoginModule") as GameObject;

        UIEventListener.Get(startBtn.gameObject).onClick = OnStartBtnClick;


        if(PlayerPrefs.HasKey(SaveKey_ServerId))
        {
            idInput.text = PlayerPrefs.GetInt(SaveKey_ServerId).ToString();
        }
        if (PlayerPrefs.HasKey(SaveKey_ServerIp))
        {
            serverIpInput.text = PlayerPrefs.GetString(SaveKey_ServerIp).ToString();
        }
        if (PlayerPrefs.HasKey(SaveKey_ServerPort))
        {
            serverPortInput.text = PlayerPrefs.GetInt(SaveKey_ServerPort).ToString();
        }
        if (PlayerPrefs.HasKey(SaveKey_Account))
        {
            accountInput.text = PlayerPrefs.GetString(SaveKey_Account).ToString();
        }
        if (PlayerPrefs.HasKey(SaveKey_LoginCount))
        {
            maxCountInput.text = PlayerPrefs.GetInt(SaveKey_LoginCount).ToString();
        }
        if (PlayerPrefs.HasKey(SaveKey_ServerVersion))
        {
            serverVersionInput.text = PlayerPrefs.GetString(SaveKey_ServerVersion).ToString();
        }
    }

    void OnStartBtnClick(GameObject go)
    {
        if (string.IsNullOrEmpty(idInput.text))
        {
            Debug.LogError("服务器id 不能为空");
            return;
        }
        if (string.IsNullOrEmpty(serverIpInput.text))
        {
            Debug.LogError("服务器ip 不能为空");
            return;
        }
        if (string.IsNullOrEmpty(serverPortInput.text))
        {
            Debug.LogError("服务器端口 不能为空");
            return;
        }
        if (string.IsNullOrEmpty(accountInput.text))
        {
            Debug.LogError("起始账号 不能为空");
            return;
        }
        if (string.IsNullOrEmpty(maxCountInput.text))
        {
            Debug.LogError("最大登录账号 不能为空");
            return;
        }

        if (string.IsNullOrEmpty(serverVersionInput.text))
        {
            Debug.LogError("服务器版本 不能为空");
            return;
        }

        var serverItem = ServerManager.Instance.curServerItem;
        serverItem.id = int.Parse(idInput.text);
        serverItem.ip = serverIpInput.text;
        serverItem.port = int.Parse(serverPortInput.text);

        startAccount = accountInput.text;
        maxCount = int.Parse(maxCountInput.text);

        NET.SetServerVersion(serverVersionInput.text);

        SaveInput(serverItem.id, serverItem.ip, serverItem.port, startAccount, maxCount, serverVersionInput.text);

        InvokeRepeating("CreateClient", 2, 4f);
        go.SetActive(false);
    }

    void CreateClient()
    {
        curClientCount++;
        GameObject obj = Instantiate(clientObj, ClientNode);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = Quaternion.identity;
        obj.transform.localScale = Vector3.one;
        SingleLoginModule loginModule = obj.GetComponent<SingleLoginModule>();
        loginModule.SetIndex(curClientCount);
        loginModule.SetAccount(startAccount + curClientCount);

        if (curClientCount >= maxCount)
        {
            CancelInvoke("CreateClient");
        }
    }

    void SaveInput(int serverId, string serverIp, int serverPort, string account, int count, string serverVersion)
    {
        PlayerPrefs.SetInt(SaveKey_ServerId, serverId);
        PlayerPrefs.SetString(SaveKey_ServerIp, serverIp);
        PlayerPrefs.SetInt(SaveKey_ServerPort, serverPort);
        PlayerPrefs.SetString(SaveKey_Account, account);
        PlayerPrefs.SetInt(SaveKey_LoginCount, count);
        PlayerPrefs.SetString(SaveKey_ServerVersion, serverVersion);
    }
}
