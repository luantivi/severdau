using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class PetConfig
    {
        public int Id { get; private set; }
        public int MaxLevel { get; private set; }
        public int BreakMaxLevel { get; private set; }
        public int PetMaxNum { get; private set; }
        public int EggMaxNum { get; private set; }
        public int BasicHatchNum { get; private set; }
        public int BuyHatchNum { get; private set; }     
        public int BuySubHatchTimeRatio { get; private set; }
        public float CollisionRadius { get; private set; }  
        public Vec2 PetPos = new Vec2();
        private string[] inheritItem = new string[3];
        public string[] InheritItem { get { return inheritItem; } }

        private string[] baptizeItem = new string[3];
        public string[] BaptizeItem { get { return baptizeItem; } }
        public int BaptizeSoulDustCost { get; private set; }
        public int HighAptitude { get; private set; }
        public float MinShape { get; private set; }
        public float MaxShape { get; private set; }
        public int MaxSatiety { get; private set; }
        public float BattleHitFactor { get; private set; }
        public int PromoteMultiLevel { get; private set; }

        public void Init(Data data)
        {
            Id = data.ID;
            MaxLevel = data.GetInt("MaxLevel");
            BreakMaxLevel = data.GetInt("BreakMaxLevel");
            PetMaxNum = data.GetInt("PetMaxNum");
            EggMaxNum = data.GetInt("EggMaxNum");
            BasicHatchNum = data.GetInt("BasicHatchNum");
            BuyHatchNum = data.GetInt("BuyHatchNum");         
            BuySubHatchTimeRatio = data.GetInt("BuySubHatchTimeRatio");
            CollisionRadius = data.GetFloat("CollisionRadius");
            PetPos.X = data.GetFloat("PosX");
            PetPos.Y = data.GetFloat("PosY");
            inheritItem = StringSplit.GetArray(":", data.GetString("InheritCostItem"));
            baptizeItem = StringSplit.GetArray(":", data.GetString("BaptizeItemCost"));
            BaptizeSoulDustCost = data.GetInt("BaptizeSoulDustCost");
            HighAptitude = data.GetInt("HighAptitude");
            MinShape = data.GetFloat("MinShape");
            MaxShape = data.GetFloat("MaxShape");
            MaxSatiety = data.GetInt("MaxSatiety");
            BattleHitFactor = data.GetFloat("BattleHitFactor");
            PromoteMultiLevel = data.GetInt("PromoteMultiLevel");
        }

        public Vec2 GetPetPosition()
        {
            Vec2 pos = PetPos.Clone();
            return pos;
        }
    }
}
