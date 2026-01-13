using System;
namespace ServerModels
{
    public interface IVip
    {

        //void ChangeGrade(int grade);
        //int Grade { get; }
        //void Init(int grade);
        int PrivInstruct { get; }
        int CoinBuyFreq { get; }
        int PhysicalBuyFreq { get; }
        int PrayBuyFreq { get; }
        int OutstandingBuyFreq { get; }
        int JJCBuyFreq { get; }
        int UnrealBuyFreq { get; }
        DataProperty.Data Data { get; }
        int AccumulateCount { get; }
        int VirtueValueBuyFreq { get; }
        int WisdomValueBuyFreq { get; }
        int WipeoutObtainFreq { get; }
        int HunterBuyFreq { get; }
        int InventoryMaxCount { get; }
        int CoinDungeonBuyFreq { get; }
        int ExpDungeonBuyFreq { get; }
        int TreasureDungeonBuyFreq { get; }
        int TeamNormalDungeonBuyFreq_1 { get; }
        int TeamNormalDungeonBuyFreq_2 { get; }
        int TeamNormalDungeonBuyFreq_3 { get; }
        int TeamGuardDungeonBuyFreq { get; }
        int TeamTreasureDungeonBuyFreq { get; }

        int CampShopRefreshMaxCount { get; }
        int ArenaShopRefreshMaxCount { get; }
        int WonderlandShopRefreshMaxCount { get; }
        //int PunchBuyFreq { get; }
    }
}
