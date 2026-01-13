using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player
{
    public string account = "";
    public int uid = 0;
    public int offlineToken = 0;

    public bool isConnect = false;
    public bool isLogin = false;

    public float startLoginTime = 0f;
    public float loginSuccessTime = 0f;
}
