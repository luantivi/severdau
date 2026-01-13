using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum TitleObtainType
    {
        None = 0,
        PopScore = 1,
        PopRank = 2,
        LadderLevel = 3,
        LadderRank = 4,
        FishCount = 5,
        ItemUse = 6,
        TaskList = 7,
    }

    public enum TitleState
    {
        None = 0,//未激活
        New = 1,//新的，需红点通知
        Activated = 2,//已激活
        Equiped = 3,//已装备
        OverTime = 4,//无法装备
    }

    public enum TitleObtainCondition
    {
        None = 0,
        BattlePower = 1,//战力达到指定数值
        SSRHeroCount = 2,//获得几个SSR伙伴
        AmateurGodCount = 3,//几个角色成为准神
        HeroComboCount = 4,//解锁羁绊数量
        GetHighYearSoulRing = 5,//获得一枚年份超过？年的魂环
        EquipmentUpToMaxLevel = 6,//装备强化等级达到最高
        GetEquipmentSuit = 7,//获得一套？色？星装备
        FirstCampBattle = 8,//参加一次阵营战
        GiveHeartCount = 9,//累积送心？次数
        ShovelTreasureCount = 10,//累积完成寻宝？次数
        CampWorshipCount = 11,//累积膜拜次数
        Sworn = 12,//义结金兰
        Wish = 13,//许愿池许愿
        FirstRecharge = 14,//首充
        FirstActivityHunting = 15,//猎杀一次LV.？的凶兽
        ContinuousLoginDays = 16,//连续登陆？天
        CampLeader = 17,//阵营领袖
        ArenaRankFirst = 18,//大斗魂场排名第一
        CrossBattleFirst = 19,//跨服战第一
        JoinCamp = 20,//加入阵营
        PrayContSuccess = 21,//赐福祈愿连续成功
        PassSpaceTimeTower = 22,//通关时空塔
    }
}
