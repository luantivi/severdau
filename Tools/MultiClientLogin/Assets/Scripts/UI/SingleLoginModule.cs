using CustomEventSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SingleLoginModule : MonoBehaviour {

    public Text indexLabel = null;
    public Text accountLabel = null;
    public Text uidStateLabel = null;
    public Text connectStateLabel = null;
    public Text loginStateLabel = null;
    public Text loginTimeLabel = null;

    private NET net = null;

    private EventManager eventManager = new EventManager();

    private Player player = null;

    private bool needRefreshUI = false;

    private void Awake()
    {
        player = new Player();

        net = new NET();
        net.Init(eventManager, player);

        eventManager.AddListener(EventConst.UPDATE_UI, OnUpdateUI);
    }

    void Start ()
    {
        net.StartConnectBarrack();
        Invoke("DelayLogin", 3f);
    }

    void DelayLogin()
    {
        net.gameReq.ReqLogin(net.player.account);
    }
	
	void Update ()
    {
        net.Process(Time.deltaTime);
        if(needRefreshUI)
        {
            needRefreshUI = false;
            RefreshUI();
        }
    }

    public void OnUpdateUI(object param)
    {
        needRefreshUI = true;
    }

    private void RefreshUI()
    {
        SetUID(player.uid);
        SetConnectState(player.isConnect);
        SetLoginState(player.isLogin);
    }

    public void SetIndex(int index)
    {
        indexLabel.text = index.ToString();
    }

    public void SetAccount(string account)
    {
        accountLabel.text = "账号:" + account;
        net.player.account = account;
    }

    public void SetUID(int uid)
    {
        uidStateLabel.text = "UID:" + uid;
    }

    public void SetConnectState(bool isConnect)
    {
        if(isConnect)
        {
            connectStateLabel.text = "连接状态:<color=#11ee11>已连接</color>";
        }
        else
        {
            connectStateLabel.text = "连接状态:<color=#ee0000>未连接</color>";
        }
    }

    public void SetLoginState(bool isLogin)
    {
        if (isLogin)
        {
            loginStateLabel.text = "登录状态:<color=#11ee11>已登录</color>";
            float time = player.loginSuccessTime - player.startLoginTime;
            loginTimeLabel.text = string.Format("登录用时：{0:f1}s", time);
        }
        else
        {
            loginStateLabel.text = "登录状态:<color=#ee0000>未登录</color>";
            loginTimeLabel.text = "登录用时：";
        }
    }
}
