using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum GMOperate
    {
        UnVoice = 1,
        Voice = 2,
        Freeze = 3,
        UnFreeze = 4,
    }

    //根充值直接相关的需要处理，更道具相关的无需处理
    public enum GMDelActivityType
    {
        //HiddenWeapon = 1, //暗器大赛、海神岛探宝、昊天石壁
        //IslandTreasure = 2, //海神岛探宝
        //Rock = 3,//昊天石壁(扣除道具就可以了)
        SevenDaysBuy = 4,//7日累计购买、新服大促销、蓝银皇的宝藏、天使祈福、烈阳祝福、海马寻礼、战神空间、灾厄血域、51大促销
        FlipCard = 5,//翻翻乐
        //IslandHigh = 6,//海岛登高
        Trident = 7,//三叉戟、音乐盒、拔胡萝卜
        //Roulette = 8,//七夕月轮
        Recharge = 9,//累计充值
        RechargePrice = 10,//累计充值金额
        TreasureFlipCard = 11,
    }
}
